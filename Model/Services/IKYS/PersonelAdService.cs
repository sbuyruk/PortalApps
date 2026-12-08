using DAO.Ortak;
using DAO.Repositories.IKYS;
using Microsoft.SharePoint;
using Model.IKYS;
using Model.Ortak;
using System;
using System.Collections.Generic;
using System.Data;
using System.DirectoryServices.AccountManagement;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Hosting;
using System.Web.Security;
using Utility.HelperClasses;
using Utility.Logging;
using Utility.ProjeGlobal;

namespace Model.Services.IKYS
{
    public sealed class PersonelAdAccount
    {
        public string UserName { get; internal set; }
        public string Email { get; internal set; }
        public string DisplayName { get; internal set; }
        public string Label { get { return DisplayName + " (" + UserName + ")" +
            (string.IsNullOrWhiteSpace(Email) ? "" : " — " + Email); } }
    }

    public static class PersonelAdService
    {
        private const string Domain = "TSKGV";
        private const string IkysGroup = "IkysAdEslemeMailGrubu";
        private const string PersonnelGroup = "IkysPersonelAdGrubu";
        private const string ConfirmationPath = "/_layouts/15/IKYS_WebParts/PersonelAdOnay.aspx";

        // Consume principals inside the impersonation scope and dispose directory handles as we go.
        private static IEnumerable<PersonelAdAccount> ReadGroup(string key, PortalLogContext context)
        {
            string setting = UtilityHelper.ParametreDegeriSorgula(key, context);
            if (string.IsNullOrWhiteSpace(setting)) throw new InvalidOperationException("AD grup parametresi eksik: " + key);
            string name = setting.Split('@')[0].Trim();
            using (HostingEnvironment.Impersonate())
            using (var domain = new PrincipalContext(ContextType.Domain, Domain))
            using (var group = GroupPrincipal.FindByIdentity(domain, IdentityType.SamAccountName, name))
            {
                if (group == null) throw new InvalidOperationException("Tanımlı AD grubu bulunamadı: " + key);
                using (var members = group.GetMembers(true))
                {
                    foreach (Principal member in members)
                    using (member)
                    {
                        var user = member as UserPrincipal;
                        if (user == null || user.Enabled != true ||
                            string.IsNullOrWhiteSpace(user.SamAccountName) || user.Sid == null ||
                            !user.Sid.IsEqualDomainSid(group.Sid)) continue;
                        yield return new PersonelAdAccount { UserName = user.SamAccountName.Trim(),
                            DisplayName = user.DisplayName, Email = user.EmailAddress };
                    }
                }
            }
        }

        public static bool IsAuthorized(bool forIkys, PortalLogContext context)
        {
            const string windowsClaim = "i:0#.w|";
            string login = context.UserLogin;
            if (login.StartsWith(windowsClaim, StringComparison.OrdinalIgnoreCase))
                login = login.Substring(windowsClaim.Length);
            if (!login.StartsWith(Domain + "\\", StringComparison.OrdinalIgnoreCase)) return false;
            string name = login.Substring(Domain.Length + 1);
            return ReadGroup(forIkys ? IkysGroup : ProjeConstants.PARAM_BILGISISTEM_MAILGRUBU, context)
                .Any(user => string.Equals(user.UserName, name, StringComparison.OrdinalIgnoreCase));
        }

        public static List<PersonelAdAccount> Available(PortalLogContext context)
        {
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            DataTable assigned = PersonelAdRepository.AssignedAccounts(context);
            if (assigned != null)
                foreach (DataRow row in assigned.Rows)
                    names.Add(Convert.ToString(row["KullaniciAdi"]).Trim());
            return ReadGroup(PersonnelGroup, context).Where(a => !names.Contains(a.UserName))
                .OrderBy(a => a.DisplayName, StringComparer.CurrentCultureIgnoreCase).ThenBy(a => a.UserName).ToList();
        }

        public static bool Match(int id, string selectedUserName, PortalLogContext context)
        {
            if (string.IsNullOrWhiteSpace(selectedUserName) || !IsAuthorized(true, context)) return false;
            // Read AD again on POST, before opening the SQL transaction.
            var account = ReadGroup(PersonnelGroup, context).FirstOrDefault(a =>
                string.Equals(a.UserName, selectedUserName, StringComparison.OrdinalIgnoreCase));
            if (account == null) return false;
            var personnel = new PersonelService();
            var contacts = new IletisimBilgileriService();
            using (var transaction = new SqlTransactionContext())
            {
                var person = personnel.GetById(id, transaction, context);
                if (person == null || !string.IsNullOrWhiteSpace(person.KullaniciAdi) ||
                    !PersonelAdRepository.TryMarkMatched(id, account.UserName, transaction)) return false;
                person.KullaniciAdi = account.UserName;
                if (!personnel.UpdateMatchedAccount(person, transaction, context)) return false;
                if (!string.IsNullOrWhiteSpace(account.Email))
                {
                    var contact = contacts.GetByPersonelId(id, transaction, context);
                    if (contact == null) return false;
                    contact.InternetEPosta = account.Email;
                    if (!contacts.Update(contact, transaction, context)) return false;
                }
                transaction.Complete();
                return true;
            }
        }

        public static void Confirm(int id, PortalLogContext context)
        {
            if (!IsAuthorized(false, context)) throw new UnauthorizedAccessException("Onay yetkiniz bulunmuyor.");
            using (var transaction = new SqlTransactionContext())
            {
                PersonelAdRepository.Confirm(id, transaction);
                transaction.Complete();
            }
            // A repeated confirmation can retry a failed delivery without changing the original approval.
            SendPendingMail(id, true, context);
        }

        public static void SendPendingMail(int id, bool forIkys, PortalLogContext context)
        {
            DataRow item = PersonelAdRepository.Read(id, context);
            if (item == null) throw new InvalidOperationException("AD hesap talebi bulunamadı.");
            var pending = forIkys ? AdHesapDurumu.IkysBildirimiBekleniyor : AdHesapDurumu.ItBildirimiBekleniyor;
            if ((byte)item["AdHesapDurumu"] != (byte)pending) return;
            string idText = id.ToString(CultureInfo.InvariantCulture);
            string subject = forIkys ? "Personelin AD hesabı eşleştirmeye hazır" : "Yeni personel girişi";
            string url = NotificationUrl(idText, forIkys);
            string action = forIkys ? "Personeli aç ve AD hesabını eşleştir" : "AD hesabını açtıktan sonra onayla";
            string body = HttpUtility.HtmlEncode(item["Adi"] + " " + item["Soyadi"]) + " (Sicil No: " +
                HttpUtility.HtmlEncode(Convert.ToString(item["SicilNo"])) + ")<p><a href=\"" + HttpUtility.HtmlAttributeEncode(url) +
                "\">" + action + "</a></p>";
            if (!forIkys)
                body += IKYSOrtak.PersonelBilgileriTablosunuOlustur(new PersonelItem(context) { PersonelId = id }, subject);
            string key = forIkys ? IkysGroup : ProjeConstants.PARAM_BILGISISTEM_MAILGRUBU;
            string to = string.Join(";", ReadGroup(key, context).Select(a => a.Email)
                .Where(email => !string.IsNullOrWhiteSpace(email)).Distinct(StringComparer.OrdinalIgnoreCase));
            string smtp = UtilityHelper.ParametreDegeriSorgula(ProjeConstants.PARAM_SMTP_ADRESI_LBL, context);
            // Concurrent requests compete for the same transition; an SMTP failure rolls it back.
            using (var transaction = new SqlTransactionContext())
            {
                if (!PersonelAdRepository.AdvanceNotification(id, forIkys, transaction)) return;
                MailHelper.EPostaGonderVeyaHataVer("IKYS <ikys@tskgv.org.tr>", to, subject, body, smtp);
                transaction.Complete();
            }
        }

        private static string NotificationUrl(string id, bool forIkys)
        {
            var url = new UriBuilder(SPContext.Current.Web.Url);
            var request = HttpContext.Current.Request;
            const string purpose = "IKYS.PersonelGirisi.EditPage";
            if (forIkys)
            {
                // Older approval links have no page token and use the standard IKYS page.
                string token = request.QueryString["Sayfa"];
                url.Path = string.IsNullOrEmpty(token)
                    ? "/YonetimBirimleri/PersonelVeIdariIslerSubesi/Sayfalar/" + ProjeConstants.PAGE_PERSONEL_EDIT
                    : Encoding.UTF8.GetString(MachineKey.Unprotect(HttpServerUtility.UrlTokenDecode(token), purpose, id));
                url.Query = "DestinationApp=PerD&PersonelId=" + id;
            }
            else
            {
                byte[] path = Encoding.UTF8.GetBytes(request.Url.AbsolutePath);
                string token = HttpServerUtility.UrlTokenEncode(MachineKey.Protect(path, purpose, id));
                url.Path = ConfirmationPath;
                url.Query = "PersonelId=" + id + "&Sayfa=" + token;
            }
            return url.Uri.AbsoluteUri;
        }
    }
}
