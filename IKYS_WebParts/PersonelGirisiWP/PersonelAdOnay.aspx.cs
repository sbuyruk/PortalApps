using DAO.Repositories.IKYS;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Model.Services.IKYS;
using System;
using System.Web.UI.WebControls;
using Utility.Logging;

namespace IKYS_WebParts.PersonelGirisiWP
{
    public class PersonelAdOnay : LayoutsPageBase
    {
        protected Literal OnayDurumu;
        protected Button OnayBtn;
        private int personelId;
        private PortalLogContext context;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            context = PortalLogContext.FromCurrentRequest("IKYS", "PersonelGirisiWP");
            OnayBtn.Visible = false;
            try
            {
                if (!int.TryParse(Request.QueryString["PersonelId"], out personelId) || personelId <= 0)
                {
                    OnayDurumu.Text = "Personel bağlantısı geçersiz.";
                    return;
                }
                if (!IsPostBack) ViewState["PersonelId"] = personelId;
                if (!Equals(ViewState["PersonelId"], personelId))
                {
                    OnayDurumu.Text = "Personel bağlantısı değişti. Bildirimdeki bağlantıyı yeniden açın.";
                    return;
                }
                if (!PersonelAdService.IsAuthorized(context))
                {
                    OnayDurumu.Text = "Bu işlem için Bilgi Sistemleri onay yetkisi gerekiyor.";
                    return;
                }
                ShowStatus();
            }
            catch (Exception error) { ShowError(error); }
        }

        private void ShowStatus()
        {
            var row = PersonelAdRepository.Read(personelId, context);
            OnayBtn.Visible = false;
            if (row == null) { OnayDurumu.Text = "Bu personele ait hesap açılış talebi bulunamadı."; return; }
            string who = row["Adi"] + " " + row["Soyadi"] + " (Sicil No: " + row["SicilNo"] + "). ";
            var state = (AdHesapDurumu)(byte)row["AdHesapDurumu"];
            if (state == AdHesapDurumu.Eslestirildi) OnayDurumu.Text = who + "AD hesabı eşleştirildi.";
            else if (state == AdHesapDurumu.EslemeBekleniyor) OnayDurumu.Text = who + "Hesap açılışı onaylandı. Eşleştirme bağlantısı Bilgi Sistemlerine gönderildi.";
            else
            {
                bool confirmed = state == AdHesapDurumu.IkysBildirimiBekleniyor;
                OnayDurumu.Text = who + (confirmed ? "Onay kaydedildi. Eşleştirme bildirimi gönderilmeyi bekliyor." :
                    "Bu personelin AD hesabını açtıysanız onaylayabilirsiniz.");
                OnayBtn.Text = confirmed ? "Eşleştirme bildirimini gönder" : "AD hesabını açtığımı onaylıyorum";
                OnayBtn.Visible = true;
            }
        }

        protected void OnayBtn_Click(object sender, EventArgs e)
        {
            if (!OnayBtn.Visible) return;
            try
            {
                if (!SPUtility.ValidateFormDigest())
                {
                    OnayDurumu.Text = "Onay oturumu geçersiz. Bildirimdeki bağlantıyı yeniden açın.";
                    return;
                }
                PersonelAdService.Confirm(personelId, context);
                ShowStatus();
            }
            catch (Exception error) { ShowError(error); }
        }

        private void ShowError(Exception error)
        {
            PortalTechnicalLog.WriteError(context, "PersonelAd.Onay", error);
            OnayBtn.Visible = false;
            OnayDurumu.Text = "İşlem tamamlanamadı. Durumu kontrol etmek ve tekrar denemek için bağlantıyı yeniden açın. Başvuru kodu: " +
                context.OperationId.ToString("N");
        }
    }
}
