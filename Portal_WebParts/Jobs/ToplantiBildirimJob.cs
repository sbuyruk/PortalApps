using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Model.Services.Portal;
using System;
using System.Configuration;
using System.IO;
using System.Runtime.InteropServices;
using System.Web.Configuration;

namespace Portal_WebParts.Jobs
{
    [Guid("31a1210c-fd92-4a84-b153-3ff34d57926e")]
    public sealed class ToplantiBildirimJob : SPJobDefinition
    {
        public const string JobName = "portalapps-toplanti-bildirim";
        private static readonly SPDiagnosticsCategory Category = new SPDiagnosticsCategory(
            "PortalApps Toplantı Bildirimleri", TraceSeverity.Medium, EventSeverity.Error);

        // SharePoint needs a public parameterless constructor to restore persisted jobs.
        public ToplantiBildirimJob() { }

        public ToplantiBildirimJob(SPWebApplication application)
            : base(JobName, application, null, SPJobLockType.Job)
        {
            Title = "PortalApps Toplantı Bildirimleri";
        }

        public override string Description
        {
            get { return "PortalApps toplantı bildirimlerini ve JENGA e-postalarını ortak kuyruktan gönderir."; }
        }

        public override void Execute(Guid targetInstanceId)
        {
            try
            {
                string sender;
                string connectionString = ReadSettings(WebApplication, out sender);
                var result = PortalToplantiOutboxDispatcher.ProcessPending(connectionString, 20, WriteFailure, sender);
                SPDiagnosticsService.Local.WriteTrace(0, Category,
                    result.Incomplete > 0 ? TraceSeverity.Unexpected : TraceSeverity.Medium,
                    "QueueVersion=20261223; WebApplicationId={0}; Processed={1}; Sent={2}; Incomplete={3}",
                    new object[] { WebApplication.Id, result.Processed, result.Sent, result.Incomplete });
                if (result.Incomplete > 0)
                    throw new InvalidOperationException(
                        "Bazı e-posta bildirimleri gönderilemedi. Bildirim kuyruğunu ve ULS kayıtlarını kontrol edin.");
            }
            catch (System.Threading.ThreadAbortException) { throw; }
            catch (Exception error)
            {
                WriteFailure(0, Guid.Empty, error);
                // Do not expose configuration values or raw SMTP/SQL errors in timer job history.
                throw new InvalidOperationException(
                    "E-posta bildirim görevi tamamlanamadı. Bildirim kuyruğunu, servis hesabının erişimini ve ULS kayıtlarını kontrol edin.");
            }
        }

        internal static string ReadConnectionString(SPWebApplication application)
        {
            string sender;
            return ReadSettings(application, out sender);
        }

        private static string ReadSettings(SPWebApplication application, out string sender)
        {
            if (application == null || application.IsAdministrationWebApplication)
                throw new InvalidOperationException("Toplantı bildirimleri için içerik web uygulamasını seçin.");
            if (!application.IisSettings.ContainsKey(SPUrlZone.Default))
                throw new InvalidOperationException("Web uygulamasının varsayılan bölge ayarları bulunamadı.");

            // OWSTIMER has no HTTP context. Read this application's configuration on every run;
            // never persist credentials in the SharePoint configuration database.
            string directory = application.IisSettings[SPUrlZone.Default].Path.FullName;
            if (!File.Exists(Path.Combine(directory, "web.config")))
                throw new InvalidOperationException("Web uygulamasının web.config dosyası bu sunucuda bulunamadı.");
            var map = new WebConfigurationFileMap();
            map.VirtualDirectories.Add("/", new VirtualDirectoryMapping(directory, true));
            // The site name belongs to this file map. Without an explicit name, activation
            // inherits Central Administration's hosting site ID, which does not match the map.
            string mappedSite = application.Id.ToString("D");
            Configuration configuration = WebConfigurationManager.OpenMappedWebConfiguration(map, "/", mappedSite);
            ConnectionStringSettings connection = configuration.ConnectionStrings.ConnectionStrings["TSKGV_Connection"];
            if (connection == null || string.IsNullOrWhiteSpace(connection.ConnectionString))
                throw new ConfigurationErrorsException("Web uygulamasında TSKGV_Connection bağlantısı bulunamadı.");
            var setting = configuration.AppSettings.Settings["PortalApps.JengaMailFrom"];
            sender = setting == null ? null : setting.Value;
            return connection.ConnectionString;
        }

        private void WriteFailure(int outboxId, Guid operationId, Exception error)
        {
            try
            {
                // No recipient addresses, message bodies, connection strings or exception messages.
                SPDiagnosticsService.Local.WriteTrace(0, Category, TraceSeverity.Unexpected,
                    "WebApplicationId={0}; OutboxId={1}; OperationId={2}; ExceptionType={3}; HResult={4}",
                    new object[] { WebApplication == null ? Guid.Empty : WebApplication.Id,
                        outboxId, operationId, error.GetType().FullName, error.HResult });
            }
            catch (Exception)
            {
                // Diagnostics must not interrupt delivery or queue persistence.
            }
        }
    }
}
