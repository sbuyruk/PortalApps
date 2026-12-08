using DocumentFormat.OpenXml.Spreadsheet;
using Model.Ortak;
using Model.Services.TBYS;
using Model.TBYS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Web.Script.Serialization;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Utility.HelperClasses;
using Utility.ProjeGlobal;
using Utility.Logging;
using TBYS_WebParts.Logging;

namespace TBYS_WebParts.BagisciBagislariWP
{
    [ToolboxItemAttribute(false)]
    public partial class BagisciBagislariWP : WebPart
    {
        private PortalLogContext LoggingContext
        {
            get
            {
                return PortalLogContext.FromCurrentRequest("TBYS", "BagisciBagislariWP")
                    .WithEntity("TasinmazBagisci", BagisciIdQS.ConvertToInt());
            }
        }
        private void ReportError(string operation, Exception error)
        {
            TbysWebPartLog.ReportError(LoggingContext, "TBYS.BagisciBagislariWP." + operation, error);
        }
        // Uncomment the following SecurityPermission attribute only when doing Performance Profiling on a farm solution
        // using the Instrumentation method, and then remove the SecurityPermission attribute when the code is ready
        // for production. Because the SecurityPermission attribute bypasses the security check for callers of
        // your constructor, it's not recommended for production purposes.
        // [System.Security.Permissions.SecurityPermission(System.Security.Permissions.SecurityAction.Assert, UnmanagedCode = true)]
        public BagisciBagislariWP()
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
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.BagisciBagislariWP.Page_Load", error);
            }
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            InitializeControl();
            this.ChromeType = PartChromeType.None;
        }
        private IFormatProvider culturInfo = new CultureInfo(ProjeConstants.CULTUREINFO, true);
        private string BagisciIdQS
        {
            get
            {

                if (ViewState["BagisciId"] == null)
                {
                    if (Page.Request.QueryString["BagisciId"] != null)
                    {
                        ViewState["BagisciId"] = Page.Request.QueryString["BagisciId"];
                    }
                    else
                    {
                        ViewState["BagisciId"] = string.Empty;
                    }
                }
                return ViewState["BagisciId"].ToString();
            }

            set
            {
                ViewState["BagisciId"] = value;
            }
        }
        private string BagisIdQS
        {
            get
            {

                if (ViewState["BagisId"] == null)
                {
                    if (Page.Request.QueryString["BagisId"] != null)
                    {
                        ViewState["BagisId"] = Page.Request.QueryString["BagisId"];
                    }
                    else
                    {
                        ViewState["BagisId"] = string.Empty;
                    }
                }
                return ViewState["BagisId"].ToString();
            }

            set
            {
                ViewState["BagisId"] = value;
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
        private string MesajQS
        {
            get
            {

                if (ViewState["Mesaj"] == null)
                {
                    if (Page.Request.QueryString["Mesaj"] != null)
                    {
                        ViewState["Mesaj"] = Page.Request.QueryString["Mesaj"];
                    }
                    else
                    {
                        ViewState["Mesaj"] = string.Empty;
                    }
                }
                return ViewState["Mesaj"].ToString();
            }

            set
            {
                ViewState["Mesaj"] = value;
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(MesajQS))
                {
                    Messages.Success("Taşınmaz Eklendi", 2000);
                    MesajQS = string.Empty;
                }
                TasinmazBagisci bagisci = new TasinmazBagisci();
                bagisci = new Model.Services.TBYS.TasinmazBagisciService(LoggingContext).GetById(BagisciIdQS.ConvertToInt());
                if (bagisci != null)
                {
                    BagisciTasinmazlarTablosunuDoldur(bagisci);
                }
                else
                {
                    Messages.Error("Bağışçı bulunamadı");
                }

            }
            catch (Exception exception)
            {
                if (exception is System.Threading.ThreadAbortException) throw;
                TbysWebPartLog.WriteError(LoggingContext, "TBYS.BagisciBagislariWP.Page_Load", exception);
                ReportError("Bagis.Tasinmaz", exception);
            }

        }
        private void BagisTasinmazLarTableHeaders()
        {
            UtilityHelper.SetTableHeaders(BagisTasinmazLarTable, new[]
            {
                "Sıra No", "İl-İlçe", "Adres", "Mülkiyet Şekli", "Cinsi", "Kullanım Şekli", "Kira Durumu",
                "Bağış Tarihi", "Emlak Beyan Değeri", "Tahmini Rayiç Değeri", "Yaklaşık Piyasa Değeri", "Sil"
            });
        }
        private void BagisciTasinmazlarTablosunuDoldur(TasinmazBagisci bagisci)
        {
            TitleLbl.Text = bagisci.Adi + " " + bagisci.Soyadi + " Tarafından Yapılan Bağışlar";

            DataTable dataTable = new BagisService(LoggingContext).GetSatisVsDahilTasinmazByBagisciId(bagisci.Id);
            if (dataTable != null)
            {
                BagisTasinmazLarTableHeaders();
                foreach (DataRow dataRow in dataTable.Rows)
                {
                    string bagisIdStr = dataRow["BagisId"].ToString();
                    string tasinmazIdStr = dataRow["TasinmazId"].ToString();
                    string sira = dataRow["Sirano"].ToString();
                    bool envanterdenCikmis = dataRow["EnvanterdeMi"].ConvertToInt() == 0;
                    string satirCssClass = envanterdenCikmis ? "text-body-secondary" : string.Empty;
                    string kiraDurumu = envanterdenCikmis ? dataRow["EnvanterdenCikmaSebebi"].ToString() : dataRow["KiraDurumu"].ToString();
                    TableRow row = new TableRow { CssClass = satirCssClass };
                    string[] degerler =
                    {
                        sira,
                        dataRow["IlVeIlce"].ToString(),
                        dataRow["Adres"].ToString(),
                        dataRow["MulkiyetSekli"].ToString(),
                        dataRow["Cinsi"].ToString(),
                        dataRow["KullanimSekli"].ToString(),
                        kiraDurumu,
                        dataRow["BagisTarihi"].ConvertToDatetimeEmptyIfNull(),
                        dataRow["EmlakBeyanDegeri"].ReturnZeroIfNull().ConvertToDecimal().ToString("N", culturInfo),
                        dataRow["TahminiRayicDegeri"].ReturnZeroIfNull().ConvertToDecimal().ToString("N", culturInfo),
                        dataRow["YaklasikPiyasaDegeri"].ReturnZeroIfNull().ConvertToDecimal().ToString("N", culturInfo)
                    };
                    foreach (string deger in degerler)
                    {
                        row.Cells.Add(new TableCell { Text = System.Web.HttpUtility.HtmlEncode(deger), CssClass = satirCssClass });
                    }

                    TableCell CikarCell = new TableCell();
                    LinkButton CikarBtn = new LinkButton();
                    CikarBtn.Text = "Çıkar";
                    CikarBtn.CssClass = "btn btn-outline-danger btn-sm";

                    CikarBtn.ID = "CikarBtn" + sira;
                    TableUpdatePanel.ContentTemplateContainer.Controls.Add(CikarBtn);
                    CikarBtn.Click += delegate
                    {
                        CikarLbl.Text = "Lütfen Dikkat: Taşınmaz Bağışlardan Çıkarılacak";
                        CikarMesajiLbl.Text = "Seçilen Taşınmazı Bağışlardan Çıkarmak İstediğinizden Emin misiniz?";
                        //TasinmazIdLbl.Text = tasinmazIdStr;
                        Tasinmaz tasinmaz = new Tasinmaz();
                        tasinmaz = new TasinmazService(LoggingContext).Select(tasinmazIdStr.ConvertToInt());
                        TasinmazAdresLbl.Text = tasinmaz.Adres + " " + tasinmaz.Ilcesi + "/" + tasinmaz.Ili +"</br>";

                        BagisIdQS = bagisIdStr;
                        CikarNowBtn.Visible = true;
                        var openPopup = "OpenModalOnay();";
                        UtilityHelper.ScriptCalistir(openPopup);

                    };
                    CikarCell.Controls.Add(CikarBtn);
                    row.Controls.Add(CikarCell);

                    BagisTasinmazLarTable.Controls.Add(row);

                }
            }
        }
        private bool BagisSil(Bagis bagis)
        {
            return bagis != null && new Model.Services.TBYS.BagisService(LoggingContext).Delete(bagis);
        }
        private void RedirectToPage(string pageUrl, PortalLogContext context = null)
        {
            try
            {
                string currentUrl = System.Web.HttpContext.Current.Request.Url.ToString();
                int index = currentUrl.LastIndexOf("?") < 0 ? currentUrl.Length : currentUrl.LastIndexOf("?");

                string rawUrl = currentUrl.Substring(0, index);
                string newUrl = rawUrl.Substring(0, rawUrl.LastIndexOf("/")) + "/" + pageUrl;
                Page.Response.Redirect(newUrl);
            }
            catch (Exception ex)
            {
                if (ex is System.Threading.ThreadAbortException) throw;
                TbysWebPartLog.WriteError(context ?? LoggingContext, "TBYS.BagisciBagislariWP.RedirectToPage", ex);
                TbysWebPartLog.ReportError(context ?? LoggingContext, "TBYS.BagisciBagislariWP.RedirectToPage", ex);
            }
        }
        protected void CikarNowBtn_Click(object sender, EventArgs e)
        {
            PortalLogContext context = LoggingContext;
            int donationId = BagisIdQS.ConvertToInt();
            if (donationId > 0) context = context.WithEntity("Bagis", donationId);
            try
            {
                Bagis bagis = new Model.Services.TBYS.BagisService(LoggingContext).GetById(BagisIdQS.ConvertToInt());
                if (bagis == null || bagis.BagisciId != BagisciIdQS.ConvertToInt())
                {
                    Messages.Error("Bağış ilişkisi değişmiş veya bulunamıyor. Sayfayı yenileyip tekrar deneyiniz.");
                    return;
                }
                if (!BagisSil(bagis))
                {
                    Messages.Error("Bağış ilişkisi çıkarılamadı. Sayfayı yenileyip tekrar deneyiniz.");
                    return;
                }
                TasinmazBagisci donor = new Model.Services.TBYS.TasinmazBagisciService(LoggingContext).GetById(BagisciIdQS.ConvertToInt());
                if (donor != null) BagisciTasinmazlarTablosunuDoldur(donor);
                UtilityHelper.ScriptCalistir("CloseModal();");
                Messages.Success("Bağışlardan çıkarıldı.", 2000);
            }
            catch (System.Threading.ThreadAbortException) { throw; }
            catch (Exception error)
            {
                UtilityHelper.ScriptCalistir("CloseModal();");
                TbysWebPartLog.ReportError(context, "TBYS.BagisciBagislariWP.CikarNowBtn_Click", error);
            }
        }
        protected void BackBtn_Click(object sender, EventArgs e)
        {

            string currentUrl = System.Web.HttpContext.Current.Request.Url.ToString();
            string newUrl = currentUrl.Substring(0, currentUrl.LastIndexOf("/"));
            newUrl += "/" + ProjeConstants.PAGE_TASINMAZBAGISCI_GIRIS + "?DestinationApp=TBD&BagisciId=" + BagisciIdQS;
            Page.Response.Redirect(newUrl, true);
        }
        protected void CloseBtn_Click(object sender, EventArgs e)
        {
            string currentUrl = System.Web.HttpContext.Current.Request.Url.ToString();
            string newUrl = currentUrl.Substring(0, currentUrl.LastIndexOf("/")) + "/" + ProjeConstants.PAGE_HOME;
            Page.Response.Redirect(newUrl);
        }
        protected void TasinmazEkleBtn_Click(object sender, EventArgs e)
        {
            //popup olarak Tasinmaz Listesini Aç
            TabloModalOlustur();
            UtilityHelper.ScriptCalistir("OpenModal();");
        }
        private void TabloModalOlustur()
        {
            var jsonData = TabloModalJson(); //veri çekilip json a çeviriliyor
            var jsString = CreateModalDataTable(jsonData); //javascript kodu hazirlaniyor.
            UtilityHelper.ScriptCalistir(jsString);
        }
        private string TabloModalJson()
        {
            string jSon = string.Empty;

            try
            {
                List<TasinmazListItem> list = GetModalDataList();
                var serializer = new JavaScriptSerializer();
                jSon = serializer.Serialize(list);
            }
            catch (Exception exception)
            {
                if (exception is System.Threading.ThreadAbortException) throw;
                TbysWebPartLog.WriteError(LoggingContext, "TBYS.BagisciBagislariWP.TabloModalJson", exception);
                ReportError("Unhandled", exception);
            }
            return jSon;
        }
        private string CreateModalDataTable(string jsonData)
        {
            string tableString = @"
            if ( $.fn.DataTable.isDataTable('#CustomModalDataTable') ) {
              $('#CustomModalDataTable').DataTable().destroy();
            }
            $('#CustomModalDataTable tbody').empty();

            jQuery('#CustomModalDataTable').DataTable({
            data: " + jsonData + @",
            columns: [
                { data: 'SiraNo', 'width': '10%' },
                { data: 'MulkiyetSekli'},
                { data: 'KullanimSekli' },
                { data: 'Ili' },
                { data: 'Ilcesi' },
                { data: 'Adres' },
                { data: 'Sec' },
            ],
            'order': [[3, 'asc']],
            'language': {
                'url': '" + UtilityHelper.TurkishTxtURLGetir() + @"',
            },
            responsive: true,
            dom: 'fpirt',
            createdRow: function (row, data, dataIndex) {
                if (data.EnvanterdeMi === 0) {
                    $(row).addClass('text-secondary');
                    $('td', row).addClass('text-secondary');
                }
            },

            });
            ";

            return tableString;
        }
        protected void TasinmazEkleNowBtnBtn_Click(object sender, EventArgs e)
        {
            PortalLogContext context = LoggingContext;
            try
            {
                Bagis bagis = new BagisService(LoggingContext).AssignToProperty(
                    paramTasinmazIdLbl.Value.ConvertToInt(), BagisciIdQS.ConvertToInt());
                if (bagis != null && bagis.Id > 0) context = context.WithEntity("Bagis", bagis.Id);
                Messages.Success("Bağış kaydedildi.", 2000);
                RedirectToPage(ProjeConstants.PAGE_TASINMAZBAGISCI_BAGISLARI + "?Mesaj=true&DestinationApp=TBD&BagisciId=" + bagis.BagisciId, context);
            }
            catch (System.Threading.ThreadAbortException) { throw; }
            catch (Exception error)
            {
                TbysWebPartLog.ReportError(context, "TBYS.BagisciBagislariWP.TasinmazEkleNowBtnBtn_Click", error);
            }
        }
        private List<TasinmazListItem> GetModalDataList()
        {
            Tasinmaz tasinmazDao = new Tasinmaz();
            DataTable dataTableModal = new TasinmazService(LoggingContext).SelectBagiscisiOlmayanTasinmazlarByBagsciIdReturnDT();

            int SiraNo = 1;
            List<TasinmazListItem> list = new List<TasinmazListItem>();
            if (dataTableModal != null)
            {
                foreach (DataRow row in dataTableModal.Rows)
                {

                    int tasinmazId = row["TasinmazId"].ConvertToInt();
                    string mulkiyetSekli = row["MulkiyetSekli"].ReturnEmptyIfNull().ToString();
                    string kullanimSekli= row["KullanimSekli"].ReturnEmptyIfNull().ToString();
                    string ili = row["Ili"].ReturnEmptyIfNull().ToString();
                    string ilcesi = row["Ilcesi"].ReturnEmptyIfNull().ToString();
                    string adres = row["Adres"].ReturnEmptyIfNull().ToString();
                    int envanterdeMi = row["EnvanterdeMi"].ReturnZeroIfNull().ConvertToInt();
                    TasinmazListItem tasinmazItem = new TasinmazListItem();
                    tasinmazItem.SiraNo = SiraNo++.ToString();
                    tasinmazItem.TasinmazId = tasinmazId.ToString();
                    tasinmazItem.MulkiyetSekli = mulkiyetSekli;
                    tasinmazItem.KullanimSekli = kullanimSekli;
                    tasinmazItem.Ili = ili;
                    tasinmazItem.Ilcesi = ilcesi;
                    tasinmazItem.Adres = adres;
                    tasinmazItem.EnvanterdeMi = envanterdeMi;
                    tasinmazItem.Sec = "<a href='#' class='btn btn-outline-primary' onclick=CallButtonClick("+ BagisciIdQS + ","+ tasinmazId + ");>Ekle</a>";
                    list.Add(tasinmazItem);

                }
            }
            return list;
        }
        private class TasinmazListItem
        {
            public string SiraNo { get; set; }
            public string TasinmazId { get; set; }
            public string MulkiyetSekli { get; set; }
            public string KullanimSekli { get; set; }
            public string Ili { get; set; }
            public string Ilcesi { get; set; }
            public string Adres { get; set; }
            public string Sec { get; set; }
            public int EnvanterdeMi { get; set; }
        }
    }
}
