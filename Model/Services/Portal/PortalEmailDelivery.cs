using DAO.Repositories.Portal;
using System;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Text;
using Utility.ProjeGlobal;

namespace Model.Services.Portal
{
    internal static class PortalEmailDelivery
    {
        internal static string Server(PortalToplantiOutboxRepository repository)
        {
            string smtp = repository.Parameter(ProjeConstants.PARAM_SMTP_ADRESI_LBL);
            return string.IsNullOrWhiteSpace(smtp) ? ProjeConstants.PARAM_ALTERNATIVE_SMTP_IP_ADRESI : smtp;
        }

        internal static string SendHtml(PortalToplantiOutboxRepository repository, PortalToplantiOutboxItem item,
            string sender, Action<int, Guid, Exception> reportError)
        {
            // Keep SQL errors outside the SMTP catch. A failed commit must never become a negative SMTP result.
            using (var message = new MailMessage())
            {
                SmtpClient client = null;
                string error;
                try
                {
                    error = Prepare(message, item, sender);
                    if (error == null)
                        client = new SmtpClient(Server(repository)) { Timeout = 30000 };
                    else
                        PortalToplantiOutboxDispatcher.ReportFailure(reportError, item, new FormatException(error));
                }
                catch (System.Threading.ThreadAbortException) { throw; }
                catch (Exception failure)
                {
                    PortalToplantiOutboxDispatcher.ReportFailure(reportError, item, failure);
                    error = Describe(failure);
                }

                using (client)
                {
                    string state = repository.BeginHtmlAttempt(item, error);
                    if (state != "Processing") return state;
                    try
                    {
                        client.Send(message);
                    }
                    catch (System.Threading.ThreadAbortException) { throw; }
                    catch (Exception failure)
                    {
                        PortalToplantiOutboxDispatcher.ReportFailure(reportError, item, failure);
                        return repository.FinishHtml(item, false, Describe(failure));
                    }
                    return repository.FinishHtml(item, true, null);
                }
            }
        }

        private static string Prepare(MailMessage message, PortalToplantiOutboxItem item, string sender)
        {
            if (item.MeetingId.HasValue || item.DeliveryPlan != null || string.IsNullOrWhiteSpace(item.Payload))
                return "HTML e-posta içeriği veya kayıt biçimi geçersiz.";
            if (string.IsNullOrWhiteSpace(item.Subject) || item.Subject.Length > 500 || item.Subject.Any(char.IsControl)
                || item.Subject.IndexOfAny(new[] { '\u2028', '\u2029' }) >= 0)
                return "E-posta konusu boş veya geçersiz karakter içeriyor.";
            var recipient = SingleAddress(item.Recipient);
            if (recipient == null) return "Tek bir geçerli alıcı e-posta adresi gereklidir.";
            var from = SingleAddress(string.IsNullOrWhiteSpace(sender) ? "ikys@tskgv.org.tr" : sender);
            if (from == null) return "Sunucudaki JENGA gönderen adresi geçersiz.";

            message.From = from;
            message.To.Add(recipient);
            message.SubjectEncoding = Encoding.UTF8;
            message.BodyEncoding = Encoding.UTF8;
            message.Subject = item.Subject;
            message.IsBodyHtml = true;
            message.Body = item.Payload;
            return null;
        }

        private static MailAddress SingleAddress(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > 320 || value.Any(char.IsControl)
                || value.IndexOfAny(new[] { ',', ';', '<', '>', '\u2028', '\u2029' }) >= 0) return null;
            try
            {
                var address = new MailAddress(value);
                return address.Address == value && address.DisplayName.Length == 0 ? address : null;
            }
            catch (FormatException) { return null; }
        }

        // Only emit fixed descriptions and numeric SMTP codes. Never copy a server response.
        internal static string Describe(Exception error)
        {
            var smtp = error as SmtpException;
            int code = smtp == null ? 0 : (int)smtp.StatusCode;
            string suffix = code >= 400 && code <= 599 ? " (SMTP " + code.ToString(CultureInfo.InvariantCulture) + ")" : "";
            for (Exception cause = error; cause != null; cause = cause.InnerException)
            {
                var socket = cause as SocketException;
                var web = cause as WebException;
                if (cause is TimeoutException || (socket != null && socket.SocketErrorCode == SocketError.TimedOut)
                    || (web != null && web.Status == WebExceptionStatus.Timeout))
                    return "SMTP sunucusu zamanında yanıt vermedi. Zaman aşımı oluştu." + suffix;
                if ((socket != null && (socket.SocketErrorCode == SocketError.HostNotFound
                    || socket.SocketErrorCode == SocketError.NoData || socket.SocketErrorCode == SocketError.TryAgain))
                    || (web != null && web.Status == WebExceptionStatus.NameResolutionFailure))
                    return "SMTP sunucusunun adı DNS üzerinden çözümlenemedi." + suffix;
                if (cause is AuthenticationException || (web != null && (web.Status == WebExceptionStatus.TrustFailure
                    || web.Status == WebExceptionStatus.SecureChannelFailure)))
                    return "SMTP sunucusuyla güvenli TLS bağlantısı kurulamadı." + suffix;
                if (socket != null || (web != null && web.Status == WebExceptionStatus.ConnectFailure))
                    return "SMTP sunucusuna bağlanılamadı veya bağlantı kesildi." + suffix;
            }

            if (smtp == null)
                return error is FormatException ? "E-posta adresi veya ileti biçimi geçersiz."
                    : "Bildirim hazırlanamadı. İçeriği, alıcı bilgilerini ve sunucu ayarlarını kontrol edin.";

            // .NET Framework can surface a synchronous timeout without an inner exception.
            string response = smtp.Message ?? string.Empty;
            if (Contains(response, "timed out", "timeout", "zaman aşım"))
                return "SMTP işleminde zaman aşımı oluştu." + suffix;
            if (code == 538 || Contains(response, "STARTTLS", "TLS handshake", "SSL/TLS", "certificate", "sertifika"))
                return "SMTP sunucusuyla güvenli TLS bağlantısı kurulamadı." + suffix;
            if (code == 530 || code == 534 || code == 535 || code == 454 || Contains(response, "5.7.8", "5.7.57", "authentication required"))
                return "SMTP kimlik doğrulaması başarısız oldu." + suffix;
            if (code == 452 || Contains(response, "5.2.2", "4.2.2", "mailbox full", "over quota", "kutu dolu"))
                return "Alıcının posta kutusu veya sunucunun depolama alanı dolu." + suffix;
            if (Contains(response, "5.7.", "4.7.", "relay denied", "policy"))
                return "SMTP sunucusu gönderim kuralı nedeniyle iletiyi reddetti." + suffix;
            if (code == 550 || code == 551 || code == 553 || Contains(response, "5.1.1", "user unknown"))
                return "Alıcı bulunamadı veya posta kutusu kullanılamıyor." + suffix;
            if (code == 552) return "İleti veya posta kutusu boyut sınırı aşıldı." + suffix;
            if (code == 554) return "SMTP sunucusu gönderim kuralı nedeniyle iletiyi reddetti." + suffix;
            if (code == 421 || code < 0) return "SMTP sunucusuna bağlanılamadı veya bağlantı kesildi." + suffix;
            return "SMTP sunucusu iletiyi kabul etmedi." + suffix;
        }

        private static bool Contains(string response, params string[] terms)
        {
            return terms.Any(term => response.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0);
        }
    }
}
