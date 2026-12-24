using DAO.Repositories.Portal;
using System;
using System.Globalization;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace Model.Services.Portal
{
    internal static class PortalToplantiOutboxPayload
    {
        // Preserve SQL wall-clock DateTimes. JavaScriptSerializer converts them to UTC on a round trip.
        internal static string Serialize(PortalToplantiChange change)
        {
            using (var writer = new StringWriter(CultureInfo.InvariantCulture))
            {
                new XmlSerializer(typeof(PortalToplantiChange)).Serialize(writer, change);
                string payload = writer.ToString();
                if (payload.Length > 8388608) throw new InvalidOperationException("Toplantı bildirim içeriği çok uzun.");
                return payload;
            }
        }

        internal static PortalToplantiChange Deserialize(string payload)
        {
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null,
                MaxCharactersInDocument = 8388608 };
            using (var input = new StringReader(payload))
            using (var reader = XmlReader.Create(input, settings))
                return (PortalToplantiChange)new XmlSerializer(typeof(PortalToplantiChange)).Deserialize(reader);
        }
    }

    public sealed class PortalToplantiDispatchResult
    {
        public int Processed { get; internal set; }
        public int Sent { get; internal set; }
        public int Incomplete { get; internal set; }
    }

    public static class PortalToplantiOutboxDispatcher
    {
        // Explicit connection information makes this usable outside an HTTP/SharePoint request.
        public static PortalToplantiDispatchResult ProcessPending(string connectionString, int batchSize = 20)
        {
            return ProcessPending(connectionString, batchSize, null);
        }

        // The host supplies diagnostics because OWSTIMER cannot use HTTP web.config logging.
        public static PortalToplantiDispatchResult ProcessPending(string connectionString, int batchSize,
            Action<int, Guid, Exception> reportError)
        {
            return ProcessPending(connectionString, batchSize, reportError, null);
        }

        public static PortalToplantiDispatchResult ProcessPending(string connectionString, int batchSize,
            Action<int, Guid, Exception> reportError, string jengaSender)
        {
            if (batchSize < 1 || batchSize > 20)
                throw new ArgumentOutOfRangeException("batchSize", "Parti büyüklüğü 1 ile 20 arasında olmalıdır.");
            var repository = new PortalToplantiOutboxRepository(connectionString);
            var result = new PortalToplantiDispatchResult();
            repository.ReconcileWaiting(batchSize);
            for (int index = 0; index < batchSize; index++)
            {
                PortalToplantiOutboxItem item = repository.Claim();
                if (item == null) break;
                try
                {
                    string state;
                    if (item.SourceApp == "JENGA" && item.MessageKind == "HtmlEmail")
                        state = PortalEmailDelivery.SendHtml(repository, item, jengaSender, reportError);
                    else if (item.SourceApp == "PortalApps" && item.MessageKind == "Meeting" && item.MeetingId.HasValue)
                        state = SendMeeting(repository, item, reportError);
                    else
                        throw new InvalidOperationException("Bildirim kaynağı, türü veya toplantı kimliği geçersiz.");

                    result.Processed++;
                    if (state == "Sent") result.Sent++;
                    else if (state == "Pending" || state == "Failed" || state == "Incomplete") result.Incomplete++;
                }
                catch (System.Threading.ThreadAbortException) { throw; }
                catch (Exception failure)
                {
                    // Preserve the lease on a failed persistence operation, including after SMTP acceptance.
                    ReportFailure(reportError, item, failure);
                    throw;
                }
            }
            return result;
        }

        private static string SendMeeting(PortalToplantiOutboxRepository repository, PortalToplantiOutboxItem item,
            Action<int, Guid, Exception> reportError)
        {
            var service = new PortalToplantiNotificationService(repository, item, reportError);
            bool complete = false;
            string error;
            try
            {
                if (item.AttemptsExhausted)
                {
                    complete = service.AllDelivered();
                    error = "Son denemenin süresi doldu. Yeniden denemeden önce toplantı teslimlerini kontrol edin.";
                }
                else
                {
                    var change = PortalToplantiOutboxPayload.Deserialize(item.Payload);
                    if (change == null || (change.Before == null && change.After == null)
                        || change.PreviousParticipants == null || change.Participants == null)
                        throw new InvalidOperationException("Bildirim içeriği geçersiz.");
                    complete = service.Send(change);
                    error = service.LastError ?? "Toplantı alıcılarını ve bildirim gruplarını kontrol edin.";
                }
            }
            catch (System.Threading.ThreadAbortException) { throw; }
            catch (Exception failure)
            {
                error = PortalEmailDelivery.Describe(failure);
                ReportFailure(reportError, item, failure);
            }
            repository.Finish(item, complete, error);
            return complete ? "Sent" : "Incomplete";
        }

        internal static void ReportFailure(Action<int, Guid, Exception> reportError,
            PortalToplantiOutboxItem item, Exception error)
        {
            if (reportError == null) return;
            try { reportError(item.Id, item.Context.OperationId, error); }
            catch (System.Threading.ThreadAbortException) { throw; }
            catch (Exception)
            {
                // A host diagnostics failure must not affect delivery or queue persistence.
            }
        }
    }
}
