using Model.Ortak;
using Model.Services.TBYS;
using Model.TBYS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Utility.HelperClasses;
using Utility.ProjeGlobal;
using Utility.Logging;
using TBYS_WebParts.Logging;

namespace TBYS_WebParts.BagimsizBolumWP
{
    [ToolboxItemAttribute(false)]
    public partial class BagimsizBolumWP : WebPart
    {
        private PortalLogContext LoggingContext
        {
            get
            {
                return PortalLogContext.FromCurrentRequest("TBYS", "BagimsizBolumWP")
                    .WithEntity("Tasinmaz", TasinmazIdQS.ConvertToInt());
            }
        }
        private PortalLogContext SectionContext(int recordId)
        {
            return recordId > 0 ? LoggingContext.WithEntity("BagimsizBolum", recordId) : LoggingContext;
        }
        private void ReportError(string operation, Exception error, PortalLogContext context = null)
        {
            TbysWebPartLog.ReportError(context ?? LoggingContext, "TBYS.BagimsizBolumWP." + operation, error);
        }
        // Uncomment the following SecurityPermission attribute only when doing Performance Profiling on a farm solution
        // using the Instrumentation method, and then remove the SecurityPermission attribute when the code is ready
        // for production. Because the SecurityPermission attribute bypasses the security check for callers of
        // your constructor, it's not recommended for production purposes.
        // [System.Security.Permissions.SecurityPermission(System.Security.Permissions.SecurityAction.Assert, UnmanagedCode = true)]
        public BagimsizBolumWP()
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
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.BagimsizBolumWP.Page_Load", error);
            }
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            InitializeControl();
            this.ChromeType = PartChromeType.None;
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
        private string EnvanterdeMiQS
        {
            get
            {

                if (ViewState["EnvanterdeMi"] == null)
                {
                    if (Page.Request.QueryString["EnvanterdeMi"] != null)
                    {
                        ViewState["EnvanterdeMi"] = Page.Request.QueryString["EnvanterdeMi"];
                    }
                    else
                    {
                        ViewState["EnvanterdeMi"] = string.Empty;
                    }
                }
                return ViewState["EnvanterdeMi"].ToString();
            }

            set
            {
                ViewState["EnvanterdeMi"] = value;
            }
        }
        private IFormatProvider TrCulture = new CultureInfo(ProjeConstants.CULTUREINFO, true);
        protected void Page_Load(object sender, EventArgs e)
        {
            Tasinmaz tasinmaz = new Tasinmaz();
            tasinmaz = new TasinmazService(LoggingContext).Select(TasinmazIdQS.ConvertToInt(), LoggingContext);
            if (tasinmaz != null)
            {
                BagimsizBolumTablosunuDoldur(tasinmaz);
                AdresTxt.Text = tasinmaz.Adres;
            }

        }
        private void BagimsizBolumTableHeaders()
        {
            BagimsizBolumTable.Rows.Clear();
            TableHeaderRow th = new TableHeaderRow();
            TableHeaderCell siraCell = new TableHeaderCell();
            siraCell.Text = "Sira";
            TableHeaderCell AdresCell = new TableHeaderCell();
            AdresCell.Text = "Adres";
            TableHeaderCell BolumCell = new TableHeaderCell();
            BolumCell.Text = "Bölüm No";
            TableHeaderCell NitelikCell = new TableHeaderCell();
            NitelikCell.Text = "Nitelik";
            TableHeaderCell BBBrutAlanCell = new TableHeaderCell();
            BBBrutAlanCell.Text = "Brüt Alan";
            TableHeaderCell BBNetAlanCell = new TableHeaderCell();
            BBNetAlanCell.Text = "Net Alan";
            TableHeaderCell KullanimAmaciCell = new TableHeaderCell();
            KullanimAmaciCell.Text = "Kullanım Şekli";
            TableHeaderCell AciklamaCell = new TableHeaderCell();
            AciklamaCell.Text = "Açiklama";
            TableHeaderCell MuhasebeyeKayitliDegerCell = new TableHeaderCell();
            MuhasebeyeKayitliDegerCell.Text = "Muhasebeye Kayıtlı Değer";
            TableHeaderCell TahminiRayicDegeriCell = new TableHeaderCell();
            TahminiRayicDegeriCell.Text = "Tahmini Rayiç Değeri";
            TableHeaderCell EmlakBeyanDegeriCell = new TableHeaderCell();
            EmlakBeyanDegeriCell.Text = "Emlak Beyan Değeri";
            TableHeaderCell YaklasikPiyasaDegeriCell = new TableHeaderCell();
            YaklasikPiyasaDegeriCell.Text = "Yaklaşık Piyasa Değeri";
            TableHeaderCell DuzenleCell = new TableHeaderCell();
            DuzenleCell.Text = "Düzenle";
            TableHeaderCell SilCell = new TableHeaderCell();
            SilCell.Text = "Sil";


            th.Controls.Add(siraCell);
            th.Controls.Add(AdresCell);
            th.Controls.Add(BolumCell);
            th.Controls.Add(NitelikCell);
            th.Controls.Add(BBBrutAlanCell);
            th.Controls.Add(BBNetAlanCell);
            th.Controls.Add(KullanimAmaciCell);
            th.Controls.Add(AciklamaCell);
            th.Controls.Add(MuhasebeyeKayitliDegerCell);
            th.Controls.Add(TahminiRayicDegeriCell);
            th.Controls.Add(EmlakBeyanDegeriCell);
            th.Controls.Add(YaklasikPiyasaDegeriCell);
            th.Controls.Add(DuzenleCell);
            th.Controls.Add(SilCell);
            BagimsizBolumTable.Controls.Add(th);
        }
        private void BagimsizBolumTablosunuDoldur(Tasinmaz tasinmaz)
        {
            AdiLbl.Text = " Taşınmaz : " + tasinmaz.KullanimSekli + " " + tasinmaz.Ili + " " + tasinmaz.Ilcesi;
            IdLbl.Text = tasinmaz.Id + "";
            //Column headers
            BagimsizBolumTableHeaders();
            BagimsizBolum bt = new BagimsizBolum();
            List<BagimsizBolum> list = new BagimsizBolumService(LoggingContext).GetByTasinmazId(tasinmaz.Id);
            int SiraNo = 1;
            foreach (BagimsizBolum bagimsizBolum in list)
            {
                TableRow row = new TableRow();

                TableCell SiranoCell = new TableCell();

                SiranoCell.Text = SiraNo++ + "";
                row.Controls.Add(SiranoCell);

                TableCell AdresCell = new TableCell();
                AdresCell.Text = tasinmaz.Adres;
                row.Controls.Add(AdresCell);

                TableCell BolumNoCell = new TableCell();
                BolumNoCell.Text = bagimsizBolum.BolumNo;
                row.Controls.Add(BolumNoCell);
                 
                TableCell NitelikCell = new TableCell();
                NitelikCell.Text = bagimsizBolum.Nitelik;
                row.Controls.Add(NitelikCell);
                
                TableCell BBBrutAlanCell = new TableCell();
                BBBrutAlanCell.Text = bagimsizBolum.BBBrutAlan.ToString("N", TrCulture);
                row.Controls.Add(BBBrutAlanCell);

                TableCell BBNetAlanCell = new TableCell();
                BBNetAlanCell.Text = bagimsizBolum.BBNetAlan.ToString("N", TrCulture);
                row.Controls.Add(BBNetAlanCell);

                TableCell KullanimAmaciCell = new TableCell();
                KullanimAmaciCell.Text = bagimsizBolum.KullanimAmaci;
                row.Controls.Add(KullanimAmaciCell);

                TableCell AciklamaCell = new TableCell();
                AciklamaCell.Text = bagimsizBolum.Aciklama;
                row.Controls.Add(AciklamaCell);

                TableCell MuhasebeyeKayitliDegerCell = new TableCell();
                MuhasebeyeKayitliDegerCell.Text = bagimsizBolum.MuhasebeyeKayitliDeger.ToString("N", TrCulture);
                MuhasebeyeKayitliDegerCell.HorizontalAlign = HorizontalAlign.Right;
                row.Controls.Add(MuhasebeyeKayitliDegerCell);

                TableCell TahminiRayicDegeriCell = new TableCell();
                TahminiRayicDegeriCell.Text = bagimsizBolum.TahminiRayicDegeri.ToString("N", TrCulture);
                TahminiRayicDegeriCell.HorizontalAlign = HorizontalAlign.Right;
                row.Controls.Add(TahminiRayicDegeriCell);

                TableCell EmlakBeyanDegeriCell = new TableCell();
                EmlakBeyanDegeriCell.Text = bagimsizBolum.EmlakBeyanDegeri.ToString("N", TrCulture);
                EmlakBeyanDegeriCell.HorizontalAlign = HorizontalAlign.Right;
                row.Controls.Add(EmlakBeyanDegeriCell);

                TableCell YaklasikPiyasaDegeriCell = new TableCell();
                YaklasikPiyasaDegeriCell.Text = bagimsizBolum.YaklasikPiyasaDegeri.ToString("N", TrCulture);
                YaklasikPiyasaDegeriCell.HorizontalAlign = HorizontalAlign.Right;
                row.Controls.Add(YaklasikPiyasaDegeriCell);

                //DuzenleButonu ve Cell ekle
                TableCell DuzenleCell = new TableCell();
                LinkButton DuzenleBtn = new LinkButton();
                DuzenleBtn.Text = "Düzenle";
                DuzenleBtn.CssClass = "btn btn-outline-primary";
                DuzenleBtn.Click += delegate
                {
                    BagimsizBolumDuzenleModalAc(tasinmaz, bagimsizBolum);
                };
                DuzenleCell.Controls.Add(DuzenleBtn);
                row.Controls.Add(DuzenleCell);

                BagimsizBolumTable.Controls.Add(row);



                TableCell SilCell = new TableCell();
                LinkButton SilBtn = new LinkButton();
                SilBtn.Text = "Sil";
                SilBtn.CssClass = "btn btn-outline-danger";
                SilBtn.Click += delegate
                {
                    BagimsizBolumSilModalAc(tasinmaz, bagimsizBolum);
                };
                SilCell.Controls.Add(SilBtn);
                row.Controls.Add(SilCell);

                BagimsizBolumTable.Controls.Add(row);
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
                TbysWebPartLog.WriteError(LoggingContext, "TBYS.BagimsizBolumWP.CloseBtn_Click", ex);
                ReportError("Unhandled", ex);
            }
        }
        protected void TasinmazaGitBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string currentUrl = System.Web.HttpContext.Current.Request.Url.ToString();
                string newUrl = currentUrl.Substring(0, currentUrl.LastIndexOf("/")) + "/" + ProjeConstants.PAGE_TASINMAZ_GIRIS + "?DestinationApp=TD&TasinmazId=" + TasinmazIdQS + "&EnvanterdeMi=" + EnvanterdeMiQS;
                Page.Response.Redirect(TasinmazListeGezintisi.Detaya(newUrl));
            }
            catch (Exception ex)
            {
                if (ex is System.Threading.ThreadAbortException) throw;
                TbysWebPartLog.WriteError(LoggingContext, "TBYS.BagimsizBolumWP.TasinmazaGitBtn_Click", ex);
                ReportError("Unhandled", ex);
            }
        }
        protected void BagimsizBolumBtn_Click(object sender, EventArgs e)
        {
            Tasinmaz tasinmaz = new Tasinmaz();
            tasinmaz = new TasinmazService(LoggingContext).Select(TasinmazIdQS.ConvertToInt(), LoggingContext);
            if (tasinmaz != null)
            {
                BagimsizBolumEkleModalAc(tasinmaz);
            }
        }
        private void BagimsizBolumEkleModalAc(Tasinmaz tasinmaz)
        {
            PortalLogContext context = LoggingContext;
            try
            {
                KullanimAmaciDDLDoldur();
                BagimsizBolumHeaderLbl.InnerText = "Bağımsız Bölüm Ekleme";
                AdresTxt.Text = tasinmaz.Adres;
                BolumNoTxt.Text = string.Empty;
                BBBrutAlanTxt.Text = string.Empty;
                BBNetAlanTxt.Text = string.Empty;
                UtilityHelper.SetDDLValue(KullanimAmaciDDL, ProjeConstants.KIRALAMAAMACI_MESKEN);
                AciklamaTxt.Text = string.Empty;

                AciklamaTxt.Enabled = true;
                BolumNoTxt.Enabled = true;


                KaydetBtn.Visible = true;
                GuncelleBtn.Visible = false;
                SilBtn.Visible = false;
                MessageLbl.Visible = false;
                UtilityHelper.ScriptCalistir("BagimsizBolumModal();");
            }
            catch (System.Threading.ThreadAbortException) { throw; }
            catch (Exception error)
            {
                TbysWebPartLog.ReportError(context, "TBYS.BagimsizBolumWP.BagimsizBolumEkleModalAc", error);
            }
        }
        private void BagimsizBolumDuzenleModalAc(Tasinmaz tasinmaz, BagimsizBolum bagimsizBolum)
        {
            PortalLogContext context = SectionContext(bagimsizBolum == null ? 0 : bagimsizBolum.Id);
            try
            {
                KullanimAmaciDDLDoldur();
                BagimsizBolumHeaderLbl.InnerText = "Bağımsız Bölüm Düzenleme";
                ParamBagimsizBolumIdLbl.Text = bagimsizBolum.Id.ToString();
                AdresTxt.Text = tasinmaz.Adres;
                BolumNoTxt.Text = bagimsizBolum.BolumNo;
                NitelikTxt.Text = bagimsizBolum.Nitelik;
                BBBrutAlanTxt.Text = bagimsizBolum.BBBrutAlan.ToString("N", TrCulture);
                BBNetAlanTxt.Text = bagimsizBolum.BBNetAlan.ToString("N", TrCulture);
                KullanimAmaciDDL.SelectedValue = bagimsizBolum.KullanimAmaci;
                AciklamaTxt.Text = bagimsizBolum.Aciklama;
                MuhasebeyeKayitliDegerTxt.Text = bagimsizBolum.MuhasebeyeKayitliDeger.ToString("N", TrCulture);
                TahminiRayicDegeriTxt.Text = bagimsizBolum.TahminiRayicDegeri.ToString("N", TrCulture);
                EmlakBeyanDegeriTxt.Text = bagimsizBolum.EmlakBeyanDegeri.ToString("N", TrCulture);
                YaklasikPiyasaDegeriTxt.Text = bagimsizBolum.YaklasikPiyasaDegeri.ToString("N", TrCulture);

                AciklamaTxt.Enabled = true;
                BolumNoTxt.Enabled = true;

                KaydetBtn.Visible = false;
                GuncelleBtn.Visible = true;
                SilBtn.Visible = false;
                MessageLbl.Visible = false;

                UtilityHelper.ScriptCalistir("BagimsizBolumModal();");
            }
            catch (System.Threading.ThreadAbortException) { throw; }
            catch (Exception error)
            {
                TbysWebPartLog.ReportError(context, "TBYS.BagimsizBolumWP.BagimsizBolumDuzenleModalAc", error);
            }
        }

        private void KullanimAmaciDDLDoldur()
        {
            KullanimAmaciDDL.Items.Clear();
            KullanimAmaciDDL.Items.Add(ProjeConstants.KIRALAMAAMACI_MESKEN);
            KullanimAmaciDDL.Items.Add(ProjeConstants.KIRALAMAAMACI_ISYERI);
            KullanimAmaciDDL.Items.Add(ProjeConstants.KIRALAMAAMACI_ARSA);
            KullanimAmaciDDL.Items.Add(ProjeConstants.KIRALAMAAMACI_TARLA);
            KullanimAmaciDDL.Items.Add(ProjeConstants.KIRALAMAAMACI_BAZISTASYONU);
            KullanimAmaciDDL.Items.Add(ProjeConstants.KIRALAMAAMACI_TESIS);
        }

        private void BagimsizBolumSilModalAc(Tasinmaz tasinmaz, BagimsizBolum bagimsizBolum)
        {
            PortalLogContext context = SectionContext(bagimsizBolum == null ? 0 : bagimsizBolum.Id);
            try
            {
                BagimsizBolumHeaderLbl.InnerText = "Bağımsız Bölüm Silme";
                ParamBagimsizBolumIdLbl.Text = bagimsizBolum.Id.ToString();
                AdresTxt.Text = tasinmaz.Adres;
                BolumNoTxt.Text = bagimsizBolum.BolumNo;
                NitelikTxt.Text = bagimsizBolum.Nitelik;
                BBBrutAlanTxt.Text = bagimsizBolum.BBBrutAlan.ToString("N", TrCulture);
                BBNetAlanTxt.Text = bagimsizBolum.BBNetAlan.ToString("N", TrCulture);
                KullanimAmaciDDL.SelectedValue = bagimsizBolum.KullanimAmaci;
                AciklamaTxt.Text = bagimsizBolum.Aciklama;
                MuhasebeyeKayitliDegerTxt.Text = bagimsizBolum.MuhasebeyeKayitliDeger.ToString("N", TrCulture);
                TahminiRayicDegeriTxt.Text = bagimsizBolum.TahminiRayicDegeri.ToString("N", TrCulture);
                EmlakBeyanDegeriTxt.Text = bagimsizBolum.EmlakBeyanDegeri.ToString("N", TrCulture);
                YaklasikPiyasaDegeriTxt.Text = bagimsizBolum.YaklasikPiyasaDegeri.ToString("N", TrCulture);

                AciklamaTxt.Enabled = false;
                BolumNoTxt.Enabled = false;

                KaydetBtn.Visible = false;
                GuncelleBtn.Visible = false;

                MessageLbl.Text = "Bağımsız Bölüm silinecek. Onaylıyor musunuz?";
                MessageLbl.CssClass = "col-form-label text-danger fw-bold";
                MessageLbl.Visible = true;

                if (BagimsizBolumSilinebilirMi(bagimsizBolum))
                {
                    SilBtn.Visible = true;
                    SilBtn.Text = "Bağımsız Bölümü Sil";
                    SilBtn.CssClass = "btn btn-outline-danger";
                }
                else
                {
                    MessageLbl.Text = "Bu Bağımsız Bölüm ile ilişkilendirilmiş bir Sözleşme bulunmaktadır. Bağımsız Bölüm kaydı silinemez.";
                    MessageLbl.CssClass = "col-form-label text-danger fw-bold";
                    MessageLbl.Visible = true;
                    SilBtn.Visible = false;
                }
                UtilityHelper.ScriptCalistir("BagimsizBolumModal();");
            }
            catch (System.Threading.ThreadAbortException) { throw; }
            catch (Exception error)
            {
                TbysWebPartLog.ReportError(context, "TBYS.BagimsizBolumWP.BagimsizBolumSilModalAc", error);
            }
        }
        private bool BagimsizBolumSilinebilirMi(BagimsizBolum bagimsizBolum)
        {
            bool silinebilirMi = false;
            SozlesmeTasinmaz sozlesmeTasinmaz = new SozlesmeTasinmaz();
            List<SozlesmeTasinmaz> list = new SozlesmeTasinmazService(LoggingContext).GetByBolumId(bagimsizBolum.Id, LoggingContext);
            if (list.Count < 1)
            {
                silinebilirMi = true;
            }
            return silinebilirMi;
        }
        protected void KaydetBtn_Click(object sender, EventArgs e)
        {
            PortalLogContext context = LoggingContext;
            try
            {
                BagimsizBolum bagimsizBolum = new BagimsizBolum();
                bagimsizBolum.BolumNo = BolumNoTxt.Text;
                bagimsizBolum.Nitelik = NitelikTxt.Text;
                bagimsizBolum.BBBrutAlan = BBBrutAlanTxt.Text.ConvertToDecimal();
                bagimsizBolum.BBNetAlan = BBNetAlanTxt.Text.ConvertToDecimal();
                bagimsizBolum.KullanimAmaci=KullanimAmaciDDL.SelectedItem.Text ;
                bagimsizBolum.Aciklama = AciklamaTxt.Text;
                bagimsizBolum.TasinmazId = TasinmazIdQS.ConvertToInt();
                bagimsizBolum.MuhasebeyeKayitliDeger = MuhasebeyeKayitliDegerTxt.Text.ConvertToDecimal();
                bagimsizBolum.TahminiRayicDegeri = TahminiRayicDegeriTxt.Text.ConvertToDecimal();
                bagimsizBolum.EmlakBeyanDegeri = EmlakBeyanDegeriTxt.Text.ConvertToDecimal();
                bagimsizBolum.YaklasikPiyasaDegeri = YaklasikPiyasaDegeriTxt.Text.ConvertToDecimal();

                int bagimsizBolumId = new BagimsizBolumService(context).Save(bagimsizBolum);
                bagimsizBolum.Id = bagimsizBolumId;
                if (bagimsizBolumId > 0) context = context.WithEntity("BagimsizBolum", bagimsizBolumId);
                string newUrl = System.Web.HttpContext.Current.Request.Url.ToString();
                int queryIndex = newUrl.IndexOf("?");
                if (queryIndex > 0)
                    newUrl = newUrl.Substring(0, queryIndex);

                Page.Response.Redirect(TasinmazListeGezintisi.Detaya(newUrl + "?TasinmazId=" + TasinmazIdQS), true);
            }
            catch (Exception error)
            {
                if (error is System.Threading.ThreadAbortException) throw;
                ReportError("KaydetBtn_Click", error, context);
            }
        }
        protected void GuncelleBtn_Click(object sender, EventArgs e)
        {
            PortalLogContext context = SectionContext(ParamBagimsizBolumIdLbl.Text.ConvertToInt());
            try
            {
                BagimsizBolum bagimsizBolum = new BagimsizBolum();
                bagimsizBolum = new BagimsizBolumService(context).GetById(ParamBagimsizBolumIdLbl.Text.ConvertToInt());
                if (bagimsizBolum != null)
                {
                    bagimsizBolum.BolumNo = BolumNoTxt.Text;
                    bagimsizBolum.Nitelik = NitelikTxt.Text;
                    bagimsizBolum.BBBrutAlan = BBBrutAlanTxt.Text.ConvertToDecimal();
                    bagimsizBolum.BBNetAlan = BBNetAlanTxt.Text.ConvertToDecimal();
                    bagimsizBolum.KullanimAmaci = KullanimAmaciDDL.SelectedItem.Text;
                    bagimsizBolum.Aciklama = AciklamaTxt.Text;
                    bagimsizBolum.TasinmazId = TasinmazIdQS.ConvertToInt();
                    bagimsizBolum.MuhasebeyeKayitliDeger = MuhasebeyeKayitliDegerTxt.Text.ConvertToDecimal();
                    bagimsizBolum.TahminiRayicDegeri = TahminiRayicDegeriTxt.Text.ConvertToDecimal();
                    bagimsizBolum.EmlakBeyanDegeri = EmlakBeyanDegeriTxt.Text.ConvertToDecimal();
                    bagimsizBolum.YaklasikPiyasaDegeri = YaklasikPiyasaDegeriTxt.Text.ConvertToDecimal();
                    if (new BagimsizBolumService(context).Update(bagimsizBolum))
                    {
                        Tasinmaz tasinmaz = new Tasinmaz();
                        tasinmaz = new TasinmazService(context).Select(TasinmazIdQS.ConvertToInt(), context);
                        if (tasinmaz != null)
                        {
                            BagimsizBolumTablosunuDoldur(tasinmaz);
                        }
                        Messages.Success("Bağımsız Bölüm güncellendi", 2000);
                        string newUrl = System.Web.HttpContext.Current.Request.Url.ToString();
                        int queryIndex = newUrl.IndexOf("?");
                        if (queryIndex > 0)
                            newUrl = newUrl.Substring(0, queryIndex);

                        Page.Response.Redirect(TasinmazListeGezintisi.Detaya(newUrl + "?TasinmazId=" + TasinmazIdQS), true);
                    }
                    else
                    {
                        Messages.Error("Bağımsız Bölüm güncellenemedi");
                    }
                }
                else
                {
                    Messages.Error("Bağımsız Bölüm bulunamadı");
                }
            }
            catch (Exception error)
            {
                if (error is System.Threading.ThreadAbortException) throw;
                ReportError("GuncelleBtn_Click", error, context);
            }
        }
        protected void SilBtn_Click(object sender, EventArgs e)
        {
            PortalLogContext context = SectionContext(ParamBagimsizBolumIdLbl.Text.ConvertToInt());
            try
            {
                BagimsizBolum bagimsizBolum = new BagimsizBolum();
                bagimsizBolum = new BagimsizBolumService(context).GetById(ParamBagimsizBolumIdLbl.Text.ConvertToInt());
                if (bagimsizBolum != null)
                {
                    if (new BagimsizBolumService(context).Delete(bagimsizBolum))
                    {
                        Tasinmaz tasinmaz = new Tasinmaz();
                tasinmaz = new TasinmazService(context).Select(TasinmazIdQS.ConvertToInt(), context);
                        if (tasinmaz != null)
                        {
                            BagimsizBolumTablosunuDoldur(tasinmaz);
                        }
                        Messages.Success("Bağımsız Bölüm silindi", 2000);
                        string newUrl = System.Web.HttpContext.Current.Request.Url.ToString();
                        int queryIndex = newUrl.IndexOf("?");
                        if (queryIndex > 0)
                            newUrl = newUrl.Substring(0, queryIndex);

                        Page.Response.Redirect(TasinmazListeGezintisi.Detaya(newUrl + "?TasinmazId=" + TasinmazIdQS), true);
                    }
                    else
                    {
                        Messages.Error("Bağımsız bölüm silinemedi. Sözleşme bağlantılarını kontrol ediniz.");
                    }

                }
                else
                {
                    Messages.Error("Bağımsız Bölüm silinemedi");
                }
            }
            catch (Exception error)
            {
                if (error is System.Threading.ThreadAbortException) throw;
                ReportError("SilBtn_Click", error, context);
            }
        }
    }
}
