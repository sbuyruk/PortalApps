using Model.Ortak;
using System.ComponentModel.DataAnnotations;
using Model.Services.TBYS;
using Model.TBYS;
using System;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Utility.HelperClasses;
using Utility.Logging;
using TBYS_WebParts.Logging;
using Utility.ProjeGlobal;

namespace TBYS_WebParts.EnvanterdenCikarmaWP
{
    [ToolboxItemAttribute(false)]
    public partial class EnvanterdenCikarmaWP : WebPart
    {
        private readonly TasinmazHedefSecici hedefSecici = new TasinmazHedefSecici { ID = "HedefSecici", Visible = false };

        private PortalLogContext LoggingContext
        {
            get
            {
                return PortalLogContext.FromCurrentRequest("TBYS", "EnvanterdenCikarmaWP");
            }
        }

        // Uncomment the following SecurityPermission attribute only when doing Performance Profiling on a farm solution
        // using the Instrumentation method, and then remove the SecurityPermission attribute when the code is ready
        // for production. Because the SecurityPermission attribute bypasses the security check for callers of
        // your constructor, it's not recommended for production purposes.
        // [System.Security.Permissions.SecurityPermission(System.Security.Permissions.SecurityAction.Assert, UnmanagedCode = true)]
        public EnvanterdenCikarmaWP()
        {
        }

        protected override void OnLoad(EventArgs e)
        {
            if (!Page.IsPostBack) TbysWebPartLog.RecordOpened(LoggingContext);
            try
            {
                base.OnLoad(e);
            }
            catch (System.Threading.ThreadAbortException)
            {
                throw;
            }
            catch (Exception error)
            {
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.EnvanterdenCikarmaWP.Page_Load", error);
            }
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            InitializeControl();
            this.ChromeType = PartChromeType.None;
        }

        protected void HedefSecimAlani_Init(object sender, EventArgs e)
        {
            ((System.Web.UI.Control)sender).Controls.Add(hedefSecici);
        }
        private string TasinmazIdQS
        {
            get
            {

                if (ViewState["TasinmazId"] == null)
                {
                    if (Page.Request.QueryString["TasinmazId"] != null)
                    {
                        ViewState["TasinmazId"] = Page.Request.QueryString["TasinmazId"];
                    }
                    else
                    {
                        ViewState["TasinmazId"] = string.Empty;
                    }
                }
                return ViewState["TasinmazId"].ToString();
            }

            set
            {
                ViewState["TasinmazId"] = value;
            }
        }
        private string SenderAppQS
        {
            get
            {

                if (ViewState["SenderApp"] == null)
                {
                    if (Page.Request.QueryString["SenderApp"] != null)
                    {
                        ViewState["SenderApp"] = Page.Request.QueryString["SenderApp"];
                    }
                    else
                    {
                        ViewState["SenderApp"] = string.Empty;
                    }
                }
                return ViewState["SenderApp"].ToString();
            }

            set
            {
                ViewState["SenderApp"] = value;
            }
        }
        private string DestinationAppQS
        {
            get
            {

                if (ViewState["DestinationApp"] == null)
                {
                    if (Page.Request.QueryString["DestinationApp"] != null)
                    {
                        ViewState["DestinationApp"] = Page.Request.QueryString["DestinationApp"];
                    }
                    else
                    {
                        ViewState["DestinationApp"] = string.Empty;
                    }
                }
                return ViewState["DestinationApp"].ToString();
            }

            set
            {
                ViewState["DestinationApp"] = value;
            }
        }
        private string CurrentUserName
        {
            get
            {

                if (ViewState["CurrentUserName"] == null)
                {
                    ViewState["CurrentUserName"] = UtilityHelper.GetCurrentUserLoginName();
                }
                return ViewState["CurrentUserName"].ToString();
            }

            set
            {
                ViewState["CurrentUserName"] = value;
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                bool alreadyExited = DestinationAppQS == "ECD";
                var service = new TasinmazService(LoggingContext);
                var source = service.GetById(TasinmazIdQS.ConvertToInt());
                int state = alreadyExited ? ProjeConstants.TASINMAZ_ENVANTERDEN_CIKTI : ProjeConstants.TASINMAZ_ENVANTERDE;
                UpdateBtn.Visible = false;
                EnvanterdenCikarBtn.Visible = false;
                if (source == null || source.EnvanterdeMi != state || !EnvanterdenCikarmaFormunuDuzenle(source))
                {
                    Messages.Error("Taşınmazın güncel kaydını listeden açınız.");
                    return;
                }
                UpdateBtn.Visible = alreadyExited;
                EnvanterdenCikarBtn.Visible = !alreadyExited;
                if (alreadyExited)
                {
                    BagliHedefleriGoster(service.GetReplacementLinks(source.Id));
                    ViewState["KayitliCikarmaSebebi"] = source.EnvanterdenCikmaSebebi ?? string.Empty;
                }
                HedefButonunuAyarla();
                if (SadeceHedefSecimi)
                {
                    TitleLbl.Text = "Envanterden Çıkan Taşınmazın Hedefleri";
                    CikarmaSebebiDDL.Enabled = false;
                    BedelTxt.Disabled = true;
                    EnvanterdenCikmaTarTxt.Disabled = true;
                    AciklamaTxt.ReadOnly = true;
                    UpdateBtn.Visible = false;
                    UpdateBtn.Text = "Seçilen hedefleri kaydet";
                    if (!HedefSecBtn.Visible)
                    {
                        if (BagliHedefSayisi == 0)
                            Messages.Error("Bu taşınmazın güncel hedef durumunu kartından kontrol ediniz.");
                        return;
                    }
                    OpenTargetEditor(service, source);
                }
            }
        }
        private bool EnvanterdenCikarmaFormunuDuzenle(Tasinmaz tasinmaz)
        {
            bool formDolduMu = false;
            try
            {
                if (tasinmaz != null)
                {
                    IdLbl.Text = "#" + tasinmaz.Id;
                    AdiLbl.Text = OzetMetni(" · ",
                        string.IsNullOrWhiteSpace(tasinmaz.AdaNo) ? null : "Ada " + tasinmaz.AdaNo,
                        string.IsNullOrWhiteSpace(tasinmaz.ParselNo) ? null : "Parsel " + tasinmaz.ParselNo,
                        string.IsNullOrWhiteSpace(tasinmaz.BagimsizBolumNo) ? null : "Bölüm " + tasinmaz.BagimsizBolumNo);
                    KullanimSekliLbl.Text = OzetMetni(" · ", tasinmaz.KullanimSekli, tasinmaz.MulkiyetSekli, tasinmaz.KiraDurumu);
                    AdresLbl.Text = OzetMetni("", tasinmaz.Adres);
                    Il_IlceLbl.Text = OzetMetni(" / ", tasinmaz.Ilcesi, tasinmaz.Ili);
                    EnvanterdenCikarmaSebebiDDLDoldur(tasinmaz.EnvanterdeMi == ProjeConstants.TASINMAZ_ENVANTERDEN_CIKTI
                        ? tasinmaz.EnvanterdenCikmaSebebi : null);
                    BedelTxt.Value = tasinmaz.EnvanterdenCikmaBedeli.ReturnZeroIfNull().ToString();
                    EnvanterdenCikmaTarTxt.Value = tasinmaz.EnvanterdenCikmaTarihi.ConvertToDatetimeEmptyIfNull();
                    AciklamaTxt.Text = tasinmaz.Aciklama;
                    formDolduMu = true;
                }
            }
            catch (Exception exception)
            {
                if (exception is System.Threading.ThreadAbortException) throw;
                TbysWebPartLog.WriteError(LoggingContext, "TBYS.EnvanterdenCikarmaWP.EnvanterdenCikarmaFormunuDuzenle", exception);
                ExceptionHelper exh = new ExceptionHelper(exception);
                formDolduMu = false;
            }
            return formDolduMu;
        }
        private static string OzetMetni(string ayirici, params string[] alanlar)
        {
            var metin = string.Join(ayirici, alanlar.Where(alan => !string.IsNullOrWhiteSpace(alan)));
            return metin.Length == 0 ? "Belirtilmemiş" : HttpUtility.HtmlEncode(metin);
        }

        private void EnvanterdenCikarmaSebebiDDLDoldur(string kayitliSebep)
        {
            CikarmaSebebiDDL.Items.Clear();
            CikarmaSebebiDDL.Items.Add(new System.Web.UI.WebControls.ListItem("Çıkarma sebebini seçiniz", ""));
            foreach (TasinmazEdinmeKurali kural in TasinmazEdinmeKurali.Kurallar)
            {
                CikarmaSebebiDDL.Items.Add(kural.CikarmaSebebi);
            }
            if (string.IsNullOrWhiteSpace(kayitliSebep)) return;
            if (CikarmaSebebiDDL.Items.FindByValue(kayitliSebep) == null)
                CikarmaSebebiDDL.Items.Add(new System.Web.UI.WebControls.ListItem(kayitliSebep + " (eski kayıt)", kayitliSebep));
            CikarmaSebebiDDL.SelectedValue = kayitliSebep;
        }
        private void HedefButonunuAyarla()
        {
            var rule = TasinmazEdinmeKurali.Bul(CikarmaSebebiDDL.SelectedValue);
            HedefSecBtn.Visible = !hedefSecici.Visible && rule?.HedefEklenebilir(BagliHedefSayisi) == true;
            bool canEditExit = DestinationAppQS == "ECD" && !SadeceHedefSecimi && UpdateBtn.Visible;
            EnvantereAlBtn.Visible = canEditExit && BagliHedefSayisi == 0;
            EnvantereAlEngelLbl.Visible = canEditExit && BagliHedefSayisi > 0;
        }

        private int BagliHedefSayisi => (int?)ViewState["BagliHedefSayisi"] ?? 0;

        private void BagliHedefleriGoster(DataTable links)
        {
            HedefAyirOnayBtn.Visible = false;
            ViewState.Remove("AyrilacakHedef");
            ViewState["BagliHedefSayisi"] = links?.Rows.Count ?? 0;
            BagliHedefler.DataSource = links;
            BagliHedefler.DataBind();
            BagliHedeflerPanel.Visible = BagliHedefSayisi > 0;
        }

        protected void BagliHedefler_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName != "HedefAyir" || DestinationAppQS != "ECD" || !BagliHedeflerPanel.Visible) return;
            int index;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out index) || index < 0 || index >= BagliHedefler.DataKeys.Count)
            {
                Messages.Error("Hedef bağlantısı bulunamadı. Kartı yeniden açınız.");
                return;
            }

            var key = BagliHedefler.DataKeys[index];
            int linkId = Convert.ToInt32(key["BaglantiId"]);
            int targetId = Convert.ToInt32(key["HedefTasinmazId"]);
            ViewState["AyrilacakHedef"] = new[] { linkId, targetId };
            OnayBasligiLbl.Text = "Hedefi ayırmayı onayla";
            MesajLbl.Text = "#" + TasinmazIdQS.ConvertToInt() + " numaralı kaynak ile #" + targetId +
                " numaralı hedef arasındaki bağlantı kaldırılacak. Kartlar, envanter durumları, bağışlar ve diğer bağlantılar korunacak. Onaylıyor musunuz?";
            EnvantereAlOnayBtn.Visible = false;
            HedefAyirOnayBtn.Visible = true;
            UtilityHelper.ScriptCalistir("OpenModal();");
        }

        protected void HedefAyirOnayBtn_Click(object sender, EventArgs e)
        {
            bool detached = false;
            try
            {
                var pending = ViewState["AyrilacakHedef"] as int[];
                if (DestinationAppQS != "ECD" || !HedefAyirOnayBtn.Visible || pending == null || pending.Length != 2)
                    throw new ValidationException("Ayırmak istediğiniz hedefi yeniden seçiniz.");

                HedefAyirOnayBtn.Visible = false;
                ViewState.Remove("AyrilacakHedef");
                int sourceId = TasinmazIdQS.ConvertToInt();
                int targetId = pending[1];
                var service = new TasinmazService(LoggingContext);
                service.DetachReplacementTarget(sourceId, targetId, pending[0]);
                detached = true;
                BagliHedefleriGoster(service.GetReplacementLinks(sourceId));
                HedefButonunuAyarla();
                if (hedefSecici.Visible)
                    hedefSecici.RefreshTargets(service.GetReplacementTargets(sourceId, true));
                Messages.Success("#" + targetId + " numaralı hedefin bağlantısı kaldırıldı.");
            }
            catch (ValidationException error) when (!detached) { Messages.Error(error.Message); }
            catch (System.Threading.ThreadAbortException) { throw; }
            catch (Exception error)
            {
                if (detached)
                {
                    TbysWebPartLog.WriteError(LoggingContext, "TBYS.EnvanterdenCikarmaWP.HedefleriYenile", error);
                    Messages.Error("Hedef ayrıldı ancak liste yenilenemedi. Kartı yeniden açınız.");
                    return;
                }
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.EnvanterdenCikarmaWP.HedefAyir", error);
            }
        }

        protected void CikarmaSebebiDegisti(object sender, EventArgs e)
        {
            hedefSecici.Visible = false;
            EnvanterdenCikarNowBtn.Visible = false;
            HedefButonunuAyarla();
            var reason = CikarmaSebebiDDL.SelectedValue;
            if (HedefSecBtn.Visible && (TasinmazEdinmeKurali.TevhitMi(reason) || TasinmazEdinmeKurali.Bul(reason)?.YalnizTekKopya == true))
                HedefSecBtn_Click(sender, e);
        }

        protected void HedefSecBtn_Click(object sender, EventArgs e)
        {
            try
            {
                var service = new TasinmazService(LoggingContext);
                var source = service.GetById(TasinmazIdQS.ConvertToInt());
                bool alreadyExited = DestinationAppQS == "ECD";
                int state = alreadyExited ? ProjeConstants.TASINMAZ_ENVANTERDEN_CIKTI : ProjeConstants.TASINMAZ_ENVANTERDE;
                if (source == null || source.EnvanterdeMi != state)
                {
                    Messages.Error("Taşınmazın envanter durumu değişmiş. Listeyi yenileyiniz.");
                    return;
                }
                if (alreadyExited)
                {
                    BagliHedefleriGoster(service.GetReplacementLinks(source.Id));
                    HedefButonunuAyarla();
                }
                OpenTargetEditor(service, source);
            }
            catch (Exception error)
            {
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.EnvanterdenCikarmaWP.HedefSec", error);
            }
        }

        private void OpenTargetEditor(TasinmazService service, Tasinmaz source)
        {
            string reason = CikarmaSebebiDDL.SelectedValue;
            bool tevhit = TasinmazEdinmeKurali.TevhitMi(reason);
            bool exited = source.EnvanterdeMi == ProjeConstants.TASINMAZ_ENVANTERDEN_CIKTI;
            if (TasinmazEdinmeKurali.Bul(reason)?.HedefEklenebilir(BagliHedefSayisi) != true)
            {
                HedefSecBtn.Visible = false;
                hedefSecici.Visible = false;
                Messages.Error("Bu taşınmaz için başka hedef eklenemez.");
                return;
            }
            hedefSecici.Open(source, reason, !SadeceHedefSecimi,
                exited || tevhit ? service.GetReplacementTargets(source.Id, exited) : null,
                tevhit ? service.GetMergeSources(source.Id, source.EnvanterdeMi, reason) : null);
            HedefSecBtn.Visible = false;
            if (SadeceHedefSecimi) UpdateBtn.Visible = true;
        }

        private bool SadeceHedefSecimi
        {
            get { return DestinationAppQS == "ECD" && Page.Request.QueryString["HedefSec"] == "1"; }
        }

        private void RedirectToPage(string pageUrl)
        {
            try
            {
                string currentUrl = System.Web.HttpContext.Current.Request.Url.ToString();
                string newUrl = currentUrl.Substring(0, currentUrl.LastIndexOf("/")) + "/" + pageUrl;
                Page.Response.Redirect(newUrl);
            }
            catch (Exception ex)
            {
                if (ex is System.Threading.ThreadAbortException) throw;
                TbysWebPartLog.WriteError(LoggingContext, "TBYS.EnvanterdenCikarmaWP.RedirectToPage", ex);
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.EnvanterdenCikarmaWP.RedirectToPage", ex);
            }
        }
        protected void CloseBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string currentUrl = System.Web.HttpContext.Current.Request.Url.ToString();
                string newUrl = currentUrl.Substring(0, currentUrl.LastIndexOf("/")) + "/" + ProjeConstants.PAGE_HOME;
                Page.Response.Redirect(newUrl);
            }
            catch (Exception ex)
            {
                if (ex is System.Threading.ThreadAbortException) throw;
                TbysWebPartLog.WriteError(LoggingContext, "TBYS.EnvanterdenCikarmaWP.CloseBtn_Click", ex);
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.EnvanterdenCikarmaWP.CloseBtn_Click", ex);
            }
        }
        protected void BackBtn_Click(object sender, EventArgs e)
        {
            if (SenderAppQS.Equals("TD"))
                RedirectToPage(TasinmazListeGezintisi.Detaya(ProjeConstants.PAGE_TASINMAZ_GIRIS + "?EnvanterdeMi=" + (DestinationAppQS == "ECD" ? "0" : "1")
                    + "&TasinmazId=" + TasinmazIdQS + "&DestinationApp=TD"));
            else if (SenderAppQS.Equals("STL"))
                RedirectToPage(ProjeConstants.PAGE_ENVANTERDENCIKANTASINMAZ_LIST + "?TasinmazId=" + TasinmazIdQS);

        }
        protected void EnvanterdenCikarBtn_Click(object sender, EventArgs e)
        {

            try
            {
                var reason = CikarmaSebebiDDL.SelectedValue;
                if (string.IsNullOrEmpty(reason))
                {
                    Messages.Error("Çıkarma sebebini seçiniz.");
                    return;
                }
                var targets = hedefSecici.Read(reason);
                var extraSources = hedefSecici.ReadSources(reason);
                string sources = extraSources.Count == 0 ? "Taşınmaz" :
                    (extraSources.Count + 1) + " taşınmaz (#" + TasinmazIdQS.ConvertToInt() + ", #" + string.Join(", #", extraSources.Keys) + ")";
                if (targets.Count == 0)
                    MesajLbl.Text = sources + " hedef bağlanmadan envanterden çıkarılacak. Onaylıyor musunuz?";
                else if (targets[0].MevcutHedefId > 0)
                    MesajLbl.Text = sources + " envanterden çıkarılıp " + targets[0].MevcutHedefId + " numaralı hedefe bağlanacak. Onaylıyor musunuz?";
                else if (targets[0].KaynaktanKopyala)
                    MesajLbl.Text = sources + " envanterden çıkarılacak ve ana kaynaktan " + targets.Count + " kopya oluşturulacak. Onaylıyor musunuz?";
                else
                    MesajLbl.Text = sources + " envanterden çıkarılacak ve " + targets.Count + " yeni hedef oluşturulacak. Onaylıyor musunuz?";

                EnvanterdenCikarNowBtn.Visible = true;
                var openPopup = "OpenModal();";
                UtilityHelper.ScriptCalistir(openPopup);
            }
            catch (ValidationException error) { Messages.Error(error.Message); }
            catch (Exception ex)
            {
                if (ex is System.Threading.ThreadAbortException) throw;
                TbysWebPartLog.WriteError(LoggingContext, "TBYS.EnvanterdenCikarmaWP.EnvanterdenCikarBtn_Click", ex);
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.EnvanterdenCikarmaWP.EnvanterdenCikarBtn_Click", ex);
            }
        }
        protected void EnvantereAlBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (DestinationAppQS != "ECD" || SadeceHedefSecimi || !EnvantereAlBtn.Visible) return;
                var service = new TasinmazService(LoggingContext);
                var source = service.GetById(TasinmazIdQS.ConvertToInt());
                if (source == null || source.EnvanterdeMi != ProjeConstants.TASINMAZ_ENVANTERDEN_CIKTI)
                    throw new ValidationException("Taşınmazın envanter durumu değişmiş. Listeyi yenileyiniz.");

                BagliHedefleriGoster(service.GetReplacementLinks(source.Id));
                if (BagliHedefSayisi > 0)
                {
                    HedefButonunuAyarla();
                    throw new ValidationException("Bağlı hedefi olan taşınmaz yeniden envantere alınamaz.");
                }

                ViewState["EnvantereAlSurumu"] = source.DegistirmeTarihi;
                OnayBasligiLbl.Text = "Yeniden envantere almayı onayla";
                MesajLbl.Text = "#" + source.Id + " numaralı taşınmaz aynı kartla yeniden envantere alınacak. " +
                    "Çıkarma sebebi, tarihi ve bedeli temizlenecek. Bağlı bağışlar yeniden etkinleştirilecek. " +
                    "Kayıtlı açıklama korunacak. Formdaki kaydedilmemiş değişiklikler uygulanmayacak. Onaylıyor musunuz?";
                EnvantereAlOnayBtn.Visible = true;
                UtilityHelper.ScriptCalistir("OpenModal();");
            }
            catch (ValidationException error) { Messages.Error(error.Message); }
            catch (System.Threading.ThreadAbortException) { throw; }
            catch (Exception error)
            {
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.EnvanterdenCikarmaWP.EnvantereAl", error);
            }
        }

        protected void EnvantereAlOnayBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (DestinationAppQS != "ECD" || SadeceHedefSecimi || !EnvantereAlBtn.Visible ||
                    !EnvantereAlOnayBtn.Visible || !(ViewState["EnvantereAlSurumu"] is DateTime))
                    throw new ValidationException("Taşınmazı yeniden envantere almak için işlemi tekrar onaylayınız.");

                int id = TasinmazIdQS.ConvertToInt();
                var version = (DateTime)ViewState["EnvantereAlSurumu"];
                ViewState.Remove("EnvantereAlSurumu");
                EnvantereAlOnayBtn.Visible = false;
                new TasinmazService(LoggingContext).RestoreInventory(id, version);
                RedirectToPage(TasinmazListeGezintisi.Detaya(ProjeConstants.PAGE_TASINMAZ_GIRIS +
                    "?DestinationApp=TD&EnvanterdeMi=1&TasinmazId=" + id));
            }
            catch (ValidationException error) { Messages.Error(error.Message); }
            catch (System.Threading.ThreadAbortException) { throw; }
            catch (Exception error)
            {
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.EnvanterdenCikarmaWP.EnvantereAlOnay", error);
            }
        }

        protected void UpdateBtn_Click(object sender, EventArgs e)
        {
            SaveExit(true);
        }

        protected void EnvanterdenCikarNowBtn_Click(object sender, EventArgs e)
        {
            SaveExit(false);
        }

        private void SaveExit(bool alreadyExited)
        {
            try
            {
                string reason = CikarmaSebebiDDL.SelectedValue;
                var targets = hedefSecici.Read(reason);
                var extraSources = hedefSecici.ReadSources(reason);
                var service = new TasinmazService(LoggingContext);
                if (SadeceHedefSecimi)
                {
                    service.SetTargetsAfterExit(TasinmazIdQS.ConvertToInt(), reason, targets, extraSources.Keys, BagliHedefSayisi);
                    RedirectToPage(TasinmazListeGezintisi.Detaya(ProjeConstants.PAGE_TASINMAZ_GIRIS + "?DestinationApp=TD&EnvanterdeMi=0&TasinmazId=" + TasinmazIdQS.ConvertToInt()));
                    return;
                }
                service.SaveInventoryExit(TasinmazIdQS.ConvertToInt(), alreadyExited, reason,
                    EnvanterdenCikmaTarTxt.Value.ConvertToDatetime(), BedelTxt.Value.ConvertToDecimal(), AciklamaTxt.Text,
                    targets, extraSources, BagliHedefSayisi, (string)ViewState["KayitliCikarmaSebebi"]);
                if (alreadyExited)
                {
                    ViewState["KayitliCikarmaSebebi"] = reason;
                    EnvanterdenCikarmaSebebiDDLDoldur(reason);
                    if (targets.Count > 0) hedefSecici.Visible = false;
                    BagliHedefleriGoster(service.GetReplacementLinks(TasinmazIdQS.ConvertToInt()));
                    HedefButonunuAyarla();
                    Messages.Success(targets.Count > 0 ? "Taşınmaz güncellendi ve hedefler bağlandı." : "Taşınmaz güncellendi.");
                    return;
                }
                RedirectToPage(ProjeConstants.PAGE_ENVANTERDENCIKANTASINMAZ_LIST + "?SecilenId=" + TasinmazIdQS);
            }
            catch (ValidationException error) { Messages.Error(error.Message); }
            catch (System.Threading.ThreadAbortException) { throw; }
            catch (Exception error)
            {
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.EnvanterdenCikarmaWP.SaveExit", error);
            }
        }
    }
}
