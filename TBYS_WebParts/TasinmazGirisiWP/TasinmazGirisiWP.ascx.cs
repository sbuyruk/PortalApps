using DocumentFormat.OpenXml.Drawing;
using Model.IKYS;
using Model.Ortak;
using Model.Services.Ortak;
using Model.TBYS;
using Model.Services.TBYS;
using System;
using Utility.Logging;
using TBYS_WebParts.Logging;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Utility.HelperClasses;
using Utility.ProjeGlobal;

namespace TBYS_WebParts.TasinmazGirisiWP
{
    [ToolboxItemAttribute(false)]
    public partial class TasinmazGirisiWP : WebPart
    {
        private PortalLogContext LoggingContext
        {
            get
            {
                return PortalLogContext.FromCurrentRequest("TBYS", "TasinmazGirisiWP")
                    .WithEntity("Tasinmaz", TasinmazIdQS.ConvertToInt());
            }
        }

        private PortalLogContext SbiContext(int recordId)
        {
            return recordId > 0 ? LoggingContext.WithEntity("SerhBeyanIrtifak", recordId) : LoggingContext;
        }

        // Uncomment the following SecurityPermission attribute only when doing Performance Profiling on a farm solution
        // using the Instrumentation method, and then remove the SecurityPermission attribute when the code is ready
        // for production. Because the SecurityPermission attribute bypasses the security check for callers of
        // your constructor, it's not recommended for production purposes.
        // [System.Security.Permissions.SecurityPermission(System.Security.Permissions.SecurityAction.Assert, UnmanagedCode = true)]
        public TasinmazGirisiWP()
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
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.TasinmazGirisiWP.Page_Load", error);
            }
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            InitializeControl();
            this.ChromeType = PartChromeType.None;
        }
        #region global variables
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
        private string ActiveTabQS
        {
            get
            {
                if (ViewState["ActiveTab"] == null)
                {
                    ViewState["ActiveTab"] = string.Empty;
                }
                return ViewState["ActiveTab"].ToString();
            }

            set
            {
                ViewState["ActiveTab"] = value;
            }
        }
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                DDLleriDoldur();
                if (TasinmazIdQS.ConvertToInt() < 1)
                {
                    TasinmazGirisi();
                }
                else
                {
                    TasinmazDuzenle();
                }
                GorunumAyarlariniYap();
            }

            // Postback sırasında tab'ı restore et
            if (!string.IsNullOrEmpty(ActiveTabQS))
            {
                UtilityHelper.ScriptCalistir("setActiveTab('" + ActiveTabQS + "');");
            }

        }
        #region methods
        private void TasinmazGirisi()
        {

        }
        private void TasinmazDuzenle()
        {
            bool tasinmazBulunamadi = true;
            int tasinmazId = (TasinmazIdQS.ConvertToInt());
            //TasinmazDuzenle açilacak
            Tasinmaz tasinmaz = new Tasinmaz();
            tasinmaz = new TasinmazService(LoggingContext).Select(tasinmazId);
            if (tasinmaz != null)
            {
                AdresLbl.Text = tasinmaz.Adres;
                Tasinmaz.SatisPlaniDurumu satisPlaniDurumu = (Tasinmaz.SatisPlaniDurumu)tasinmaz.SatisPlani;
                SatisPlaniLbl.Text = UtilityHelper.GetEnumDisplayName(satisPlaniDurumu); ;
                SerhBeyanIrtifakTabloOlustur(tasinmaz);
                if (tasinmaz.AltBolum)
                {
                    BagimsizBolumTabloOlustur(tasinmaz);
                }
            }

            if (EnvanterdeMiQS.Equals(ProjeConstants.TASINMAZ_ENVANTERDEN_CIKTI.ToString()))
            {
                Tasinmaz envanterdenCikanTasinmaz = new Tasinmaz();
                envanterdenCikanTasinmaz = new TasinmazService(LoggingContext).SelectEnvanterdenCikanTasinmaz(tasinmazId);
                if (envanterdenCikanTasinmaz != null)
                {
                    tasinmazBulunamadi = false;
                    IdLbl.Text = "Taşınmaz Id: " + tasinmazId.ToString();
                    TasinmazFormunuDoldur(envanterdenCikanTasinmaz);
                    DataTable links = new TasinmazService(LoggingContext).GetReplacementLinks(tasinmazId);
                    BagliHedeflerPanel.Visible = links != null;
                    BagliHedefler.Items.Clear();
                    if (links != null)
                    {
                        foreach (DataRow link in links.Rows)
                        {
                            string id = link["HedefTasinmazId"].ToString();
                            string url = "?DestinationApp=TD&TasinmazId=" + id + "&EnvanterdeMi=" + link["EnvanterdeMi"];
                            BagliHedefler.Items.Add(new ListItem("Taşınmaz #" + id, url));
                        }
                    }
                    if (envanterdenCikanTasinmaz.EnvanterdenCikmaSebebi == ProjeConstants.ENVANTERDEN_CIKARMA_TEVHIT)
                        KopyalaBtn.Text = "Tevhit Hedefini Seç";

                }
            }
            else
            {
                tasinmazBulunamadi = false;
                IdLbl.Text = "Taşınmaz Id: " + tasinmazId.ToString();
                TasinmazFormunuDoldur(tasinmaz);

            }
            if (tasinmazBulunamadi)
                Messages.Error("Taşınmaz Bulunamadı!");


        }
        private void GorunumAyarlariniYap()
        {
            if (TasinmazIdQS.ConvertToInt() > 0)
            {
                SaveBtn.Visible = false;
                UpdateBtn.Visible = true;
                PrevBtn.Visible = true;
                NextBtn.Visible = true;
                TasinmazKartiBtn.Visible = true;
                OnarimlarBtn.Visible = true;
                EnvanterdenCikarBtn.Visible = true;
                ResimlerBtn.Visible = true;
                BagisciBtn.Visible = true;
                BagimsizBolumBtn.Visible = false;
                SigortaBtn.Visible = false;
                DeleteBtn.Visible = true;
                BackBtn.Visible = true;
                //CardHeader.Attributes["Class"] = "bg-info";
                TitleLbl.CssClass = "col-form-label fw-bold mb-1 text-primary";
                TitleLbl.Text = "Taşınmaz Bilgi Güncelleme";
                IdLbl.Visible = true;
            }
            else
            {
                SaveBtn.Visible = true;
                UpdateBtn.Visible = false;
                PrevBtn.Visible = false;
                NextBtn.Visible = false;
                TasinmazKartiBtn.Visible = false;
                OnarimlarBtn.Visible = false;
                EnvanterdenCikarBtn.Visible = false;
                ResimlerBtn.Visible = false;
                BagisciBtn.Visible = false;
                DeleteBtn.Visible = false;
                BackBtn.Visible = false;
                IdLbl.Visible = false;
                //CardHeader.Attributes["Class"] = "bg-success";
                TitleLbl.CssClass = "col-form-label fw-bold mb-1 text-danger";
                TitleLbl.Text = "Taşınmaz Girişi";
            }
            if (EnvanterdeMiQS.Equals(ProjeConstants.TASINMAZ_ENVANTERDEN_CIKTI.ToString()))
            {
                SaveBtn.Visible = false;
                UpdateBtn.Visible = true;
                PrevBtn.Visible = false;
                NextBtn.Visible = false;
                TasinmazKartiBtn.Visible = false;
                OnarimlarBtn.Visible = false;
                EnvanterdenCikarBtn.Visible = false;
                ResimlerBtn.Visible = true;
                BagimsizBolumBtn.Visible = false;
                BagisciBtn.Visible = true;
                SigortaBtn.Visible = false;

                KopyalaBtn.Visible = !BagliHedeflerPanel.Visible;
                DeleteBtn.Visible = true;
                BackBtn.Visible = true;
                IdLbl.Visible = true;
                TitleLbl.CssClass = "col-form-label fw-bold mb-1 text-secondary";
                TitleLbl.Text = "Envanterden Çıkarılmış Taşınmaz";
            }
            if (AltBolumChk.Checked)
            {
                BagimsizBolumBtn.Visible = true;
                AltBolumlerdenDegerAlBtn.Visible = true;
                BagimsizBolumTabloContainer.Visible = true;
            }
            else
            {
                BagimsizBolumBtn.Visible = false;
                AltBolumlerdenDegerAlBtn.Visible = false;
                BagimsizBolumTabloContainer.Visible = false;
            }

            if (SigortaDDL.SelectedValue == ProjeConstants.SIGORTA_YOK)
            {
                SigortaBtn.Visible = false;
            }
            else
            {
                SigortaBtn.Visible = true;
            }

        }
        private void DDLleriDoldur()
        {
            IlDDLDoldur();
            IlceDDLDoldur();
            BolgeTxtDoldur();
            MulkiyetDDLDoldur();
            EdinmeSekliDDLDoldur();
            KirayaUygunlukDDLDoldur();
            KiraDurumuDDLDoldur();
            KullanimSekliDDLDoldur();
            SigortaDurumuDDLDoldur();
            SatisPlaniDDLDoldur();
        }
        private void SatisPlaniDDLDoldur()
        {
            SatisPlaniDDL.Items.Clear();
            var satisPlaniDurumlari = Enum.GetValues(typeof(Tasinmaz.SatisPlaniDurumu))
                           .Cast<Tasinmaz.SatisPlaniDurumu>()
                           .ToList();
            foreach (var item in satisPlaniDurumlari)
            {
                int tipiInt = (int)item;
                string displayName = UtilityHelper.GetEnumDisplayName(item);
                SatisPlaniDDL.Items.Add(new ListItem(displayName, tipiInt.ToString()));
            }
        }
        private void IlDDLDoldur()
        {
            if (IliDDL.SelectedItem == null)
            {
                IliDDL.Items.Clear();
                List<Il> list = new IlService().GetAll(LoggingContext);
                foreach (Il il in list)
                {
                    IliDDL.Items.Add(new ListItem(il.IlAdi, il.Id.ToString()));
                }
                IlceDDLDoldur();
                BolgeTxtDoldur();
            }

        }
        private void IlceDDLDoldur()
        {
            IlcesiDDL.Items.Clear();
                List<Ilce> list = new IlceService().GetByProvinceId(IliDDL.SelectedValue.ConvertToInt(), LoggingContext);
            foreach (Ilce ilce in list)
            {
                IlcesiDDL.Items.Add(new ListItem(ilce.IlceAdi, ilce.Id.ToString()));
            }
        }
        private void BolgeTxtDoldur()
        {
            int ilId = IliDDL.SelectedItem != null ? IliDDL.SelectedItem.Value.ConvertToInt() : 0;
            string bolge = UtilityHelper.BolgeGetir(ilId, LoggingContext);
            SorumluBolgeTxt.Text = !string.IsNullOrEmpty(bolge) ? bolge : "";
        }
        private void EdinmeSekliDDLDoldur()
        {
            EdinmeSekliDDL.Items.Clear();
            EdinmeSekliDDL.Items.Add(ProjeConstants.EDINMESEKLI_BAGIS);
            EdinmeSekliDDL.Items.Add(ProjeConstants.EDINMESEKLI_VASIYETIN_TENFIZI);
            EdinmeSekliDDL.Items.Add(ProjeConstants.EDINMESEKLI_MAHKEME_KARARI);
            EdinmeSekliDDL.Items.Add(ProjeConstants.EDINMESEKLI_SATIN_ALMA);
            EdinmeSekliDDL.Items.Add(ProjeConstants.EDINMESEKLI_TASHIH_CINS_TASHIHI);
            EdinmeSekliDDL.Items.Add(ProjeConstants.EDINMESEKLI_IMAR_UYGULAMASI);
            EdinmeSekliDDL.Items.Add(ProjeConstants.EDINMESEKLI_KADASTRO_YENILEME);
            EdinmeSekliDDL.Items.Add(ProjeConstants.EDINMESEKLI_TRAMPA_TAKAS);
            EdinmeSekliDDL.Items.Add(ProjeConstants.EDINMESEKLI_IFRAZ);
            EdinmeSekliDDL.Items.Add(ProjeConstants.EDINMESEKLI_TOPLULASTIRMA);
            EdinmeSekliDDL.Items.Add(ProjeConstants.EDINMESEKLI_TEVHIT);
            EdinmeSekliDDL.Items.Add(ProjeConstants.EDINMESEKLI_KATMULKIYETI);
            EdinmeSekliDDL.Items.Add(ProjeConstants.EDINMESEKLI_KAMULASTIRMA_TUMU);
            EdinmeSekliDDL.Items.Add(ProjeConstants.EDINMESEKLI_KAMULASTIRMA_KISMI);
            EdinmeSekliDDL.Items.Add(ProjeConstants.EDINMESEKLI_TURK_KARA_KUVVETI_VAKFI);
            EdinmeSekliDDL.Items.Add(ProjeConstants.EDINMESEKLI_TURK_DENIZ_KUVVETI_VAKFI);
            EdinmeSekliDDL.Items.Add(ProjeConstants.EDINMESEKLI_TURK_HAVA_KUVVETI_VAKFI);
            EdinmeSekliDDL.Items.Add(ProjeConstants.EDINMESEKLI_YENIDEN_INSA);
            EdinmeSekliDDL.Items.Add(ProjeConstants.EDINMESEKLI_KAT_IRTIFAKI_TESISI);
            EdinmeSekliDDL.Items.Add(ProjeConstants.EDINMESEKLI_MULKIYET_HISSE_ORANI_DUZELTMESI);
            EdinmeSekliDDL.Items.Add(ProjeConstants.EDINMESEKLI_6306_SAYILI_KANUN_GEREGI_TEVHIT);
            EdinmeSekliDDL.Items.Add(ProjeConstants.EDINMESEKLI_3082_SY_GORE_TOPLULASTIRMA);
            EdinmeSekliDDL.Items.Add(ProjeConstants.EDINMESEKLI_KENTSEL_DONUSUM);
        }
        private void KiraDurumuDDLDoldur()
        {
            KiraDurumuDDL.Items.Clear();
            KiraDurumuDDL.Items.Add(ProjeConstants.KULLANIMDURUMU_KIRADA);
            KiraDurumuDDL.Items.Add(ProjeConstants.KULLANIMDURUMU_KDBOS);
            //KiraDurumuDDL.Items.Add(ProjeConstants.KULLANIMDURUMU_KDBAGKUL);
            KiraDurumuDDL.Items.Add(ProjeConstants.KULLANIMDURUMU_KDCM);
            KiraDurumuDDL.Items.Add(ProjeConstants.KULLANIMDURUMU_KDTAAH);
            KiraDurumuDDL.Items.Add(ProjeConstants.KULLANIMDURUMU_KDCOKHIS);
            KiraDurumuDDL.Items.Add(ProjeConstants.KULLANIMDURUMU_KDHUKSOR);
            //KiraDurumuDDL.Items.Add(ProjeConstants.KULLANIMDURUMU_KDKIRAC);
            KiraDurumuDDL.Items.Add(ProjeConstants.KULLANIMDURUMU_KDVAKKUL);
            KiraDurumuDDL.Items.Add(ProjeConstants.KULLANIMDURUMU_KDKIRAKABYOK);
            KiraDurumuDDL.Items.Add(ProjeConstants.KULLANIMDURUMU_YENIDENINSA);
            //KiraDurumuDDL.Items.Add(ProjeConstants.KULLANIMDURUMU_RISKLIYAPI_KENTSELDONUSUM);
            //KiraDurumuDDL.Items.Add(ProjeConstants.KULLANIMDURUMU_KATKARSILIGI_YENIYAPI);
            //KiraDurumuDDL.Items.Add(ProjeConstants.KULLANIMDURUMU_DIGER);

        }
        private void KirayaUygunlukDDLDoldur()
        {
            KirayaUygunlukDDL.Items.Clear();
            KirayaUygunlukDDL.Items.Add(ProjeConstants.KIRADURUMU_KIRAYAUYGUN);
            KirayaUygunlukDDL.Items.Add(ProjeConstants.KIRADURUMU_KIRAYAUYGUNDEGIL);
        }
        private void MulkiyetDDLDoldur()
        {
            MulkiyetSekliDDL.Items.Clear();
            MulkiyetSekliDDL.Items.Add(ProjeConstants.MULKIYETSEKLI_TM);
            MulkiyetSekliDDL.Items.Add(ProjeConstants.MULKIYETSEKLI_CM);

        }
        private void KullanimSekliDDLDoldur()
        {
            KullanimSekliDDL.Items.Clear();
            KullanimSekliDDL.Items.Add(ProjeConstants.KULLANIMSEKLI_ISHANI);
            KullanimSekliDDL.Items.Add(ProjeConstants.KULLANIMSEKLI_APT);
            KullanimSekliDDL.Items.Add(ProjeConstants.KULLANIMSEKLI_ARSA);
            KullanimSekliDDL.Items.Add(ProjeConstants.KULLANIMSEKLI_ISYERI);
            KullanimSekliDDL.Items.Add(ProjeConstants.KULLANIMSEKLI_MEV);
            KullanimSekliDDL.Items.Add(ProjeConstants.KULLANIMSEKLI_MESKEN);
            KullanimSekliDDL.Items.Add(ProjeConstants.KULLANIMSEKLI_TARLA);
            KullanimSekliDDL.Items.Add(ProjeConstants.KULLANIMSEKLI_TESIS);
        }
        private void SigortaDurumuDDLDoldur()
        {
            SigortaDDL.Items.Clear();
            SigortaDDL.Items.Add(ProjeConstants.SIGORTA_YOK);
            SigortaDDL.Items.Add(ProjeConstants.SIGORTA_DASK);
            //SigortaDDL.Items.Add(ProjeConstants.SIGORTA_DEPREM_IHTIYARI);

        }
        private bool TasinmazFormunuDoldur(Tasinmaz tasinmaz)
        {
            bool formDolduMu = false;
            try
            {
                AdaNoTxt.Text = tasinmaz.AdaNo;
                ArsaPayiTxt.Text = tasinmaz.ArsaPayi;
                EdinmeSekliDDL.SelectedValue = tasinmaz.EdinmeSekli;
                Bagis bagis = new BagisService(LoggingContext).GetByTasinmazId(tasinmaz.Id);
                DateTime? bagisTarihi = bagis == null || bagis.BagisTarihi == DateTime.MinValue
                    ? (DateTime?)null : bagis.BagisTarihi;
                ViewState["BagisId"] = bagis == null ? (int?)null : bagis.Id;
                ViewState["BagisTarihi"] = bagisTarihi;
                BagisYiliTxt.Text = bagisTarihi.HasValue
                    ? bagisTarihi.Value.Year.ToString(CultureInfo.InvariantCulture) : tasinmaz.BagisYili;
                BagisYiliTxt.Attributes["data-kayitli-yil"] = tasinmaz.BagisYili ?? string.Empty;
                if (bagisTarihi.HasValue)
                {
                    BagisYiliTxt.Attributes["data-onceki-yil"] = tasinmaz.BagisYili ?? string.Empty;
                    BagisYiliTxt.Attributes["readonly"] = "readonly";
                }
                else
                {
                    BagisYiliTxt.Attributes.Remove("data-onceki-yil");
                    BagisYiliTxt.Attributes.Remove("readonly");
                }
                BagisTarihiTxt.Text = bagisTarihi.HasValue
                    ? bagisTarihi.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) : string.Empty;
                CiltNoTxt.Text = tasinmaz.CiltNo;
                CinsiTxt.Text = tasinmaz.Cinsi;
                MuhasebeyeKayitliDegerTxt.Value = tasinmaz.MuhasebeyeKayitliDeger.ToString();
                EmlakBeyanDegeriTxt.Value = tasinmaz.EmlakBeyanDegeri.ToString();
                YaklasikPiyasaDegeriTxt.Value = tasinmaz.YaklasikPiyasaDegeri.ToString();
                TahminiRayicDegeriTxt.Value = tasinmaz.TahminiRayicDegeri.ToString();
                TapuTasinmazNoTxt.Value = tasinmaz.TapuTasinmazNo;
                InsaYiliTxt.Value = tasinmaz.InsaYili;
                EmlakSicilNoTxt.Text = tasinmaz.EmlakSicilNo;
                TapuTarihiTxt.Value = tasinmaz.TapuTarihi.ConvertToDatetimeEmptyIfNull();
                ListItem ilItem = IliDDL.Items.FindByText(tasinmaz.Ili);
                if (ilItem != null)
                    IliDDL.SelectedValue = ilItem.Value;
                IlceDDLDoldur();
                BolgeTxtDoldur();
                SigortaDurumuDDLDoldur();
                UtilityHelper.SetDDLValue(IlcesiDDL, tasinmaz.IlceId.ToString());
                UtilityHelper.SetDDLValue(KiraDurumuDDL, tasinmaz.KiraDurumu);
                UtilityHelper.SetDDLValue(KullanimSekliDDL, tasinmaz.KullanimSekli);
                UtilityHelper.SetDDLValue(SigortaDDL, tasinmaz.SigortaDurumu);

                UtilityHelper.SetDDLValue(KirayaUygunlukDDL, tasinmaz.KirayaUygunluk);
                AdresTxt.Text = tasinmaz.Adres;
                UtilityHelper.SetDDLValue(MulkiyetSekliDDL, tasinmaz.MulkiyetSekli);
                NitelikTxt.Text = tasinmaz.Nitelik;
                BulunduguKatTxt.Text = tasinmaz.BulunduguKat;
                ToplamKatSayisiTxt.Text = tasinmaz.ToplamKatSayisi;
                MetrekareTxt.Text = tasinmaz.Metrekare.ToString();
                PaftaNoTxt.Text = tasinmaz.PaftaNo;
                ParselNoTxt.Text = tasinmaz.ParselNo;
                SahifeNoTxt.Text = tasinmaz.SahifeNo;
                TahminiRayicDegeriTxt.Value = tasinmaz.TahminiRayicDegeri.ToString();
                TapuTarihiTxt.Value = tasinmaz.TapuTarihi.ConvertToDatetimeEmptyIfNull();
                VakifHissesiTxt.Text = tasinmaz.VakifHissesi;
                YevmiyeNoTxt.Text = tasinmaz.YevmiyeNo;
                YuzolcumuTxt.Text = tasinmaz.Yuzolcumu;
                AciklamaTxt.Text = tasinmaz.Aciklama;
                EnvantereGirisTarihiTxt.Value = tasinmaz.EnvantereGirisTarihi.ConvertToDatetimeEmptyIfNull();
                MahalleTxt.Text = tasinmaz.Mahalle;
                KoyTxt.Text = tasinmaz.Koy;
                CaddeTxt.Text = tasinmaz.Cadde;
                SokakTxt.Text = tasinmaz.Sokak;
                BagimsizBolumNoTxt.Text = tasinmaz.BagimsizBolumNo;
                MevkiTxt.Text = tasinmaz.Mevki;
                TamHisseTxt.Text = tasinmaz.TamHisse;
                HisseMiktariPayTxt.Text = tasinmaz.HisseMiktariPay;
                HisseMiktariPaydaTxt.Text = tasinmaz.HisseMiktariPayda;

                MahalleTxt.Text = tasinmaz.Mahalle;


                ProjeM2Txt.Text = tasinmaz.ProjeM2.ToString();
                BlokTxt.Text = tasinmaz.Blok.ToString();
                GirisTxt.Text = tasinmaz.Giris.ToString();
                KatMulkiyetiChk.Checked= tasinmaz.KatMulkiyeti;
                KatIrtifakiChk.Checked= tasinmaz.KatIrtifaki;
                AltBolumChk.Checked= tasinmaz.AltBolum;
                ToplamMetrekareTxt.Text = tasinmaz.ToplamMetrekare.ToString();
                ZeminTipiTxt.Value = tasinmaz.ZeminTipi;
                ZeminHisseTxt.Value = tasinmaz.ZeminHisse.ToString();
                BBBrutAlanTxt.Text = tasinmaz.BBBrutAlan.ToString();
                BBNetAlanTxt.Text = tasinmaz.BBNetAlan.ToString();
                TapuIslemTarihiTxt.Value = tasinmaz.TapuIslemTarihi.ConvertToDatetimeEmptyIfNull();
                TapuKayitTarihiTxt.Text = tasinmaz.TapuKayitTarihi.HasValue
                    ? tasinmaz.TapuKayitTarihi.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) : string.Empty;
                BBNitelikTxt.Text = tasinmaz.BBNitelik;
                AnaTasinmazNitelikTxt.Text = tasinmaz.AnaTasinmazNitelik;
                BagimsizBolumSayisiTxt.Text = tasinmaz.BagimsizBolumSayisi.ToString();
                MalikSayisiTxt.Text = tasinmaz.MalikSayisi.ToString();
                YapiTarziTxt.Text = tasinmaz.YapiTarzi;
                InsaatinSinifiTxt.Text = tasinmaz.InsaatinSinifi;
                ArazininCinsiTxt.Text = tasinmaz.ArazininCinsi;
                SatisPlaniDDL.SelectedValue = tasinmaz.SatisPlani.ToString();
                SatisPlaniAciklamaTxt.Text = tasinmaz.SatisPlaniAciklama;

                formDolduMu = true;
            }
            catch (Exception ex)
            {
                if (ex is System.Threading.ThreadAbortException) throw;
                TbysWebPartLog.WriteError(LoggingContext, "TBYS.TasinmazGirisiWP.TasinmazFormunuDoldur", ex);
                ExceptionHelper exhelper = new ExceptionHelper();
                Exception message = new Exception("Taşınmaz ekrana getirilemedi");
                exhelper.Exceptions.Add(message);
                exhelper.Exceptions.Add(ex);
                TbysWebPartLog.ReportErrors(LoggingContext, "TBYS.TasinmazGirisiWP.TasinmazFormunuDoldur", exhelper.Exceptions);
                formDolduMu = false;
            }
            return formDolduMu;
        }
        private bool TryReadTapuKayitTarihi(out DateTime? tapuKayitTarihi)
        {
            tapuKayitTarihi = null;
            string text = TapuKayitTarihiTxt.Text.Trim();
            if (text.Length == 0) return true;

            DateTime tarih;
            if (!DateTime.TryParseExact(text, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out tarih))
            {
                Messages.Error("Tapu kayıt tarihini gg.aa.yyyy biçiminde geçerli bir tarih olarak giriniz.");
                return false;
            }
            tapuKayitTarihi = tarih;
            return true;
        }

        private Tasinmaz SaveTasinmazData2Db(DateTime? tapuKayitTarihi)
        {
            Tasinmaz tasinmaz = new Tasinmaz();
            tasinmaz.AdaNo = AdaNoTxt.Text;
            tasinmaz.Adres = AdresTxt.Text;
            tasinmaz.ArsaPayi = ArsaPayiTxt.Text;
            tasinmaz.EdinmeSekli = EdinmeSekliDDL.SelectedValue;
            tasinmaz.BagisYili = BagisYiliTxt.Text;
            tasinmaz.CiltNo = CiltNoTxt.Text;
            tasinmaz.Cinsi = CinsiTxt.Text;
            tasinmaz.MuhasebeyeKayitliDeger = MuhasebeyeKayitliDegerTxt.Value.ConvertToDecimal();
            tasinmaz.EmlakBeyanDegeri = EmlakBeyanDegeriTxt.Value.ConvertToDecimal();
            tasinmaz.TahminiRayicDegeri = TahminiRayicDegeriTxt.Value.ConvertToDecimal();
            tasinmaz.YaklasikPiyasaDegeri = YaklasikPiyasaDegeriTxt.Value.ConvertToDecimal();
            tasinmaz.TapuTasinmazNo = TapuTasinmazNoTxt.Value;
            tasinmaz.InsaYili = InsaYiliTxt.Value;
            tasinmaz.EmlakSicilNo = EmlakSicilNoTxt.Text;
            tasinmaz.Ilcesi = IlcesiDDL.SelectedItem.Text.ToString();
            tasinmaz.IlceId = IlcesiDDL.SelectedItem.Value.ConvertToInt();

            tasinmaz.Ili = IliDDL.SelectedItem.Text.ToString();
            tasinmaz.IlId = IliDDL.SelectedItem.Value.ConvertToInt();
            tasinmaz.SorumluBolge = SorumluBolgeTxt.Text;
            tasinmaz.KiraDurumu = KiraDurumuDDL.SelectedValue;
            tasinmaz.KirayaUygunluk = KirayaUygunlukDDL.SelectedValue;
            tasinmaz.KatMulkiyeti = KatMulkiyetiChk.Checked;
            tasinmaz.KatIrtifaki = KatIrtifakiChk.Checked;
            tasinmaz.AltBolum = AltBolumChk.Checked;
            tasinmaz.Nitelik = NitelikTxt.Text;
            tasinmaz.BulunduguKat = BulunduguKatTxt.Text;
            tasinmaz.ToplamKatSayisi = ToplamKatSayisiTxt.Text;
            tasinmaz.Metrekare = MetrekareTxt.Text.ConvertToDecimal();
            tasinmaz.KullanimSekli = KullanimSekliDDL.SelectedValue;
            tasinmaz.SigortaDurumu = SigortaDDL.SelectedValue;
            tasinmaz.MulkiyetSekli = MulkiyetSekliDDL.SelectedValue;
            tasinmaz.PaftaNo = PaftaNoTxt.Text;
            tasinmaz.ParselNo = ParselNoTxt.Text;
            tasinmaz.SahifeNo = SahifeNoTxt.Text;
            tasinmaz.TapuTarihi = TapuTarihiTxt.Value.ConvertToDatetime();
            tasinmaz.EnvantereGirisTarihi = EnvantereGirisTarihiTxt.Value.ConvertToDatetime();
            tasinmaz.VakifHissesi = VakifHissesiTxt.Text;
            tasinmaz.YevmiyeNo = YevmiyeNoTxt.Text;
            tasinmaz.Yuzolcumu = YuzolcumuTxt.Text;
            tasinmaz.Aciklama = AciklamaTxt.Text;
            tasinmaz.EnvanterdeMi = string.IsNullOrEmpty(EnvanterdeMiQS) ? ProjeConstants.TASINMAZ_ENVANTERDE.ConvertToInt() : EnvanterdeMiQS.ConvertToInt();
            tasinmaz.Mahalle = MahalleTxt.Text;
            tasinmaz.Koy = KoyTxt.Text;
            tasinmaz.Cadde = CaddeTxt.Text;
            tasinmaz.Sokak = SokakTxt.Text;
            tasinmaz.BagimsizBolumNo = BagimsizBolumNoTxt.Text;
            tasinmaz.Mevki = MevkiTxt.Text;
            tasinmaz.TamHisse = TamHisseTxt.Text;
            tasinmaz.HisseMiktariPay = HisseMiktariPayTxt.Text;
            tasinmaz.HisseMiktariPayda = HisseMiktariPaydaTxt.Text;

            tasinmaz.ProjeM2 = ProjeM2Txt.Text;
            tasinmaz.Blok = BlokTxt.Text;
            tasinmaz.Giris = GirisTxt.Text;
            tasinmaz.ZeminTipi = ZeminTipiTxt.Value;
            tasinmaz.ToplamMetrekare = ToplamMetrekareTxt.Text.ConvertToDecimal();
            tasinmaz.ZeminHisse = ZeminHisseTxt.Value.ConvertToDecimal();
            tasinmaz.BBBrutAlan = BBBrutAlanTxt.Text.ConvertToDecimal();
            tasinmaz.BBNetAlan = BBNetAlanTxt.Text.ConvertToDecimal();
            tasinmaz.TapuIslemTarihi = TapuIslemTarihiTxt.Value.ConvertToDatetime();
            tasinmaz.TapuKayitTarihi = tapuKayitTarihi;
            tasinmaz.BBNitelik = BBNitelikTxt.Text;
            tasinmaz.AnaTasinmazNitelik = AnaTasinmazNitelikTxt.Text;
            tasinmaz.BagimsizBolumSayisi = BagimsizBolumSayisiTxt.Text.ConvertToInt();
            tasinmaz.MalikSayisi = MalikSayisiTxt.Text.ConvertToInt();
            tasinmaz.YapiTarzi = YapiTarziTxt.Text;
            tasinmaz.InsaatinSinifi = InsaatinSinifiTxt.Text;
            tasinmaz.ArazininCinsi = ArazininCinsiTxt.Text;
            tasinmaz.SatisPlani = SatisPlaniDDL.SelectedValue.ConvertToInt();
            tasinmaz.SatisPlaniAciklama = SatisPlaniAciklamaTxt.Text;

            new TasinmazService(LoggingContext).SaveWithRelations(tasinmaz, synchronizeDonor: true);
            TasinmazIdQS = tasinmaz.Id.ToString();
            return tasinmaz;
        }
        private bool UpdateTasinmazData2Db(int tId, DateTime? bagisTarihi, DateTime? tapuKayitTarihi)
        {
            bool isSaved = false;
            Tasinmaz tasinmaz = new Tasinmaz();
            tasinmaz = new TasinmazService(LoggingContext).Select(tId);
            //tasinmaz.Id = tId;
            if (tasinmaz != null)
            {
                tasinmaz.Adres = AdresTxt.Text;
                tasinmaz.AdaNo = AdaNoTxt.Text;
                tasinmaz.ArsaPayi = ArsaPayiTxt.Text;
                tasinmaz.EdinmeSekli = EdinmeSekliDDL.SelectedValue;
                tasinmaz.BagisYili = BagisYiliTxt.Text;
                tasinmaz.CiltNo = CiltNoTxt.Text;
                tasinmaz.Cinsi = CinsiTxt.Text;
                tasinmaz.MuhasebeyeKayitliDeger = MuhasebeyeKayitliDegerTxt.Value.ConvertToDecimal();
                tasinmaz.EmlakBeyanDegeri = EmlakBeyanDegeriTxt.Value.ConvertToDecimal();
                tasinmaz.TahminiRayicDegeri = TahminiRayicDegeriTxt.Value.ConvertToDecimal();
                tasinmaz.YaklasikPiyasaDegeri = YaklasikPiyasaDegeriTxt.Value.ConvertToDecimal();
                tasinmaz.TapuTasinmazNo = TapuTasinmazNoTxt.Value;
                tasinmaz.InsaYili = InsaYiliTxt.Value;
                tasinmaz.EmlakSicilNo = EmlakSicilNoTxt.Text;
                tasinmaz.Ilcesi = IlcesiDDL.SelectedItem.Text.ToString();
                tasinmaz.IlceId = IlcesiDDL.SelectedItem.Value.ConvertToInt();

                tasinmaz.Ili = IliDDL.SelectedItem.Text.ToString();
                tasinmaz.IlId = IliDDL.SelectedItem.Value.ConvertToInt();
                tasinmaz.SorumluBolge = SorumluBolgeTxt.Text;
                tasinmaz.KiraDurumu = KiraDurumuDDL.SelectedValue;
                tasinmaz.KirayaUygunluk = KirayaUygunlukDDL.SelectedValue;
                tasinmaz.KatMulkiyeti = KatMulkiyetiChk.Checked;
                tasinmaz.KatIrtifaki = KatIrtifakiChk.Checked;
                tasinmaz.AltBolum = AltBolumChk.Checked;
                tasinmaz.Nitelik = NitelikTxt.Text;
                tasinmaz.BulunduguKat = BulunduguKatTxt.Text;
                tasinmaz.ToplamKatSayisi = ToplamKatSayisiTxt.Text;
                tasinmaz.Metrekare = MetrekareTxt.Text.ConvertToDecimal();
                tasinmaz.KullanimSekli = KullanimSekliDDL.SelectedValue;
                tasinmaz.SigortaDurumu = SigortaDDL.SelectedValue;
                tasinmaz.MulkiyetSekli = MulkiyetSekliDDL.SelectedValue;
                tasinmaz.PaftaNo = PaftaNoTxt.Text;
                tasinmaz.ParselNo = ParselNoTxt.Text;
                tasinmaz.SahifeNo = SahifeNoTxt.Text;

                tasinmaz.TapuTarihi = TapuTarihiTxt.Value.ConvertToDatetime();
                tasinmaz.EnvantereGirisTarihi = EnvantereGirisTarihiTxt.Value.ConvertToDatetime();
                tasinmaz.VakifHissesi = VakifHissesiTxt.Text;
                tasinmaz.YevmiyeNo = YevmiyeNoTxt.Text;
                tasinmaz.Yuzolcumu = YuzolcumuTxt.Text;
                tasinmaz.Aciklama = AciklamaTxt.Text;
                tasinmaz.EnvanterdeMi = string.IsNullOrEmpty(EnvanterdeMiQS) ? ProjeConstants.TASINMAZ_ENVANTERDE.ConvertToInt() : EnvanterdeMiQS.ConvertToInt();
                tasinmaz.Mahalle = MahalleTxt.Text;
                tasinmaz.Koy = KoyTxt.Text;
                tasinmaz.Cadde = CaddeTxt.Text;
                tasinmaz.Sokak = SokakTxt.Text;
                tasinmaz.BagimsizBolumNo = BagimsizBolumNoTxt.Text;
                tasinmaz.Mevki = MevkiTxt.Text;
                tasinmaz.TamHisse = TamHisseTxt.Text;
                tasinmaz.HisseMiktariPay = HisseMiktariPayTxt.Text;
                tasinmaz.HisseMiktariPayda = HisseMiktariPaydaTxt.Text;

                tasinmaz.ProjeM2 = ProjeM2Txt.Text;
                tasinmaz.Blok = BlokTxt.Text;
                tasinmaz.Giris = GirisTxt.Text;
                tasinmaz.ZeminTipi = ZeminTipiTxt.Value;
                tasinmaz.ZeminHisse = ZeminHisseTxt.Value.ConvertToDecimal();
                tasinmaz.BBBrutAlan = BBBrutAlanTxt.Text.ConvertToDecimal();
                tasinmaz.BBNetAlan = BBNetAlanTxt.Text.ConvertToDecimal();
                tasinmaz.TapuIslemTarihi = TapuIslemTarihiTxt.Value.ConvertToDatetime();
                tasinmaz.TapuKayitTarihi = tapuKayitTarihi;
                tasinmaz.ToplamMetrekare = ToplamMetrekareTxt.Text.ConvertToDecimal();
                tasinmaz.BBNitelik = BBNitelikTxt.Text;
                tasinmaz.AnaTasinmazNitelik = AnaTasinmazNitelikTxt.Text;
                tasinmaz.YapiTarzi = YapiTarziTxt.Text;
                tasinmaz.InsaatinSinifi = InsaatinSinifiTxt.Text;
                tasinmaz.ArazininCinsi = ArazininCinsiTxt.Text;
                tasinmaz.BagimsizBolumSayisi = BagimsizBolumSayisiTxt.Text.ConvertToInt();
                tasinmaz.MalikSayisi = MalikSayisiTxt.Text.ConvertToInt();
                tasinmaz.SatisPlani = SatisPlaniDDL.SelectedValue.ConvertToInt();
                tasinmaz.SatisPlaniAciklama = SatisPlaniAciklamaTxt.Text;

                DateTime? originalDate = (DateTime?)ViewState["BagisTarihi"];
                int donationId = (int?)ViewState["BagisId"] ?? 0;
                isSaved = new TasinmazService(LoggingContext).UpdateWithRelations(tasinmaz,
                    synchronizeDonor: true, synchronizeInsurance: tasinmaz.EnvanterdeMi != ProjeConstants.TASINMAZ_ENVANTERDEN_CIKTI,
                    expectedDonationId: donationId, originalDonationDate: originalDate, donationDate: bagisTarihi);
            }

            return isSaved;
        }
        private bool SozlesmesiVarMi(Tasinmaz tasinmaz)
        {
            SozlesmeTasinmaz sozlesmeTasinmaz = new SozlesmeTasinmaz();
                            List<SozlesmeTasinmaz> liste = new Model.Services.TBYS.SozlesmeTasinmazService(LoggingContext).GetByTasinmazId(tasinmaz.Id);
            return (liste.Count > 0);
        }

        #endregion
        #region events
        protected void SaveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(BagisTarihiTxt.Text))
                {
                    Messages.Error("Bağış tarihi girmek için önce taşınmazı kaydedip bir bağışçıyla ilişkilendiriniz.");
                    return;
                }
                DateTime? tapuKayitTarihi;
                if (!TryReadTapuKayitTarihi(out tapuKayitTarihi)) return;
                Tasinmaz tasinmaz = SaveTasinmazData2Db(tapuKayitTarihi);
                if (tasinmaz != null)
                {
                    string newUrl = System.Web.HttpContext.Current.Request.Url.ToString();
                    int queryIndex = newUrl.IndexOf("?");
                    if (queryIndex > 0)
                        newUrl = newUrl.Substring(0, queryIndex);
                    newUrl = newUrl + "?DestinationApp=TD&TasinmazId=" + tasinmaz.Id;
                    Page.Response.Redirect(newUrl, true);
                }
                else
                    Messages.Error("Taşınmaz Kaydı başarısız oldu.-TS001");
            }
            catch (System.Threading.ThreadAbortException) { throw; }
            catch (Exception error)
            {
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.TasinmazGirisiWP.SaveBtn_Click", error);
            }
        }
        protected void UpdateBtn_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime? bagisTarihi = null;
                string tarihMetni = BagisTarihiTxt.Text.Trim();
                if (tarihMetni.Length > 0)
                {
                    if (ViewState["BagisId"] == null)
                    {
                        Messages.Error("Bağış tarihi girmek için önce taşınmazı bir bağışçıyla ilişkilendiriniz.");
                        return;
                    }
                    DateTime tarih;
                    if (!DateTime.TryParseExact(tarihMetni, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out tarih) || tarih < System.Data.SqlTypes.SqlDateTime.MinValue.Value)
                    {
                        Messages.Error("Bağış tarihini gg.aa.yyyy biçiminde geçerli bir tarih olarak giriniz.");
                        return;
                    }
                    bagisTarihi = tarih;
                }

                DateTime? tapuKayitTarihi;
                if (!TryReadTapuKayitTarihi(out tapuKayitTarihi)) return;
                if (UpdateTasinmazData2Db(TasinmazIdQS.ConvertToInt(), bagisTarihi, tapuKayitTarihi))
                {
                    TasinmazDuzenle();
                    Messages.Success("Taşınmaz kaydı güncellendi.", 2000);
                }
                else
                {
                    Messages.Error("Taşınmaz Güncellenemedi.-TS001");
                }
            }
            catch (System.Threading.ThreadAbortException) { throw; }
            catch (DBConcurrencyException)
            {
                Messages.Error("Bağış kaydı değişti. Sayfayı yenileyip tekrar deneyiniz.");
            }
            catch (Exception error)
            {
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.TasinmazGirisiWP.UpdateBtn_Click", error);
            }
        }
        protected void TasinmazKartiBtn_Click(object sender, EventArgs e)
        {
            string currentUrl = System.Web.HttpContext.Current.Request.Url.ToString();
            string newUrl = currentUrl.Substring(0, currentUrl.LastIndexOf("/"));
            newUrl += "/" + ProjeConstants.PAGE_TASINMAZ_KARTI + "?SenderApp=TD&TasinmazId=" + TasinmazIdQS + "&EnvanterdeMi=" + EnvanterdeMiQS;
            Page.Response.Redirect(newUrl, true);
        }
        protected void BagimsizBolumBtn_Click(object sender, EventArgs e)
        {
            string currentUrl = System.Web.HttpContext.Current.Request.Url.ToString();
            string newUrl = currentUrl.Substring(0, currentUrl.LastIndexOf("/"));
            newUrl += "/" + ProjeConstants.PAGE_TASINMAZ_BAGIMSIZBOLUM + "?SenderApp=TD&TasinmazId=" + TasinmazIdQS + "&EnvanterdeMi=" + EnvanterdeMiQS;
            Page.Response.Redirect(newUrl, true);
        }
        protected void AltBolumlerdenDegerAlBtn_Click(object sender, EventArgs e)
        {
            Tasinmaz tasinmaz = new Tasinmaz();
            tasinmaz = new TasinmazService(LoggingContext).Select(TasinmazIdQS.ConvertToInt());
            if (tasinmaz == null)
            {
                Messages.Error("Taşınmaz bilgileri alınamadı.");
                return;
            }
            SerhBeyanIrtifakTabloOlustur(tasinmaz);
            if (tasinmaz.AltBolum)
            {
                BagimsizBolumTabloOlustur(tasinmaz);
            }
            //BagimsizBolum_Table'dan bu TasinmazId'ye ait bolumleri liste olarak al.
            BagimsizBolum bagimsizBolum = new BagimsizBolum();
            List<BagimsizBolum> bolumListesi = new BagimsizBolumService(LoggingContext).GetByTasinmazId(TasinmazIdQS.ConvertToInt());
            if (bolumListesi.Count == 0)
            {
                Messages.Info("Bu taşınmaza ait bağımsız bölüm bulunamadı.", 2000);
                return;
            }
            //alınan listedeki her bir bolum için
            //MuhasebeyeKayitliDeger, EmlakBeyanDegeri, YaklasikPiyasaDegeri, TahminiRayicDegeri alanlarının toplamlarını bul,
            decimal toplamMuhasebeyeKayitliDeger = 0;
            decimal toplamEmlakBeyanDegeri = 0;
            decimal toplamYaklasikPiyasaDegeri = 0;
            decimal toplamTahminiRayicDegeri = 0;
            foreach (BagimsizBolum bolum in bolumListesi)
            {
                toplamMuhasebeyeKayitliDeger += bolum.MuhasebeyeKayitliDeger;
                toplamEmlakBeyanDegeri += bolum.EmlakBeyanDegeri;
                toplamYaklasikPiyasaDegeri += bolum.YaklasikPiyasaDegeri;
                toplamTahminiRayicDegeri += bolum.TahminiRayicDegeri;
            }
            //bulduğun toplamları MuhasebeyeKayitliDegerTxt.Text, EmlakBeyanDegeriTxt.Text, YaklasikPiyasaDegeriTxt.Text, TahminiRayicDegeriTxt.Text alanlarına sırayla yaz.
            //türkçe para yazımı formatında yaz

            MuhasebeyeKayitliDegerTxt.Value = toplamMuhasebeyeKayitliDeger.ToString("N", new System.Globalization.CultureInfo("tr-TR"));
            EmlakBeyanDegeriTxt.Value = toplamEmlakBeyanDegeri.ToString("N", new System.Globalization.CultureInfo("tr-TR"));
            YaklasikPiyasaDegeriTxt.Value = toplamYaklasikPiyasaDegeri.ToString("N", new System.Globalization.CultureInfo("tr-TR"));
            TahminiRayicDegeriTxt.Value = toplamTahminiRayicDegeri.ToString("N", new System.Globalization.CultureInfo("tr-TR"));

            //MuhasebeyeKayitliDegerTxt.Text, EmlakBeyanDegeriTxt.Text, YaklasikPiyasaDegeriTxt.Text, TahminiRayicDegeriTxt.Text alanlarının rengini değiştir.
            MuhasebeyeKayitliDegerTxt.Style["color"] = "red";
            EmlakBeyanDegeriTxt.Style["color"] = "red";
            YaklasikPiyasaDegeriTxt.Style["color"] = "red";
            TahminiRayicDegeriTxt.Style["color"] = "red";
            //DegerleriKaydetBtn butonunu aktif ve görünür yap
            DegerleriKaydetBtn.Visible = true;
            ActiveTabQS= "DegerlemeLi";
            UtilityHelper.ScriptCalistir("setActiveTab('" + ActiveTabQS + "');");
        }
        protected void KayitliDegerGetirBtn_Click(object sender, EventArgs e)
        {
            Tasinmaz tasinmaz = new Tasinmaz();
            tasinmaz = new TasinmazService(LoggingContext).Select(TasinmazIdQS.ConvertToInt());
            if (tasinmaz == null)
            {
                Messages.Error("Taşınmaz bilgileri alınamadı.");
                return;
            }

            MuhasebeyeKayitliDegerTxt.Value = tasinmaz.MuhasebeyeKayitliDeger.ToString("N", new System.Globalization.CultureInfo("tr-TR"));
            EmlakBeyanDegeriTxt.Value = tasinmaz.EmlakBeyanDegeri.ToString("N", new System.Globalization.CultureInfo("tr-TR"));
            YaklasikPiyasaDegeriTxt.Value = tasinmaz.YaklasikPiyasaDegeri.ToString("N", new System.Globalization.CultureInfo("tr-TR"));
            TahminiRayicDegeriTxt.Value = tasinmaz.TahminiRayicDegeri.ToString("N", new System.Globalization.CultureInfo("tr-TR"));

            MuhasebeyeKayitliDegerTxt.Style["color"] = "black";
            EmlakBeyanDegeriTxt.Style["color"] = "black";
            YaklasikPiyasaDegeriTxt.Style["color"] = "black";
            TahminiRayicDegeriTxt.Style["color"] = "black";

            SerhBeyanIrtifakTabloOlustur(tasinmaz);
            if (tasinmaz.AltBolum)
            {
                BagimsizBolumTabloOlustur(tasinmaz);

                BagimsizBolumBtn.Visible = true;
                AltBolumlerdenDegerAlBtn.Visible = true;
                BagimsizBolumTabloContainer.Visible = true;
            }
            else
            {
                BagimsizBolumBtn.Visible = false;
                AltBolumlerdenDegerAlBtn.Visible = false;
                BagimsizBolumTabloContainer.Visible = false;
            }


            ActiveTabQS = "DegerlemeLi";
            UtilityHelper.ScriptCalistir("setActiveTab('" + ActiveTabQS + "');");
        }
        protected void DegerleriKaydetBtn_Click(object sender, EventArgs e)
        {
            try
            {
                Tasinmaz tasinmaz = new Tasinmaz();
                tasinmaz = new TasinmazService(LoggingContext).Select(TasinmazIdQS.ConvertToInt());
                if (tasinmaz == null)
                {
                    Messages.Error("Taşınmaz bilgileri alınamadı.");
                    return;
                }
                tasinmaz.MuhasebeyeKayitliDeger = MuhasebeyeKayitliDegerTxt.Value.ConvertToDecimal();
                tasinmaz.EmlakBeyanDegeri = EmlakBeyanDegeriTxt.Value.ConvertToDecimal();
                tasinmaz.YaklasikPiyasaDegeri = YaklasikPiyasaDegeriTxt.Value.ConvertToDecimal();
                tasinmaz.TahminiRayicDegeri = TahminiRayicDegeriTxt.Value.ConvertToDecimal();
                if (!new Model.Services.TBYS.TasinmazService(LoggingContext).Update(tasinmaz))
                {
                    Messages.Error("Taşınmaz değerleri güncellenemedi.");
                    return;
                }

                //MuhasebeyeKayitliDegerTxt.Value = tasinmaz.MuhasebeyeKayitliDeger.ToString("C", new System.Globalization.CultureInfo("tr-TR"));
                //EmlakBeyanDegeriTxt.Value = tasinmaz.EmlakBeyanDegeri.ToString("C", new System.Globalization.CultureInfo("tr-TR"));
                //YaklasikPiyasaDegeriTxt.Value = tasinmaz.YaklasikPiyasaDegeri.ToString("C", new System.Globalization.CultureInfo("tr-TR"));
                //TahminiRayicDegeriTxt.Value = tasinmaz.TahminiRayicDegeri.ToString("C", new System.Globalization.CultureInfo("tr-TR"));
                SerhBeyanIrtifakTabloOlustur(tasinmaz);
                if (tasinmaz.AltBolum)
                {
                    BagimsizBolumTabloOlustur(tasinmaz);

                    BagimsizBolumBtn.Visible = true;
                    AltBolumlerdenDegerAlBtn.Visible = true;
                    BagimsizBolumTabloContainer.Visible = true;
                }
                else
                {
                    BagimsizBolumBtn.Visible = false;
                    AltBolumlerdenDegerAlBtn.Visible = false;
                    BagimsizBolumTabloContainer.Visible = false;
                }


                ActiveTabQS = "DegerlemeLi";
                UtilityHelper.ScriptCalistir("setActiveTab('" + ActiveTabQS + "');");

            }
            catch (System.Threading.ThreadAbortException) { throw; }
            catch (Exception error)
            {
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.TasinmazGirisiWP.DegerleriKaydetBtn_Click", error);
            }
        }
        protected void SigortaBtn_Click(object sender, EventArgs e)
        {

            if (!string.IsNullOrEmpty(TasinmazIdQS))
            {
                string currentUrl = System.Web.HttpContext.Current.Request.Url.ToString();
                string newUrl = currentUrl.Substring(0, currentUrl.LastIndexOf("/"));
                newUrl += "/" + ProjeConstants.PAGE_TASINMAZSIGORTA_EKLESIL + "?SenderApp=TD&TasinmazId=" + TasinmazIdQS + "&EnvanterdeMi=" + EnvanterdeMiQS;
                Page.Response.Redirect(newUrl, true);
            }
        }
        protected void OnarimlarBtn_Click(object sender, EventArgs e)
        {
            string currentUrl = System.Web.HttpContext.Current.Request.Url.ToString();
            string newUrl = currentUrl.Substring(0, currentUrl.LastIndexOf("/"));
            newUrl += "/" + ProjeConstants.PAGE_TASINMAZONARIM_GIRIS + "?SenderApp=TD&TasinmazId=" + TasinmazIdQS + "&EnvanterdeMi=" + EnvanterdeMiQS;
            Page.Response.Redirect(newUrl, true);
        }
        protected void EnvanterdenCikarBtn_Click(object sender, EventArgs e)
        {
            //string newUrl = "/pages/EnvanterdenCikarma.aspx?SenderApp=TD&tId=" + TasinmazIdLbl.Text;
            string currentUrl = System.Web.HttpContext.Current.Request.Url.ToString();
            string newUrl = currentUrl.Substring(0, currentUrl.LastIndexOf("/"));
            newUrl += "/" + ProjeConstants.PAGE_TASINMAZ_ENVANTERDEN_CIKARMA + "?SenderApp=TD&TasinmazId=" + TasinmazIdQS;
            Page.Response.Redirect(newUrl, true);
        }
        protected void BackBtn_Click(object sender, EventArgs e)
        {
            string currentUrl = System.Web.HttpContext.Current.Request.Url.ToString();
            string rootUrl = currentUrl.Substring(0, currentUrl.LastIndexOf("/"));
            string newUrl = rootUrl + "/" + ProjeConstants.PAGE_TASINMAZ_LIST + "?TasinmazId=" + TasinmazIdQS;
            if (EnvanterdeMiQS.Equals(ProjeConstants.TASINMAZ_ENVANTERDEN_CIKTI.ToString()))
            {
                newUrl = rootUrl + "/" + ProjeConstants.PAGE_ENVANTERDENCIKANTASINMAZ_LIST + "?TasinmazId=" + TasinmazIdQS;
            }
            Page.Response.Redirect(newUrl, true);
        }
        protected void DeleteBtn_Click(object sender, EventArgs e)
        {

            //onay için modal popup açılacak. Onay verildikten sonra silme işlemi yapılacak.
            try
            {
                //Onay Popup Aç

                DeleteNowBtn.Visible = true;
                DeleteMesajLbl.Text = "Taşınmaza bağlı Bağışçı, Kira Sözleşmesi, Sigorta ve Onarım işlemleri gibi bilgiler kontrol edilerek silinecektir.";
                DeleteMesajLbl1.Text = "Bu taşınmazın silinmesini onaylıyor musunuz?";
                var openPopup = "OpenDeleteModal();";
                UtilityHelper.ScriptCalistir(openPopup);
            }
            catch (Exception ex)
            {
                if (ex is System.Threading.ThreadAbortException) throw;
                TbysWebPartLog.WriteError(LoggingContext, "TBYS.TasinmazGirisiWP.DeleteBtn_Click", ex);
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.TasinmazGirisiWP.DeleteBtn_Click", ex);
            }
            ///Tasinmazin siinmesi bir dizi konrol ile yapilabilir. Su an silme yetkisi kaldirildi SB 24.06.2021
//            if (true)
//            {
//            }
//            else
//            {
//#pragma warning disable CS0162 // Unreachable code detected
//                Tasinmaz tasinmaz = new Tasinmaz();
//#pragma warning restore CS0162 // Unreachable code detected
//                tasinmaz = new TasinmazService(LoggingContext).Select(TasinmazIdQS.ConvertToInt());
//                if (tasinmaz != null) //sildikten sonra önceki sayfaya dön
//                {

//                    if (!SozlesmesiVarMi(tasinmaz))
//                    {
//                        if (new Model.Services.TBYS.TasinmazService(LoggingContext).Delete(tasinmaz))
//                        {

//                            string currentUrl = System.Web.HttpContext.Current.Request.Url.ToString();
//                            string newUrl = currentUrl.Substring(0, currentUrl.LastIndexOf("/"));
//                            newUrl += "/" + ProjeConstants.PAGE_TASINMAZ_LIST;
//                            Page.Response.Redirect(newUrl, true);

//                        }
//                        else
//                    }
//                    else
//                    {
//                    }
//                }
//                else
//            }
        }
        protected void DeleteNowBtn_Click(object sender, EventArgs e)
        {
            try
            {
                Tasinmaz property = new TasinmazService(LoggingContext).Select(TasinmazIdQS.ConvertToInt());
                UtilityHelper.ScriptCalistir("CloseDeleteModal();");
                TasinmaziSil(property);
            }
            catch (System.Threading.ThreadAbortException) { throw; }
            catch (Exception error)
            {
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.TasinmazGirisiWP.DeleteNowBtn_Click", error);
            }
        }

        private void TasinmaziSil(Tasinmaz silinecekTasinmaz)
        {
            try
            {
                if (silinecekTasinmaz == null)
                {
                    Messages.Error("Taşınmaz bulunamadı");
                    return;
                }
                bool envanterdeMi = silinecekTasinmaz.EnvanterdeMi == ProjeConstants.TASINMAZ_ENVANTERDE;
                if (new Model.Services.TBYS.TasinmazService(LoggingContext).Delete(silinecekTasinmaz))
                {
                    string currentUrl = System.Web.HttpContext.Current.Request.Url.ToString();
                    string newUrl = currentUrl.Substring(0, currentUrl.LastIndexOf("/"));
                    newUrl += "/" + (envanterdeMi ? ProjeConstants.PAGE_TASINMAZ_LIST : ProjeConstants.PAGE_ENVANTERDENCIKANTASINMAZ_LIST);
                    Page.Response.Redirect(newUrl, true);
                }
                else
                {
                    Messages.Error("Taşınmaz silinemedi. Kayıt artık mevcut olmayabilir veya bağlı bölüm, bağış, sözleşme, onarım ya da sigorta kaydı bulunabilir.");
                }
            }
            catch (Exception ex)
            {
                if (ex is System.Threading.ThreadAbortException) throw;
                TbysWebPartLog.WriteError(LoggingContext, "TBYS.TasinmazGirisiWP.TasinmaziSil", ex);
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.TasinmazGirisiWP.TasinmaziSil", ex);
            }
        }

        protected void ResimlerBtn_Click(object sender, EventArgs e)
        {
            Tasinmaz tasinmaz = new Tasinmaz();
            tasinmaz = new TasinmazService(LoggingContext).Select(TasinmazIdQS.ConvertToInt());
            if (tasinmaz != null)
            {
                string currentUrl = System.Web.HttpContext.Current.Request.Url.ToString();
                string newUrl = currentUrl.Substring(0, currentUrl.LastIndexOf("/"));
                newUrl += "/" + ProjeConstants.PAGE_TASINMAZ_RESIMLER + "?TasinmazId=" + TasinmazIdQS + "&EnvanterdeMi=" + EnvanterdeMiQS;
                //"&tasinmazFoto=" + tasinmaz.TasinmazFoto
                //+ "&tasinmazFoto1=" + tasinmaz.TasinmazFoto1 + "&tasinmazFoto2=" + tasinmaz.TasinmazFoto2
                //+ "&tapuFoto=" + tasinmaz.TapuFoto + "&krokiFoto=" + tasinmaz.KrokiFoto + "&tahkikatFoto=" + tasinmaz.TahkikatFoto;
                Page.Response.Redirect(newUrl, true);
            }


        }
        protected void BagisciBtn_Click(object sender, EventArgs e)
        {
            Bagis bagis = new Bagis();
            bagis = new BagisService(LoggingContext).GetByTasinmazId(TasinmazIdQS.ConvertToInt());

            if (bagis == null)
            {
                Messages.Error("Bağışçı Bulunamadı. Bu taşınmaz henüz bir bağışçıyla ilişkilendirilmemiş. Lütfen Bağışçı sayfasından bağışçı ataması yapınız.");
            }
            else
            {
                TasinmazBagisci bagisci = new TasinmazBagisci();
                bagisci = new Model.Services.TBYS.TasinmazBagisciService(LoggingContext).GetById(bagis.BagisciId);
                if (bagisci == null)
                {
                    Messages.Error("Bağışçı Bulunamadı. Bu taşınmazın ilişkilendirildiği bağışçı bulunamadı. Lütfen Bağışçı sayfasından bağışçı ataması yapınız.");
                }
                else
                {
                    string currentUrl = System.Web.HttpContext.Current.Request.Url.ToString();
                    string newUrl = currentUrl.Substring(0, currentUrl.LastIndexOf("/"));
                    newUrl += "/" + ProjeConstants.PAGE_TASINMAZBAGISCI_KARTI + "?SenderApp=TD&TasinmazId=" + TasinmazIdQS + "&BagisciId=" + bagisci.Id + "&EnvanterdeMi=" + EnvanterdeMiQS;
                    Page.Response.Redirect(newUrl, true);
                }

            }


        }
        protected void CloseBtn_Click(object sender, EventArgs e)
        {
            string currentUrl = System.Web.HttpContext.Current.Request.Url.ToString();
            string newUrl = currentUrl.Substring(0, currentUrl.LastIndexOf("/")) + "/" + ProjeConstants.PAGE_HOME;
            Page.Response.Redirect(newUrl);
        }
        protected void NextBtn_Click(object sender, EventArgs e)
        {
            Tasinmaz tasinmaz = new Tasinmaz();
            tasinmaz = new TasinmazService(LoggingContext).Select(TasinmazIdQS.ConvertToInt());
            Tasinmaz sonrakiTasinmaz = new TasinmazService(LoggingContext).SelectNext(tasinmaz.Id);
            string newUrl = System.Web.HttpContext.Current.Request.Url.ToString();
            int queryIndex = newUrl.IndexOf("?");
            if (queryIndex > 0)
                newUrl = newUrl.Substring(0, queryIndex);
            newUrl = newUrl + "?DestinationApp=TD&TasinmazId=" + sonrakiTasinmaz.Id + "&EnvanterdeMi=" + EnvanterdeMiQS;
            Page.Response.Redirect(newUrl, true);
        }
        protected void PrevBtn_Click(object sender, EventArgs e)
        {
            Tasinmaz tasinmaz = new Tasinmaz();
            tasinmaz = new TasinmazService(LoggingContext).Select(TasinmazIdQS.ConvertToInt());
            Tasinmaz oncekiTasinmaz = new TasinmazService(LoggingContext).SelectPrev(tasinmaz.Id);
            string newUrl = System.Web.HttpContext.Current.Request.Url.ToString();
            int queryIndex = newUrl.IndexOf("?");
            if (queryIndex > 0)
                newUrl = newUrl.Substring(0, queryIndex);
            newUrl = newUrl + "?DestinationApp=TD&TasinmazId=" + oncekiTasinmaz.Id + "&EnvanterdeMi=" + EnvanterdeMiQS;
            Page.Response.Redirect(newUrl, true);
        }

        protected void IliDDL_SelectedIndexChanged(object sender, EventArgs e)
        {
            IlceDDLDoldur();
            BolgeTxtDoldur();
        }
        protected void KopyalaBtn_Click(object sender, EventArgs e)
        {

            try
            {
                int sourceId = TasinmazIdQS.ConvertToInt();
                var service = new TasinmazService(LoggingContext);
                Tasinmaz source = service.SelectEnvanterdenCikanTasinmaz(sourceId);
                if (source == null) { Messages.Error("Envanterden çıkan taşınmaz bulunamadı."); return; }
                TevhitHedefPanel.Visible = source.EnvanterdenCikmaSebebi == ProjeConstants.ENVANTERDEN_CIKARMA_TEVHIT;
                KopyalaNowBtn.Visible = true;
                SBIDeleteBtn.Visible = false;
                MesajLbl.Text = "Taşınmaz, bağımsız bölümleri, şerh, beyan ve irtifak kayıtları, taahhütleri ve mevcut PDF belgeleri kopyalanacak. "
                    + "Varsa bağış kaydı kopyalanacak. Son sigorta, onarımlar ve sözleşme bağlantıları yeni taşınmaza taşınacak.";
                MesajLbl1.Text = "Bu taşınmazdan kopyalanarak yeni bir taşınmaz yaratılmasını onaylıyor musunuz?";
                if (TevhitHedefPanel.Visible)
                {
                    TevhitHedefDDL.DataSource = service.GetMergeTargets(sourceId);
                    TevhitHedefDDL.DataValueField = "Id";
                    TevhitHedefDDL.DataTextField = "TapuBilgisi";
                    TevhitHedefDDL.DataBind();
                    TevhitHedefDDL.Items.Insert(0, new ListItem("Yeni taşınmaz oluştur", "0"));
                    MesajLbl.Text = "Yeni taşınmaz oluşturmayı seçerseniz: " + MesajLbl.Text;
                    MesajLbl1.Text = "Mevcut bir taşınmazı seçerseniz yalnızca kaynak ile hedef arasındaki bağlantı kaydedilir.";
                    KopyalaNowBtn.Text = "Tevhit Hedefini Onayla";
                }
                var openPopup = "OpenSBIModal();";
                UtilityHelper.ScriptCalistir(openPopup);
            }
            catch (Exception ex)
            {
                if (ex is System.Threading.ThreadAbortException) throw;
                TbysWebPartLog.WriteError(LoggingContext, "TBYS.TasinmazGirisiWP.KopyalaBtn_Click", ex);
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.TasinmazGirisiWP.KopyalaBtn_Click", ex);
            }
        }
        /// <summary>
        /// Envanterden Çikmis bir tasinmazi yeni bir tasinmaz olarak kopyalar
        /// Bölümleri, bağışı, şerh, beyan ve irtifak kayıtlarını, taahhütleri ve PDF belgelerini kopyalar.
        /// Son sigortayı, onarımları ve sözleşme bağlantılarını yeni taşınmaza taşır.
        /// İş verisi ve audit tek transaction içinde tamamlanır; resim referansları korunur.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void KopyalaNowBtn_Click(object sender, EventArgs e)
        {
            try
            {
                int sourceId = TasinmazIdQS.ConvertToInt();
                var service = new TasinmazService(LoggingContext);
                int targetId;
                if (TevhitHedefPanel.Visible && TevhitHedefDDL.SelectedValue != "0")
                {
                    if (!int.TryParse(TevhitHedefDDL.SelectedValue, out targetId) || targetId <= 0)
                    {
                        Messages.Error("Geçerli bir tevhit hedefi seçiniz.");
                        return;
                    }
                    service.LinkExistingMergeTarget(sourceId, targetId);
                }
                else
                {
                    targetId = service.CopyOutOfInventory(sourceId);
                }
                string newUrl = System.Web.HttpContext.Current.Request.Url.ToString();
                int queryIndex = newUrl.IndexOf("?");
                if (queryIndex > 0) newUrl = newUrl.Substring(0, queryIndex);
                newUrl += "?DestinationApp=TD&TasinmazId=" + targetId;
                Page.Response.Redirect(newUrl, true);
            }
            catch (System.Threading.ThreadAbortException) { throw; }
            catch (Exception error)
            {
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.TasinmazGirisiWP.KopyalaNowBtn_Click", error);
            }
        }
        protected void AltBolumChk_CheckedChanged(object sender, EventArgs e)
        {
            //AltBolumChk.checked ise bagimsiz Bölüm Buttonu görünsün
            if (AltBolumChk.Checked)
            {
                BagimsizBolumBtn.Visible = true;
                AltBolumlerdenDegerAlBtn.Visible = true;
            }
            else
            {
                BagimsizBolumBtn.Visible = false;
                AltBolumlerdenDegerAlBtn.Visible = false;
            }
        }
        #endregion
        #region BagimsizBolum_Table
        private void BagimsizBolumTabloOlustur(Tasinmaz tasinmaz)
        {
            var jsonData = BagimsizBolumTabloJson(tasinmaz);
            var jsString = CreateBagimsizBolumDataTable(jsonData);
            UtilityHelper.ScriptCalistir(jsString);
        }
        private string BagimsizBolumTabloJson(Tasinmaz tasinmaz)
        {
            string jSon = string.Empty;
            try
            {
                List<BagimsizBolumListItem> list = GetBagimsizBolumDataList(tasinmaz);
                var serializer = new JavaScriptSerializer();
                jSon = serializer.Serialize(list);
            }
            catch (Exception exception)
            {
                if (exception is System.Threading.ThreadAbortException) throw;
                TbysWebPartLog.WriteError(LoggingContext, "TBYS.TasinmazGirisiWP.BagimsizBolumTabloJson", exception);
                ExceptionHelper exceptionHelper = new ExceptionHelper();
                exceptionHelper.Exceptions.Add(exception);
                TbysWebPartLog.ReportErrors(LoggingContext, "TBYS.TasinmazGirisiWP.BagimsizBolumTabloJson", exceptionHelper.Exceptions);
            }
            return jSon;
        }
        private string CreateBagimsizBolumDataTable(string jsonData)
        {
            string tableString = @"
             jQuery(document).ready(function () {
                if ( jQuery.fn.DataTable.isDataTable('#CustomDataTable') ) {
                    jQuery('#CustomDataTable').DataTable().destroy();
                }
                jQuery('#CustomDataTable tbody').empty();
                jQuery('#CustomDataTable').DataTable({
                    data: " + jsonData + @",
                    columns: [
                        { data: 'BolumNo' },
                        { data: 'KullanimAmaci' },
                        { data: 'Nitelik' },
                        { data: 'MuhasebeyeKayitliDeger' },
                        { data: 'TahminiRayicDegeri' },
                        { data: 'EmlakBeyanDegeri' },
                        { data: 'YaklasikPiyasaDegeri' }
                    ],
                    'language': {
                        'url': '" + UtilityHelper.TurkishTxtURLGetir() + @"',
                        'decimal': ',',
                        'thousands': '.'
                    },
                    responsive: true,
                    dom: 'frtip',
                });
            });
            ";
            return tableString;
        }
        private List<BagimsizBolumListItem> GetBagimsizBolumDataList(Tasinmaz tasinmaz)
        {
            if (tasinmaz == null) return new List<BagimsizBolumListItem>();

            List<BagimsizBolumListItem> list = new List<BagimsizBolumListItem>();
            BagimsizBolum bbDao = new BagimsizBolum();
            List<BagimsizBolum> bbList = new BagimsizBolumService(LoggingContext).GetByTasinmazId(tasinmaz.Id);
            foreach (var bb in bbList)
            {
                BagimsizBolumListItem item = new BagimsizBolumListItem
                {
                    BolumNo = bb.BolumNo,
                    KullanimAmaci = bb.KullanimAmaci,
                    Nitelik = bb.Nitelik,
                    BBBrutAlan = bb.BBBrutAlan.ToString("N2"),
                    BBNetAlan = bb.BBNetAlan.ToString("N2"),
                    MuhasebeyeKayitliDeger = bb.MuhasebeyeKayitliDeger.ToString("C2", new System.Globalization.CultureInfo("tr-TR")),
                    TahminiRayicDegeri = bb.TahminiRayicDegeri.ToString("C2", new System.Globalization.CultureInfo("tr-TR")),
                    EmlakBeyanDegeri = bb.EmlakBeyanDegeri.ToString("C2", new System.Globalization.CultureInfo("tr-TR")),
                    YaklasikPiyasaDegeri = bb.YaklasikPiyasaDegeri.ToString("C2", new System.Globalization.CultureInfo("tr-TR"))
                };
                list.Add(item);
            }
            return list;
        }
        #endregion
        #region SerhBeyanIrtifak_Table
        //SerhBeyanIrtifak_Table'dan TabloOlustur() metodu ile DataTables'a json data ver

        private void SerhBeyanIrtifakTabloOlustur(Tasinmaz tasinmaz)
        {
            var jsonData = SerhBeyanIrtifakTabloJson(tasinmaz); //veri çekilip json a çeviriliyor
            var jsString = CreateSerhBeyanIrtifakDataTable(jsonData); //javascript kodu hazirlaniyor.
            UtilityHelper.ScriptCalistir(jsString);
        }
        private string SerhBeyanIrtifakTabloJson(Tasinmaz tasinmaz)
        {
            string jSon = string.Empty;
            try
            {
                List<SerhBeyanIrtifakListItem> list = GetSerhBeyanIrtifakDataList(tasinmaz);
                var serializer = new JavaScriptSerializer();
                jSon = serializer.Serialize(list);
            }
            catch (Exception exception)
            {
                if (exception is System.Threading.ThreadAbortException) throw;
                TbysWebPartLog.WriteError(LoggingContext, "TBYS.TasinmazGirisiWP.SerhBeyanIrtifakTabloJson", exception);
                ExceptionHelper exceptionHelper = new ExceptionHelper();
                exceptionHelper.Exceptions.Add(exception);
                TbysWebPartLog.ReportErrors(LoggingContext, "TBYS.TasinmazGirisiWP.SerhBeyanIrtifakTabloJson", exceptionHelper.Exceptions);
            }
            return jSon;
        }
        private string CreateSerhBeyanIrtifakDataTable(string jsonData)
        {
            string tableString = @"
             jQuery(document).ready(function () {
                if ( jQuery.fn.DataTable.isDataTable('#SerhBeyanIrtifakDataTable') ) {
                    jQuery('#SerhBeyanIrtifakDataTable').DataTable().destroy();
                }
                jQuery('#SerhBeyanIrtifakDataTable tbody').empty();
                jQuery.fn.dataTable.moment('DD.MM.YYYY');//sort date
                jQuery('#SerhBeyanIrtifakDataTable').DataTable({
                    data: " + jsonData + @",
                    pageLength: 5,
                    columns: [
                        { data: 'No' },
                        { data: 'SBI' },
                        { data: 'Aciklama' },
                        { data: 'MalikLehtar' },
                        { data: 'TesiKurumTarihYevmiye' },
                        { data: 'TerkinSebebi' },
                        { data: 'Duzenle', orderable: false },
                        { data: 'Sil', orderable: false }
                    ],
                    'order': [[0, 'desc']],//sort date desc
                    'language': {
                        'url': '" + UtilityHelper.TurkishTxtURLGetir() + @"',
                        'decimal': ',',
                        'thousands': '.'
                    },
                    responsive: true,
                    dom: 'frtip',
                });
            });
            ";
            return tableString;
        }
        private List<SerhBeyanIrtifakListItem> GetSerhBeyanIrtifakDataList(Tasinmaz tasinmaz)
        {
            if (tasinmaz == null)
            {
                Messages.Error("Taşınmaz bulunamadı");
                return new List<SerhBeyanIrtifakListItem>();
            }
            else
            {
                List<SerhBeyanIrtifakListItem> list = new List<SerhBeyanIrtifakListItem>();
                SerhBeyanIrtifak sbiDao = new SerhBeyanIrtifak();
                List<SerhBeyanIrtifak> sbiList = new SerhBeyanIrtifakService(LoggingContext).GetByTasinmazId(tasinmaz.Id);
                foreach (var sbi in sbiList)
                {
                    int serhBeyanIrtifakId = sbi.Id; // örnek id

                    SerhBeyanIrtifakListItem item = new SerhBeyanIrtifakListItem
                    {
                        No = sbi.Id,
                        SBI = sbi.SBI,
                        Aciklama = sbi.Aciklama,
                        MalikLehtar = sbi.MalikLehtar,
                        TesiKurumTarihYevmiye = sbi.TesisKurum +" " + sbi.Tarih.ConvertToDatetimeEmptyIfNull()+" " + sbi.Yevmiye,
                        TerkinSebebi = sbi.TerkinSebebi,
                        Duzenle = $"<button href='#' class='btn btn-primary' onclick=DuzenleSilModalAc({serhBeyanIrtifakId},{ProjeConstants.GUNCELLE.ReturnQuotedValue()});>Düzenle</button>",
                        Sil = $"<button href='#' class='btn btn-danger' onclick=DuzenleSilModalAc({serhBeyanIrtifakId},{ProjeConstants.SIL.ReturnQuotedValue()});>Sil</button>"
                    };

                    list.Add(item);
                }

                return list;
            }
        }
        private void SerhBeyanIrtifakDivModalAc(string islemTipi,int serhBeyanIrtifakId=0)
        {
            PortalLogContext context = SbiContext(serhBeyanIrtifakId);
            try
            {
                SBIKaydetBtn.Visible = false;
                SBIGuncelleBtn.Visible = false;
                SBIDeleteBtn.Visible = false;

                if (islemTipi.Equals(ProjeConstants.KAYDET) )
                {
                    //SerhBeyanIrtifakDiv modalini aç
                    //SerhBeyanIrtifakDiv içindeki alanlari hazirla
                    ModalBaslikLbl.InnerText = "Şerh Beyan ve İrtifak Ekle";
                    SerhBeyanIrtifakDDLDoldur();
                    MalikLehtarTxt.Text = string.Empty;
                    AciklamaTxt.Text = string.Empty;
                    TesisKurumTxt.Text = string.Empty;
                    TarihTxt.Value = string.Empty;
                    YevmiyeTxt.Text = string.Empty;
                    TerkinSebebiTxt.Text = string.Empty;
                    SBIAciklamaTxt.Text = string.Empty;
                    SBIKaydetBtn.Visible = true;
                    SBIGuncelleBtn.Visible = false;
                    UtilityHelper.ScriptCalistir("OpenSerhBeyanIrtifakModal();");


                }
                else if(islemTipi.Equals(ProjeConstants.GUNCELLE))
                {
                    if (serhBeyanIrtifakId > 0)
                    {
                        //SerhBeyanIrtifakDiv modalini aç
                        //SerhBeyanIrtifakDiv içindeki alanlari hazirla
                        ModalBaslikLbl.InnerText = "Şerh Beyan ve İrtifak Düzenle";
                        SerhBeyanIrtifakDDLDoldur();

                        //Seçilen Şerh Beyan ve İrtifak kaydini getir
                        SerhBeyanIrtifak sbi = new SerhBeyanIrtifak();
                        sbi = new SerhBeyanIrtifakService(context).GetById(serhBeyanIrtifakId);
                        if (sbi != null)
                        {
                            MalikLehtarTxt.Text = sbi.MalikLehtar;
                            AciklamaTxt.Text = sbi.Aciklama;
                            TesisKurumTxt.Text = sbi.TesisKurum;
                            TarihTxt.Value = sbi.Tarih.ConvertToDatetimeEmptyIfNull();
                            YevmiyeTxt.Text = sbi.Yevmiye;
                            TerkinSebebiTxt.Text = sbi.TerkinSebebi;
                            SBIAciklamaTxt.Text = sbi.Aciklama;

                            SBIGuncelleBtn.Visible = true;
                        }
                        UtilityHelper.ScriptCalistir("OpenSerhBeyanIrtifakModal();");
                    }
                    else
                    {
                        //hata mesaji ver, Şerh/Beyan/İrtifak kaydı bulunamadi
                        Messages.Error("Şerh Beyan ve İrtifak kaydı bulunamadı.");
                    }
                }
                else if (islemTipi.Equals(ProjeConstants.SIL))
                {
                    //Modali silme islemi onayi için aç
                    MesajLbl.Text = serhBeyanIrtifakId+ " Numaralı Şerh Beyan İrtifak Kaydı Silinecek";
                    MesajLbl1.Text = "Silme işlemini onaylıyor musunuz?";
                    TevhitHedefPanel.Visible = false;
                    KopyalaNowBtn.Visible = false;
                    SBIDeleteBtn.Visible = true;
                    UtilityHelper.ScriptCalistir("OpenModal();");
                }
                Tasinmaz tasinmaz = new Tasinmaz();
                tasinmaz = new TasinmazService(context).Select(TasinmazIdQS.ConvertToInt());
                if (tasinmaz != null)
                {
                    SerhBeyanIrtifakTabloOlustur(tasinmaz);
                    if (tasinmaz.AltBolum)
                    {
                        BagimsizBolumTabloOlustur(tasinmaz);
                    }
                }
                ActiveTabQS = "SerhBeyanIrtifakLi";
                UtilityHelper.ScriptCalistir("setActiveTab('" + ActiveTabQS + "');");
            }
            catch (System.Threading.ThreadAbortException) { throw; }
            catch (Exception error)
            {
                TbysWebPartLog.ReportError(context, "TBYS.TasinmazGirisiWP.SerhBeyanIrtifakDivModalAc", error);
            }
        }

        private void SerhBeyanIrtifakDDLDoldur()
        {
            //Serh,Beyan ve Irtifak seçeneklerini bunlari ProjeConstants içinde tanimla, sonra SerhBeyanIrtifakDDL içine ekle
            SerhBeyanIrtifakDDL.Items.Clear();
            SerhBeyanIrtifakDDL.Items.Add(new ListItem(ProjeConstants.SERH));
            SerhBeyanIrtifakDDL.Items.Add(new ListItem(ProjeConstants.BEYAN));
            SerhBeyanIrtifakDDL.Items.Add(new ListItem(ProjeConstants.IRTIFAK));
        }

        protected void SerhBeyanIrtifakEkleBtn_Click(object sender, EventArgs e)
        {
            SerhBeyanIrtifakDivModalAc(ProjeConstants.KAYDET);
        }
        protected void DuzenleSilBtn_Click(object sender, EventArgs e)
        {
            int parametreId = parametreIdLbl.Value.ConvertToInt();
            string paramIslemTipi = paramIslemTipiLbl.Value;

            SerhBeyanIrtifakDivModalAc(paramIslemTipi, parametreId);
        }
        protected void SBIKaydetBtn_Click(object sender, EventArgs e)
        {
            PortalLogContext context = LoggingContext;
            try
            {
                SerhBeyanIrtifak sbi = new SerhBeyanIrtifak();
                sbi.TasinmazId = TasinmazIdQS.ConvertToInt();
                sbi.SBI = SerhBeyanIrtifakDDL.SelectedValue;
                sbi.Aciklama = SBIAciklamaTxt.Text;
                sbi.MalikLehtar = MalikLehtarTxt.Text;
                sbi.TesisKurum = TesisKurumTxt.Text;
                sbi.Tarih = TarihTxt.Value.ConvertToDatetime();
                sbi.Yevmiye = YevmiyeTxt.Text;
                sbi.TerkinSebebi = TerkinSebebiTxt.Text;
                sbi.Olusturan = CurrentUserName;
                int sbiId = new SerhBeyanIrtifakService(context).Save(sbi);
                if (sbiId > 0) context = context.WithEntity("SerhBeyanIrtifak", sbiId);
                if (sbiId > 0)
                {
                    //SerhBeyanIrtifak tablosunu güncelle
                    Tasinmaz tasinmaz = new Tasinmaz();
                    tasinmaz = new TasinmazService(context).Select(TasinmazIdQS.ConvertToInt());
                    SerhBeyanIrtifakTabloOlustur(tasinmaz);
                    if (tasinmaz.AltBolum)
                    {
                        BagimsizBolumTabloOlustur(tasinmaz);
                    }
                    Messages.Success("Şerh Beyan ve İrtifak kaydı eklendi.", 2000);
                }
                else
                {
                    Messages.Error("Şerh Beyan ve İrtifak kaydı eklenemedi.");
                }
                ActiveTabQS = "SerhBeyanIrtifakLi";
                UtilityHelper.ScriptCalistir("setActiveTab('" + ActiveTabQS + "');");
            }
            catch (System.Threading.ThreadAbortException) { throw; }
            catch (Exception error)
            {
                TbysWebPartLog.ReportError(context, "TBYS.TasinmazGirisiWP.SBIKaydetBtn_Click", error);
            }
        }
        protected void SBIDeleteBtn_Click(object sender, EventArgs e)
        {
            PortalLogContext context = SbiContext(parametreIdLbl.Value.ConvertToInt());
            try
            {
                int parametreId = parametreIdLbl.Value.ConvertToInt();
                // SerhBeyanIrtifak tablosundan Id= parametreId olan kaydi güncelle
                SerhBeyanIrtifak sbi = new SerhBeyanIrtifak();
                sbi = new SerhBeyanIrtifakService(context).GetById(parametreId);
                if (sbi != null)
                {
                    if (new SerhBeyanIrtifakService(context).Delete(sbi))
                    {
                        //SerhBeyanIrtifak tablosunu güncelle
                        Tasinmaz tasinmaz = new Tasinmaz();
                        tasinmaz = new TasinmazService(context).Select(TasinmazIdQS.ConvertToInt());
                        SerhBeyanIrtifakTabloOlustur(tasinmaz);
                        if (tasinmaz.AltBolum)
                        {
                            BagimsizBolumTabloOlustur(tasinmaz);
                        }
                        Messages.Success("Şerh Beyan ve İrtifak kaydı silindi.", 2000);
                    }
                    else
                    {
                        Messages.Error("Şerh Beyan ve İrtifak kaydı silinemedi.");
                    }
                }
                ActiveTabQS = "SerhBeyanIrtifakLi";
                UtilityHelper.ScriptCalistir("setActiveTab('" + ActiveTabQS + "');");
            }
            catch (System.Threading.ThreadAbortException) { throw; }
            catch (Exception error)
            {
                TbysWebPartLog.ReportError(context, "TBYS.TasinmazGirisiWP.SBIDeleteBtn_Click", error);
            }
        }
        protected void SBIGuncelleBtn_Click(object sender, EventArgs e)
        {
            PortalLogContext context = SbiContext(parametreIdLbl.Value.ConvertToInt());
            try
            {
                int parametreId = parametreIdLbl.Value.ConvertToInt();
                // SerhBeyanIrtifak tablosundan Id= parametreId olan kaydi güncelle
                SerhBeyanIrtifak sbi = new SerhBeyanIrtifak();
                sbi = new SerhBeyanIrtifakService(context).GetById(parametreId);
                if (sbi != null)
                {
                    sbi.SBI = SerhBeyanIrtifakDDL.SelectedValue;
                    sbi.Aciklama = SBIAciklamaTxt.Text;
                    sbi.MalikLehtar = MalikLehtarTxt.Text;
                    sbi.TesisKurum = TesisKurumTxt.Text;
                    sbi.Tarih = TarihTxt.Value.ConvertToDatetime();
                    sbi.Yevmiye = YevmiyeTxt.Text;
                    sbi.TerkinSebebi = TerkinSebebiTxt.Text;
                    sbi.Degistiren = CurrentUserName;
                    if (new SerhBeyanIrtifakService(context).Update(sbi))
                    {
                        //SerhBeyanIrtifak tablosunu güncelle
                        Tasinmaz tasinmaz = new Tasinmaz();
                        tasinmaz = new TasinmazService(context).Select(TasinmazIdQS.ConvertToInt());
                        SerhBeyanIrtifakTabloOlustur(tasinmaz);
                        if (tasinmaz.AltBolum)
                        {
                            BagimsizBolumTabloOlustur(tasinmaz);
                        }
                        Messages.Success("Şerh Beyan ve İrtifak kaydı güncellendi.", 2000);
                    }
                    else
                    {
                        Messages.Error("Şerh Beyan ve İrtifak kaydı güncellenemedi.");
                    }
                    ActiveTabQS = "SerhBeyanIrtifakLi";
                    UtilityHelper.ScriptCalistir("setActiveTab('" + ActiveTabQS + "');");
                }
            }
            catch (System.Threading.ThreadAbortException) { throw; }
            catch (Exception error)
            {
                TbysWebPartLog.ReportError(context, "TBYS.TasinmazGirisiWP.SBIGuncelleBtn_Click", error);
            }
        }
        #endregion

        private class SerhBeyanIrtifakListItem
        {

            //SerhBeyanIrtifak tablosundan gelen veriler için kullanilacak sinif
            public int No { get; set; }
            public string SBI { get; set; }
            public string Aciklama { get; set; }
            public string MalikLehtar { get; set; }
            public string TesiKurumTarihYevmiye{ get; set; }
            public string TerkinSebebi { get; set; }
            public string Duzenle { get; set; }
            public string Sil { get; set; }


        }
        private class BagimsizBolumListItem
        {
            public string BolumNo { get; set; }
            public string KullanimAmaci { get; set; }
            public string Nitelik { get; set; }
            public string BBBrutAlan { get; set; }
            public string BBNetAlan { get; set; }
            public string MuhasebeyeKayitliDeger { get; set; }
            public string TahminiRayicDegeri { get; set; }
            public string EmlakBeyanDegeri { get; set; }
            public string YaklasikPiyasaDegeri { get; set; }
        }
    }
}
