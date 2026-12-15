using Model.Ortak;
using Model.TBYS;
using System;
using Utility.Logging;
using TBYS_WebParts.Logging;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using DAO.Ortak;
using Utility.HelperClasses;
using Utility.ProjeGlobal;

namespace TBYS_WebParts.OdemeAyristirmaWP
{
    [ToolboxItemAttribute(false)]
    public partial class OdemeAyristirmaWP : WebPart
    {
        private PortalLogContext LoggingContext
        {
            get
            {
                return PortalLogContext.FromCurrentRequest("TBYS", "OdemeAyristirmaWP");
            }
        }

        // Uncomment the following SecurityPermission attribute only when doing Performance Profiling on a farm solution
        // using the Instrumentation method, and then remove the SecurityPermission attribute when the code is ready
        // for production. Because the SecurityPermission attribute bypasses the security check for callers of
        // your constructor, it's not recommended for production purposes.
        // [System.Security.Permissions.SecurityPermission(System.Security.Permissions.SecurityAction.Assert, UnmanagedCode = true)]
        public OdemeAyristirmaWP()
        {
        }

        private string KiraSozlesmeIdQS
        {
            get
            {

                if (ViewState["KiraSozlesmeId"] == null)
                {
                    if (Page.Request.QueryString["KiraSozlesmeId"] != null)
                    {
                        ViewState["KiraSozlesmeId"] = Page.Request.QueryString["KiraSozlesmeId"];
                    }
                    else
                    {
                        ViewState["KiraSozlesmeId"] = string.Empty;
                    }
                }
                return ViewState["KiraSozlesmeId"].ToString();
            }

            set
            {
                ViewState["KiraSozlesmeId"] = value;
            }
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
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.OdemeAyristirmaWP.Page_Load", error);
            }
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            InitializeControl();
            this.ChromeType = PartChromeType.None;
        }
        private string KiraEkstreAktarmaIdQS
        {
            get
            {
                if (ViewState["KiraEkstreAktarmaId"] == null)
                {
                    if (Page.Request.QueryString["KiraEkstreAktarmaId"] != null)
                    {
                        ViewState["KiraEkstreAktarmaId"] = Page.Request.QueryString["KiraEkstreAktarmaId"];
                    }
                    else
                    {
                        ViewState["KiraEkstreAktarmaId"] = string.Empty;
                    }
                }
                return ViewState["KiraEkstreAktarmaId"].ToString();
            }

            set
            {
                ViewState["KiraEkstreAktarmaId"] = value;
            }
        }
        private List<OdemeListItem> OdemeAyristirmaListQS
        {
            get
            {
                if (ViewState["OdemeAyristirmaList"] == null)
                {
                    if (Page.Request.QueryString["OdemeAyristirmaList"] != null)
                    {
                        ViewState["OdemeAyristirmaList"] = Page.Request.QueryString["OdemeAyristirmaList"];
                    }
                    else
                    {
                        ViewState["OdemeAyristirmaList"] = new List<OdemeListItem>();
                    }
                }
                return (List<OdemeListItem>)ViewState["OdemeAyristirmaList"];
            }

            set
            {
                ViewState["OdemeAyristirmaList"] = value;
            }
        }
        private readonly IFormatProvider culturInfo = new CultureInfo(ProjeConstants.CULTUREINFO, true);
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                if (!Page.IsPostBack)
                {
                    KiraEkstreAktarma kiraEkstreAktarma = new KiraEkstreAktarma();
                    kiraEkstreAktarma = new Model.Services.TBYS.KiraEkstreAktarmaService(LoggingContext).GetById(KiraEkstreAktarmaIdQS.ConvertToInt());
                    if (kiraEkstreAktarma!=null)
                    {
                        Kiraci kiraci = new Kiraci();
                        kiraci = new Model.Services.TBYS.KiraciService(LoggingContext).GetById(kiraEkstreAktarma.KiraciId, LoggingContext);
                        if (kiraci != null)
                        {
                            AdiLbl.Text = kiraci == null ? "" : kiraci.Adi + " " + kiraci.Soyadi;
                        }
                        OdemeBilgileriniDoldur(kiraEkstreAktarma);
                        TabloOlustur(kiraEkstreAktarma);//aktarildi ise buttonlari göstermesin
                        if (kiraEkstreAktarma.AktarildiMi)
                        {
                            DisableAllButtons();
                        }
                    }
                    else
                    {
                        Messages.Error("Ödeme Bulunamadı.");
                    }
                }
            }
            catch (Exception exception)
            {
                if (exception is System.Threading.ThreadAbortException) throw;
                TbysWebPartLog.WriteError(LoggingContext, "TBYS.OdemeAyristirmaWP.Page_Load", exception);

                TbysWebPartLog.ReportError(LoggingContext, "TBYS.OdemeAyristirmaWP.Page_Load", exception);
            }
        }
        private void OdemeBilgileriniDoldur(KiraEkstreAktarma kiraEkstreAktarma)
        {
            if (kiraEkstreAktarma != null)
            {

                OdemeTarihiLbl.Text = kiraEkstreAktarma.OdemeTarihi.ConvertToDDMMYYYHHmmFormat();
                OdemeAciklamaTxt.Text = kiraEkstreAktarma.Aciklama;
                OdenenTutarLbl.Text = kiraEkstreAktarma.Tutar.ToString("N", culturInfo);
                KiraTutariLbl.Text = string.Empty.ReturnZeroIfNull().ConvertToDecimal().ToString("N", culturInfo);
                KesinTeminatLbl.Text = string.Empty.ReturnZeroIfNull().ConvertToDecimal().ToString("N", culturInfo);
                GeciciTeminatLbl.Text = string.Empty.ReturnZeroIfNull().ConvertToDecimal().ToString("N", culturInfo);
                KalanTutarLbl.Text = OdenenTutarLbl.Text;
                if (kiraEkstreAktarma.Uyari)
                {
                    if (!kiraEkstreAktarma.AktarildiMi)
                        OdemeyiSozlesmelereBolBtn.Visible = true;
                    //ekstreAktarmaListItem.KiraciAdi = "<a herf=# class='btn btn-outline-danger text-left' style='white-space:normal'  onclick=OpenModalOdemeBolustur(" + ekstreAktarmaListItem.KiraEkstreAktarmaId + ");> Böl ve Öde</a>";
                }
                else
                {
                    OdemeyiSozlesmelereBolBtn.Visible = false;
                }

            }

        }

        #region CustomDataTable 
        private void TabloOlustur(KiraEkstreAktarma kiraEkstreAktarma)
        {
            var jsonData = TabloJson(kiraEkstreAktarma); //veri çekilip json a çeviriliyor
            var jsString = CreateDataTable(jsonData); //javascript kodu hazirlaniyor.
            UtilityHelper.ScriptCalistir(jsString);
        }
        private string TabloJson(KiraEkstreAktarma kiraEkstreAktarma)
        {
            string jSon = string.Empty;
            if (kiraEkstreAktarma!=null)
            {
                if (kiraEkstreAktarma.AktarildiMi)
                {
                    AktarildiMiLbl.Text = " ( A K T A R I L D I )";
                    OdemeAyristirmaTabledanDoldur(kiraEkstreAktarma);
                }
                try
                {
                    var serializer = new JavaScriptSerializer();
                    jSon = serializer.Serialize(OdemeAyristirmaListQS);
                }
                catch (Exception exception)
                {
                    if (exception is System.Threading.ThreadAbortException) throw;
                    TbysWebPartLog.WriteError(LoggingContext, "TBYS.OdemeAyristirmaWP.TabloJson", exception);
                    ExceptionHelper exceptionHelper = new ExceptionHelper();
                    exceptionHelper.Exceptions.Add(exception);
                    TbysWebPartLog.ReportErrors(LoggingContext, "TBYS.OdemeAyristirmaWP.TabloJson", exceptionHelper.Exceptions);
                } 
            }
            return jSon;
        }

        private void OdemeAyristirmaTabledanDoldur(KiraEkstreAktarma kiraEkstreAktarma)
        {
            OdemeAyristirma odemeAyristirma = new OdemeAyristirma();
            DataTable dataTable = new Model.Services.TBYS.OdemeAyristirmaService(LoggingContext).GetByKiraEkstreAktarmaId(kiraEkstreAktarma.Id);
            if (dataTable != null)
            {
                OdemeAyristirmaListQS.Clear();
                foreach (DataRow dataRow in dataTable.Rows)
                {
                    int kiraciId = dataRow["KiraciId"].ReturnZeroIfNull().ConvertToInt();
                    string odemeTarihi = dataRow["OdemeTarihi"].ReturnEmptyIfNull().ConvertToDDMMYYYHHmmFormat();
                    string odemeSebebi = dataRow["OdemeSebebi"].ToString();
                    decimal tutar = dataRow["Tutar"].ConvertToDecimal();
                    string kiraci = dataRow["AdiSoyadi"].ToString();

                    OdemeListItem odemeListItem = new OdemeListItem();

                    odemeListItem.OdemeTarihi = odemeTarihi;
                    odemeListItem.Tutar = tutar;
                    odemeListItem.OdemeSebebi = odemeSebebi;
                    odemeListItem.KiraEkstreAktarmaId = kiraEkstreAktarma.Id;
                    odemeListItem.KiraSozlesmeId = SozlesmeGetir(kiraciId, kiraEkstreAktarma.OdemeTarihi);
                    odemeListItem.OdemeId = kiraEkstreAktarma.OdemeId;
                    odemeListItem.Kiraci = kiraci +"(KiracıNo:"+kiraciId+" SözleşmeNo:"+ odemeListItem.KiraSozlesmeId+")";

                    OdemeAyristirmaListQS.Add(odemeListItem);
                    if (ToplamlariDuzenle(kiraEkstreAktarma.AktarildiMi))
                    {
                        OdemeAyristirmaListQS.Remove(odemeListItem);//ödenen tutar asildi ise listeden çikar
                    }
                }
            }
        }

        private string CreateDataTable(string jsonData)
        {
            string tableString = @"
                if ( jQuery.fn.DataTable.isDataTable('#CustomDataTable') ) {
                    jQuery('#CustomDataTable').DataTable().destroy();
                }
                jQuery('#CustomDataTable tbody').empty();

                jQuery.fn.dataTable.moment('DD.MM.YYYY HH:mm');//sort date
                jQuery(document).ready(function () {
                    jQuery('#CustomDataTable').DataTable({
                        'initComplete': function (settings, json) {//tablo yüklendiginde
                            var api = this.api();
                            var row = api.row(function (idx, data, node) { //secilen toplantiya gider
                                return data['Secildi'] == true;
                            });
                            if (row.length > 0) {
                                row.select()
                                    .show()
                                    .draw(false);
                            }
                        },
                        data: " + jsonData + @",
                        columns: [
                            { data: 'OdemeTarihi'},
                            { data: 'OdemeSebebi'},
                            { data: 'Tutar'},
                            { data: 'Kiraci'},
                            { data: 'Duzenle'},
                            { data: 'Sil'},
                        ],
                        columnDefs: [
                            {
                                targets: 2,
                                className: 'dt-body-right'
                            }
                          ],
                        'language': {
                            'url': '" + UtilityHelper.TurkishTxtURLGetir() + @"',
                            'decimal': ',',
                            'thousands': '.'
                        },
                        responsive: true,
                        destroy: true,
                        pageLength:100,
                        dom: 'rti',

                        });
                    });

            ";

            return tableString;
        }
        #endregion
        protected void KaydetBtn_Click(object sender, EventArgs e)
        {
            KiraEkstreAktarma kiraEkstreAktarma = new KiraEkstreAktarma();
            kiraEkstreAktarma = new Model.Services.TBYS.KiraEkstreAktarmaService(LoggingContext).GetById(KiraEkstreAktarmaIdQS.ConvertToInt());
            if (OdemeAyristirmaAtomicKaydet(kiraEkstreAktarma))
            {
                DisableAllButtons();
            }
            TabloOlustur(kiraEkstreAktarma);
        }

        private bool OdemeAyristirmaAtomicKaydet(KiraEkstreAktarma kiraEkstreAktarma)
        {
            try
            {
                int savedCount = 0;
                using (SqlTransactionContext transaction = new SqlTransactionContext())
                {
                    if (kiraEkstreAktarma == null) throw new InvalidOperationException("Banka ekstresi bulunamadı.");
                    kiraEkstreAktarma = new Model.Services.TBYS.KiraEkstreAktarmaService(LoggingContext).GetById(kiraEkstreAktarma.Id, transaction);
                    if (kiraEkstreAktarma == null || kiraEkstreAktarma.AktarildiMi) throw new InvalidOperationException("Banka ekstresi aktarıma uygun değil.");
                    foreach (OdemeListItem item in OdemeAyristirmaListQS)
                    {
                        OdemeAyristirma odemeAyristirma = new OdemeAyristirma
                        {
                            KiraEkstreAktarmaId = item.KiraEkstreAktarmaId,
                            KiraciId = item.KiraciId,
                            SozlesmeId = item.KiraSozlesmeId,
                            DovizCinsi = item.DovizCinsi,
                            OdemeSebebiId = item.OdemeSebebiId,
                            OdemeTarihi = kiraEkstreAktarma.OdemeTarihi,
                            OdemeSaati = item.OdemeSaati,
                            Tutar = item.Tutar,
                            Aciklama = item.Aciklama
                        };

                        if (item.OdemeSebebiId == ProjeConstants.ODEMESEBEBI_KIRA_INT)
                        {
                            OdemePlani plan = OdemePlaniGetir(item.KiraSozlesmeId, item.KiraciId, kiraEkstreAktarma.OdemeTarihi, transaction);
                            if (plan == null)
                            {
                                Messages.Warning(string.Format(culturInfo,
                                    "{0} numaralı ekstredeki {1:dd.MM.yyyy} tarihli ödeme için tek bir taksit belirlenemedi. " +
                                    "{2} numaralı kiracı için seçilen {3} numaralı sözleşmeyi ve ödeme planını kontrol edin. Ayrıştırma kaydedilmedi.",
                                    kiraEkstreAktarma.Id, kiraEkstreAktarma.OdemeTarihi, item.KiraciId, item.KiraSozlesmeId));
                                return false;
                            }
                            Odeme kiraOdemesi = new Odeme
                            {
                                Aciklama = item.Aciklama,
                                KiraciId = item.KiraciId,
                                SozlesmeId = item.KiraSozlesmeId,
                                OdemePlaniId = plan.Id,
                                OdemeTarihi = kiraEkstreAktarma.OdemeTarihi,
                                OdenenTutar = item.Tutar
                            };
                            odemeAyristirma.OdemeId = new Model.Services.TBYS.OdemeService(LoggingContext).Save(kiraOdemesi, transaction);
                        }
                        else if (item.OdemeSebebiId == ProjeConstants.ODEMESEBEBI_KESINTEMINAT_INT ||
                                 item.OdemeSebebiId == ProjeConstants.ODEMESEBEBI_GECICITEMINAT_INT)
                        {
                            KiraSozlesme kiraSozlesme = new Model.Services.TBYS.KiraSozlesmeService(LoggingContext).GetById(item.KiraSozlesmeId, transaction);
                            if (kiraSozlesme == null) throw new InvalidOperationException("Teminatın sözleşmesi bulunamadı.");
                            if (kiraSozlesme != null)
                            {
                                TeminatIslem teminatIslem = new TeminatIslem
                                {
                                    KiraciId = kiraSozlesme.KiraciId,
                                    Aciklama = item.Aciklama,
                                    DovizCinsi = ProjeConstants.DOVIZ_TL,
                                    IslemTarihi = kiraEkstreAktarma.OdemeTarihi,
                                    IslemTipi = item.OdemeSebebiId == ProjeConstants.ODEMESEBEBI_KESINTEMINAT_INT ? ProjeConstants.TEMINAT_ODEMESI : ProjeConstants.TEMINAT_GECICITEMINATODEMESI,
                                    IslemTutari = item.Tutar
                                };
                                odemeAyristirma.TeminatIslemId = new Model.Services.TBYS.TeminatIslemService(LoggingContext).Save(teminatIslem, transaction);
                            }
                        }

                        if (new Model.Services.TBYS.OdemeAyristirmaService(LoggingContext).Save(odemeAyristirma, transaction) <= 0)
                            throw new InvalidOperationException("Ödeme ayrıştırma satırı kaydedilemedi.");
                        savedCount++;
                    }

                    if (kiraEkstreAktarma != null)
                    {
                        kiraEkstreAktarma.Aciklama += "--Ödeme Ayristirildi--";
                        kiraEkstreAktarma.AktarildiMi = true;
                        kiraEkstreAktarma.Degistiren = UtilityHelper.GetCurrentUserName();
                        if (!new Model.Services.TBYS.KiraEkstreAktarmaService(LoggingContext).Update(kiraEkstreAktarma, transaction))
                            throw new InvalidOperationException("Banka ekstresi güncellenemedi.");
                    }

                    if (savedCount == 0) throw new InvalidOperationException("Kaydedilecek ödeme ayrıştırması bulunamadı.");
                    transaction.Complete();
                }
                if (savedCount > 0)
                {
                    Messages.Success("Ödeme Bilgileri Kaydedildi", 2000);
                }
                else
                {
                    Messages.Error("Ödeme Bilgileri Kaydedilemedi");
                }
                return savedCount > 0;
            }
            catch (Exception ex)
            {
                if (ex is System.Threading.ThreadAbortException) throw;
                TbysWebPartLog.WriteError(LoggingContext, "TBYS.OdemeAyristirmaWP.OdemeAyristirmaAtomicKaydet", ex);
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.OdemeAyristirmaWP.OdemeAyristirmaAtomicKaydet", ex);
                return false;
            }
        }

        private void DisableAllButtons()
        {
            KiraOdemesiEkleBtn.Enabled = false;
            KiraOdemesiEkleBtn.Visible = false;
            KesinTeminatEkleBtn.Enabled = false;
            KesinTeminatEkleBtn.Visible = false;
            GeciciTeminatEkleBtn.Enabled = false;
            GeciciTeminatEkleBtn.Visible = false;
            OdemeyiSozlesmelereBolBtn.Enabled = false;
            OdemeyiSozlesmelereBolBtn.Visible = false;
            KaydetBtn.Enabled = false;  
            KaydetBtn.Visible = false;  
        }

        private OdemePlani OdemePlaniGetir(int kiraSozlesmeId, int kiraciId, DateTime odemeTarihi, SqlTransactionContext transaction)
        {
            KiraSozlesme sozlesme = new Model.Services.TBYS.KiraSozlesmeService(LoggingContext).GetById(kiraSozlesmeId, transaction);
            if (sozlesme == null || sozlesme.KiraciId != kiraciId) return null;

            int sonTaksit = Math.Max(1, Math.Min(12, sozlesme.TaksitSayisi));
            DateTime odemeGunu = odemeTarihi.Date;
            OdemePlani secilen = null;
            var planlar = new Model.Services.TBYS.OdemePlaniService(LoggingContext).GetBySozlesmeId(kiraSozlesmeId, transaction);
            foreach (OdemePlani plan in planlar)
            {
                if (plan.Sira < 1 || plan.Sira > sonTaksit) continue;
                DateTime baslangic = plan.VadeBasTar.Date;
                if (baslangic == DateTime.MinValue) return null;
                // Eski planlarda bitiş günü boşsa aylık vade kuralını kullan.
                DateTime bitis = plan.VadeBitTar == DateTime.MinValue ? baslangic.AddMonths(1).AddDays(-1) : plan.VadeBitTar.Date;
                if (bitis < baslangic) return null;

                if (odemeGunu < baslangic && plan.Sira != 1) continue;
                if (odemeGunu > bitis && plan.Sira != sonTaksit) continue;
                if (secilen != null) return null;
                secilen = plan;
            }
            return secilen;
        }

        protected void KiraOdemesiEkleBtn_Click(object sender, EventArgs e)
        {
            OdemeEkleModalAc(ProjeConstants.ODEMESEBEBI_KIRA, ProjeConstants.ODEMESEBEBI_KIRA_INT, "Kira Ödemesi Eklenecek");
        }
        protected void OdemeyiSozlesmelereBolBtn_Click(object sender, EventArgs e)
        {
            OdemeEkleModalAc(ProjeConstants.ODEMESEBEBI_KIRA, ProjeConstants.ODEMESEBEBI_KIRA_INT, "Kira Ödemesi Eklenecek");
        }

        private void OdemeEkleModalAc(string odemeSebebi, int odemeSebebiId, string title)
        {
            KiraEkstreAktarma kiraEkstreAktarma = new KiraEkstreAktarma();
            kiraEkstreAktarma = new Model.Services.TBYS.KiraEkstreAktarmaService(LoggingContext).GetById(KiraEkstreAktarmaIdQS.ConvertToInt());
            if (kiraEkstreAktarma != null)
            {

                Kiraci kiraci = new Kiraci();
                string kiraciAdi = string.Empty;
                string kiraciSoyadi = string.Empty;
                if (kiraEkstreAktarma.KiraciId > 0)
                {
                            kiraci = new Model.Services.TBYS.KiraciService(LoggingContext).GetById(kiraEkstreAktarma.KiraciId);
                    if (kiraci != null)
                    {
                        kiraciAdi = kiraci.Adi.Trim();// (kiraci.Adi + " " + kiraci.Soyadi).Trim();
                        kiraciSoyadi = kiraci.Soyadi.Trim();// (kiraci.Adi + " " + kiraci.Soyadi).Trim();
                    }
                }

                Kiraci kiraciDao = new Kiraci();

                KiraciDDL.Items.Clear();

                string ekstredekiKiraciAdi = kiraEkstreAktarma.Adi;// + " " + kiraEkstreAktarma.Soyadi;
                string ekstredekiKiraciSoyadi = kiraEkstreAktarma.Soyadi;
                if (!string.IsNullOrEmpty(ekstredekiKiraciAdi) || !string.IsNullOrEmpty(kiraciAdi))
                {
                            List<Kiraci> kiraciList = new Model.Services.TBYS.KiraciService(LoggingContext).GetByName(string.IsNullOrEmpty(kiraciAdi) ? ekstredekiKiraciAdi : kiraciAdi, string.IsNullOrEmpty(kiraciSoyadi) ? ekstredekiKiraciSoyadi : kiraciSoyadi);
                    if (kiraciList.Count > 0)
                    {

                        foreach (var item in kiraciList)
                        {
                            KiraSozlesme kiraSozlesme = new KiraSozlesme();
                            kiraSozlesme = new Model.Services.TBYS.KiraSozlesmeService(LoggingContext).GetNearestByKiraciIdAndDate(item.Id, kiraEkstreAktarma.OdemeTarihi);
                            if (kiraSozlesme != null)
                            {
                                KiraciDDL.Enabled = true;
                                string sozlesme = kiraSozlesme.SozBasTar.ConvertToDatetimeEmptyIfNull() + "-" + kiraSozlesme.SozBitTar.ConvertToDatetimeEmptyIfNull();
                                string kiraciBilgisi = "* " +(item.Adi + " " + item.Soyadi).Trim() + " (" + item.Adres + ")" + " (Sözlesme:" + sozlesme + ", Kira Bedeli:"+kiraSozlesme.KiraBedeli.ToString("N", culturInfo)+")";
                                //KiraciDDL.Items.Add(new ListItem(kiraciBilgisi, item.Id.ToString()));
                                ListItem li1= new ListItem (kiraciBilgisi, item.Id.ToString());
                                li1.Attributes.Add("title", kiraciBilgisi);
                                li1.Attributes.Add("style", "white-space:normal !important");
                                KiraciDDL.Items.Add(li1);
                            }

                        }
                    }
                }
                KiraciIdLbl.Text = kiraEkstreAktarma.KiraciId.ToString();
                if (KiraciDDL.Items.Count > 0)
                {
                    KiraciIdLbl.Text = KiraciDDL.SelectedItem.Value;
                }
                OdemeTarihiLbl.Text = kiraEkstreAktarma.OdemeTarihi.ConvertToDDMMYYYHHmmFormat();
                OdemeSaatiLbl.Text = kiraEkstreAktarma.OdemeTarihi.ToString("HH:mm");

                DovizCinsiLbl.Text = kiraEkstreAktarma.DovizCinsi;
                IslemTutariTxt.Value = 0.ToString();
                IslemAciklamaTxt.Text = string.Empty;
                OdemeSebebiLbl.Text = odemeSebebi;
                OdemeSebebiIdLbl.Text = odemeSebebiId.ToString();
                KiraEkstreAktarmaIdLbl.Text = kiraEkstreAktarma.Id.ToString();
                OdemeIdLbl.Text = kiraEkstreAktarma.OdemeId.ToString();
                KaydetVeyaGuncelleHdn.Value = ProjeConstants.KAYDET;
                ModalTitleLbl.Text = title;
                UtilityHelper.ScriptCalistir("OpenOdemeEkleModal();");
            }
        }

        protected void KesinTeminatEkleBtn_Click(object sender, EventArgs e)
        {
            OdemeEkleModalAc(ProjeConstants.ODEMESEBEBI_KESINTEMINAT, ProjeConstants.ODEMESEBEBI_KESINTEMINAT_INT, "Kesin Teminat Ödemesi Eklenecek");
        } 
        protected void GeciciTeminatEkleBtn_Click(object sender, EventArgs e)
        {
            OdemeEkleModalAc(ProjeConstants.ODEMESEBEBI_GECICITEMINAT, ProjeConstants.ODEMESEBEBI_GECICITEMINAT_INT, "Geçici Teminat Ödemesi Eklenecek");
        }
        protected void ListeyeEkleNowBtn_Click(object sender, EventArgs e)
        {
            KiraEkstreAktarma kiraEkstreAktarma = new KiraEkstreAktarma();
            kiraEkstreAktarma = new Model.Services.TBYS.KiraEkstreAktarmaService(LoggingContext).GetById(KiraEkstreAktarmaIdQS.ConvertToInt());
            if (kiraEkstreAktarma!=null)
            {
                decimal islemTutari = IslemTutariTxt.Value.ConvertToDecimal();
                if (islemTutari >= 0)
                {
                    OdemeListItem odemeListItem = new OdemeListItem();
                    int kiraciId = KiraciDDL.Items.Count > 0 ? KiraciDDL.SelectedItem.Value.ConvertToInt() : KiraciIdLbl.Text.ConvertToInt();
                    Kiraci kiraci = new Model.Services.TBYS.KiraciService(LoggingContext).GetById(kiraciId);
                    if (kiraci == null)
                    {
                        Messages.Warning("Ödeme satırı için geçerli bir kiracı seçin.");
                        TabloOlustur(kiraEkstreAktarma);
                        return;
                    }
                    odemeListItem.Kiraci = (kiraci.Adi + " " + kiraci.Soyadi).Trim() + " (" + kiraci.Adres + ")" + " (Kiracı No:" + kiraci.Id + ")";

                    odemeListItem.OdemeTarihi = kiraEkstreAktarma.OdemeTarihi.ConvertToDDMMYYYHHmmFormat();
                    odemeListItem.OdemeSaati = kiraEkstreAktarma.OdemeTarihi.ToString("HH:mm");
                    odemeListItem.DovizCinsi = kiraEkstreAktarma.DovizCinsi;
                    odemeListItem.Tutar = islemTutari;
                    odemeListItem.Aciklama = IslemAciklamaTxt.Text;
                    odemeListItem.OdemeSebebiId = OdemeSebebiIdLbl.Text.ConvertToInt();
                    odemeListItem.OdemeSebebi = OdemeSebebiLbl.Text;
                    odemeListItem.KiraEkstreAktarmaId = kiraEkstreAktarma.Id;
                    odemeListItem.KiraciId = kiraciId;
                    odemeListItem.KiraSozlesmeId = SozlesmeGetir(kiraciId, kiraEkstreAktarma.OdemeTarihi);
                    odemeListItem.OdemeId = kiraEkstreAktarma.OdemeId;

                    if (!kiraEkstreAktarma.AktarildiMi)
                    {
                        odemeListItem.Duzenle = "<a href='#' class='btn btn-outline-primary' onclick=GuncelleModalDoldur('" + odemeListItem.GuId + "');>Düzenle</a>";
                        odemeListItem.Sil = "<a href='#' class='btn btn-outline-danger' onclick=SatirSil('" + odemeListItem.GuId + "')>Sil</a>";
                    }

                    OdemeAyristirmaListQS.Add(odemeListItem);
                    if (ToplamlariDuzenle(kiraEkstreAktarma.AktarildiMi)) 
                    {
                        OdemeAyristirmaListQS.Remove(odemeListItem);//ödenen tutar asildi ise listeden çikar
                    }
                }
                else
                {
                    Messages.Error("Ödenen tutarı aştınız.", 2000);
                } 
            }
            TabloOlustur(kiraEkstreAktarma);
            UtilityHelper.ScriptCalistir("CloseModal()");
        }

        private int SozlesmeGetir(int kiraciId, DateTime odemeTarihi)
        {
            int sozlesmeId = 0;
            KiraSozlesme kiraSozlesme = new KiraSozlesme();
            kiraSozlesme = new Model.Services.TBYS.KiraSozlesmeService(LoggingContext).GetNearestByKiraciIdAndDate(kiraciId, odemeTarihi);
            if (kiraSozlesme != null)
            {
                sozlesmeId=kiraSozlesme.Id;
            }
            return sozlesmeId;
        }

        protected void ModalGuncelleBtn_Click(object sender, EventArgs e)
        {
            OdemeGuncelleModalAc();
        }

        private void OdemeGuncelleModalAc()
        {
            string guid = GuncelleGuidHdn.Value;
            var odemeListItem = OdemeAyristirmaListQS.Find(x => x.GuId == guid);
            if (odemeListItem != null)
            {

                IslemTutariTxt.Value = odemeListItem.Tutar.ToString("N", culturInfo);
                IslemAciklamaTxt.Text = odemeListItem.Aciklama;
                OdemeSebebiIdLbl.Text = odemeListItem.OdemeSebebiId.ToString();
                OdemeSebebiLbl.Text = odemeListItem.OdemeSebebi;
                UtilityHelper.SetDDLValue(KiraciDDL, odemeListItem.KiraciId.ToString());
                KiraciDDL.Enabled = false;
                KaydetVeyaGuncelleHdn.Value = ProjeConstants.GUNCELLE;
                ModalTitleLbl.Text = "Ödeme Güncellenecek";
                UtilityHelper.ScriptCalistir("OpenOdemeEkleModal();");
            }
            else
            {
                Messages.Error("Kayıt bulunamadı", 2000);
            }

        }

        protected void ListeyiGuncelleNowBtn_Click(object sender, EventArgs e)
        {
            KiraEkstreAktarma kiraEkstreAktarma = new KiraEkstreAktarma();
            kiraEkstreAktarma = new Model.Services.TBYS.KiraEkstreAktarmaService(LoggingContext).GetById(KiraEkstreAktarmaIdQS.ConvertToInt());
            if (kiraEkstreAktarma == null)
            {
                Messages.Warning("Banka ekstresi bulunamadı. Sayfayı yenileyip tekrar deneyin.");
                return;
            }
            decimal islemTutari = IslemTutariTxt.Value.ConvertToDecimal();
            if (islemTutari >= 0)
            {

                string guid = GuncelleGuidHdn.Value;
                var odemeListItem = OdemeAyristirmaListQS.Find(x => x.GuId == guid);
                decimal oncekiTutar = odemeListItem.Tutar;

                odemeListItem.Tutar = IslemTutariTxt.Value.ConvertToDecimal();
                odemeListItem.Aciklama = IslemAciklamaTxt.Text;
                odemeListItem.KiraSozlesmeId = SozlesmeGetir(odemeListItem.KiraciId, kiraEkstreAktarma.OdemeTarihi);

                if (ToplamlariDuzenle(kiraEkstreAktarma.AktarildiMi))
                {
                    odemeListItem.Tutar = oncekiTutar;//ödenen tutar asildi ise eski tutara dön
                }
            }
            else
            {
                Messages.Error("Ödenen tutarı aştınız.", 2000);
            }
            TabloOlustur(kiraEkstreAktarma);
            UtilityHelper.ScriptCalistir("CloseModal()");
        }
        private bool ToplamlariDuzenle(bool aktarildiMi)
        {
            bool toplamAsildiMi = false;
            decimal odenenTutar = OdenenTutarLbl.Text.ConvertToDecimal();
            decimal kesinTeminat = 0;
            decimal geciciTeminat =0;
            decimal kira =0;

            foreach (var item in OdemeAyristirmaListQS)
            {
                decimal islemTutari = item.Tutar;
                switch (item.OdemeSebebiId)
                {
                    case ProjeConstants.ODEMESEBEBI_KESINTEMINAT_INT:
                        {
                            kesinTeminat += islemTutari;
                            break;
                        }
                    case ProjeConstants.ODEMESEBEBI_GECICITEMINAT_INT:
                        {
                            geciciTeminat += islemTutari;
                            break;
                        }
                    case ProjeConstants.ODEMESEBEBI_KIRA_INT:
                        {
                            kira += islemTutari;
                            break;
                        }
                }
            }

            decimal toplam = kira + kesinTeminat + geciciTeminat ;
            decimal fark = odenenTutar - toplam;
            if (fark < 0)
            {
                toplamAsildiMi = true;
                Messages.Error("Toplam ödenen tutarı aştınız, girdiğiniz tutar listeye eklenmedi.", 2000);
            }
            else
            {
                KesinTeminatLbl.Text = kesinTeminat.ToString("N", culturInfo);
                GeciciTeminatLbl.Text = geciciTeminat.ToString("N", culturInfo);
                KiraTutariLbl.Text = kira.ToString("N", culturInfo);
                decimal kalanTutar = odenenTutar - kesinTeminat - geciciTeminat - kira;
                KalanTutarLbl.Text = kalanTutar.ToString("N", culturInfo); 
            }
            if ((fark == 0) && !aktarildiMi)
            {
                KaydetBtn.Visible = true;
            }
            else
            {
                KaydetBtn.Visible = false;
            }
            return toplamAsildiMi;
        }

        protected void SatirSilBtn_Click(object sender, EventArgs e)
        {
            string guid = SilGuidHdn.Value;
            var odemeListItem = OdemeAyristirmaListQS.Find(x => x.GuId == guid);
            if (odemeListItem != null)
            {
                OdemeAyristirmaListQS.Remove(odemeListItem);
                KiraEkstreAktarma kiraEkstreAktarma = new KiraEkstreAktarma();
                kiraEkstreAktarma = new Model.Services.TBYS.KiraEkstreAktarmaService(LoggingContext).GetById(KiraEkstreAktarmaIdQS.ConvertToInt());

                TabloOlustur(kiraEkstreAktarma);
                ToplamlariDuzenle(kiraEkstreAktarma == null || kiraEkstreAktarma.AktarildiMi);
            }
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
                TbysWebPartLog.WriteError(LoggingContext, "TBYS.OdemeAyristirmaWP.RedirectToPage", ex);
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.OdemeAyristirmaWP.RedirectToPage", ex);
            }
        }
        [Serializable]
        private class OdemeListItem
        {
            private string _guid=Guid.NewGuid().ToString();
            public string GuId {
                get
                {
                    return _guid;
                }

                set
                {
                    _guid = value;
                }
            }
            public int KiraEkstreAktarmaId { get; set; }
            public int OdemeSebebiId { get; set; }
            public string OdemeSebebi { get; set; }
            public int KiraciId { get; set; }
            public int KiraSozlesmeId { get; set; }
            public string Kiraci { get; set; }
            public string OdemeTarihi { get; set; }
            public string OdemeSaati { get; set; }
            public decimal Tutar { get; set; }
            public string DovizCinsi { get; set; }
            public int OdemeId { get; set; }
            public string Aciklama { get; set; }
            public string Duzenle { get; set; }
            public string Sil { get; set; }

        }
        protected void KiraEkstreAktarmaBtn_Click(object sender, EventArgs e)
        {
            RedirectToPage(ProjeConstants.PAGE_KIRAEKSTRE_LIST+ "?SecilenId=" + KiraEkstreAktarmaIdQS);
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
                TbysWebPartLog.WriteError(LoggingContext, "TBYS.OdemeAyristirmaWP.CloseBtn_Click", ex);
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.OdemeAyristirmaWP.CloseBtn_Click", ex);
            }
        }       
    }
}
