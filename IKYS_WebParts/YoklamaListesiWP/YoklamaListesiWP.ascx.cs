using Model.IKYS;
using Model.Ortak;
using Model.Services.IKYS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Web.Script.Serialization;
using System.Web.UI.WebControls.WebParts;
using Utility.HelperClasses;
using Utility.ProjeGlobal;
using Utility.Logging;

namespace IKYS_WebParts.YoklamaListesiWP
{
    [ToolboxItemAttribute(false)]
    public partial class YoklamaListesiWP : WebPart
    {
        private Personel oturumPersoneli;
        private PortalLogContext LoggingContext { get { return PortalLogContext.FromCurrentRequest("IKYS", "YoklamaListesiWP"); } }
        private void ReportError(string operation, Exception error)
        {
            PortalLogContext context = LoggingContext;
            if (error is System.Threading.ThreadAbortException) return;
            PortalTechnicalLog.WriteError(context, operation, error);
            Messages.Error("İşlem tamamlanamadı. Lütfen tekrar deneyin. Başvuru kodu: " + context.OperationId.ToString("N"));
        }
        // Uncomment the following SecurityPermission attribute only when doing Performance Profiling on a farm solution
        // using the Instrumentation method, and then remove the SecurityPermission attribute when the code is ready
        // for production. Because the SecurityPermission attribute bypasses the security check for callers of
        // your constructor, it's not recommended for production purposes.
        // [System.Security.Permissions.SecurityPermission(System.Security.Permissions.SecurityAction.Assert, UnmanagedCode = true)]
        public YoklamaListesiWP()
        {
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            InitializeControl();
            this.ChromeType = PartChromeType.None;
        }
        private string PersonelIdQS
        {
            get
            {

                if (ViewState["PersonelId"] == null)
                {
                    if (Page.Request.QueryString["PersonelId"] != null)
                    {
                        ViewState["PersonelId"] = Page.Request.QueryString["PersonelId"];
                    }
                    else
                    {
                        ViewState["PersonelId"] = string.Empty;
                    }
                }
                return ViewState["PersonelId"].ToString();
            }

            set
            {
                ViewState["PersonelId"] = value;
            }
        }
        private string SecilenIdQS
        {
            get
            {

                if (ViewState["SecilenId"] == null)
                {
                    if (Page.Request.QueryString["SecilenId"] != null)
                    {
                        ViewState["SecilenId"] = Page.Request.QueryString["SecilenId"];
                    }
                    else
                    {
                        ViewState["SecilenId"] = string.Empty;
                    }
                }
                return ViewState["SecilenId"].ToString();
            }

            set
            {
                ViewState["SecilenId"] = value;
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
        private string AuthQS
        {
            get
            {

                if (ViewState["Auth"] == null || string.IsNullOrEmpty(ViewState["Auth"].ToString()))
                {
                    if (Page.Request.QueryString["Auth"] != null)
                    {
                        ViewState["Auth"] = Page.Request.QueryString["Auth"];
                    }
                    else
                    {
                        ViewState["Auth"] = string.Empty;
                    }
                }
                return ViewState["Auth"].ToString();
            }

            set
            {
                ViewState["Auth"] = value;
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                if (!Page.IsPostBack)
                {
                    new YoklamaService().TryRecordWebPartOpened(LoggingContext);
                    oturumPersoneli = IKYSOrtak.PersonelGetir(CurrentUserName, LoggingContext);
                    if (AuthQS.Equals("IKYS"))
                    {
                        TabloOlustur(ProjeConstants.HEPSI_INT);
                    }

                    else
                    {
                        Personel personel = string.IsNullOrEmpty(PersonelIdQS)
                            ? oturumPersoneli
                            : new PersonelService().GetById(PersonelIdQS.ConvertToInt(), LoggingContext);
                        if (personel != null)
                        {
                            TabloOlustur(personel.Id);
                        }

                    }

                }
            }
            catch (Exception ex)
            {
                ReportError("Unhandled", ex);
            }
        }
        private void TabloOlustur(int personelId)
        {
            var jsonData = TabloJson(personelId); //veri çekilip json a çeviriliyor
            var jsString = CreateDataTable(jsonData); //javascript kodu hazirlaniyor.
            UtilityHelper.ScriptCalistir(jsString);
        }

        private string TabloJson(int personelId)
        {
            string jSon = string.Empty;


            try
            {
                List<YoklamaListItem> list = GetDataList(personelId);
                var serializer = new JavaScriptSerializer();
                serializer.MaxJsonLength = Int32.MaxValue;
                jSon = serializer.Serialize(list);
            }
            catch (Exception exception)
            {
                ReportError("Unhandled", exception);
            }
            return jSon;
        }
        private List<YoklamaListItem> GetDataList(int personelId)
        {

            DataTable dataTable = GetDataTable(personelId);

            List<YoklamaListItem> list = new List<YoklamaListItem>();
            IFormatProvider culturInfo = new CultureInfo(ProjeConstants.CULTUREINFO, true);


            foreach (DataRow row in dataTable.Rows)
            {
                int yoklamaId = row["YoklamaId"].ConvertToInt();
                int buPersonelId = row["PersonelId"].ConvertToInt();
                string adiSoyadi = row["AdiSoyadi"].ToString();
                string bulunmamaSebebi = row["BulunmamaSebebi"].ToString();
                string baslangicTarihi = row["BaslangicTarihi"].ConvertToDatetime().ToString("dd.MM.yyyy HH:mm");
                string bitisTarihi = row["BitisTarihi"].ConvertToDatetime().ToString("dd.MM.yyyy HH:mm");
                string aciklama = row["Aciklama"].ToString();


                YoklamaListItem yoklamaListItem = new YoklamaListItem();
                yoklamaListItem.YoklamaId = yoklamaId.ToString();
                yoklamaListItem.AdiSoyadi = adiSoyadi;
                yoklamaListItem.BulunmamaSebebi = bulunmamaSebebi;
                yoklamaListItem.BaslangicTarihi = baslangicTarihi;
                yoklamaListItem.BitisTarihi = bitisTarihi;
                yoklamaListItem.Aciklama = aciklama;
                yoklamaListItem.Secildi = SecilenIdQS.Equals(yoklamaListItem.YoklamaId);


                if (AuthQS.Equals("IKYS"))
                {
                    yoklamaListItem.Duzenle = "<a href=" + ProjeConstants.PAGE_YOKLAMA_GIRIS +
                        "?Auth=IKYS&DestinationApp=YokD&YoklamaId=" + yoklamaId +
                        "&PersonelId=" + buPersonelId + " class='btn btn-outline-primary'>Düzenle</a>";
                }

                if (oturumPersoneli != null && buPersonelId == oturumPersoneli.Id &&
                    string.Equals(bulunmamaSebebi, "Görevli", StringComparison.OrdinalIgnoreCase) &&
                    (string.Equals(aciklama.Trim(), ProjeConstants.BULUNMAMASEBEBI_GOREVLI_UZAKTANCALISMA, StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(aciklama.Trim(), "Uzaktan Çalisma", StringComparison.OrdinalIgnoreCase)))
                {
                    yoklamaListItem.Rapor = "<a class='btn btn-outline-success' href='" + ProjeConstants.RAPOR_SEHIRICIGOREVFORMU_URL +
                        "?YoklamaId=" + yoklamaId + "'>Rapor Al</a>";
                }

                list.Add(yoklamaListItem);
            }
            return list;
        }
        private class YoklamaListItem
        {
            public string YoklamaId { get; set; }
            public string PersonelId { get; set; }
            public string AdiSoyadi { get; set; }
            public string BulunmamaSebebi { get; set; }
            public string BaslangicTarihi { get; set; }
            public string BitisTarihi { get; set; }
            public string Aciklama { get; set; }
            public string Duzenle { get; set; }
            public string Rapor { get; set; }
            public bool Secildi { get; set; }
        }
        private DataTable GetDataTable(int personelId)
        {
            Yoklama yoklama = new Yoklama();
            DataTable dataTable = new YoklamaService().GetAllByPersonelId(personelId, LoggingContext);
            return dataTable;
        }
        private string CreateDataTable(string jsonData)
        {
            string tableString = @"
                if ( jQuery.fn.DataTable.isDataTable('#CustomDataTable') ) {
                    jQuery('#CustomDataTable').DataTable().destroy();
                }
                jQuery('#CustomDataTable tbody').empty();

                jQuery.fn.dataTable.moment('DD.MM.YYYY HH:mm');//sort date
                jQuery('#CustomDataTable').DataTable({
                    'initComplete': function (settings, json) {//tablo yüklendiginde
                        var api = this.api();
                        var row = api.row(function (idx, data, node) { //secilen toplantiya gider
                        return data['Secildi'] == true;
                        });
                        if (row.length > 0)
                        {
                            row.select()
                                .show()
                                .draw(false);
                        }
                    },
                    data: " + jsonData + @",
                    columns: [
                        { data: 'YoklamaId' },
                        { data: 'AdiSoyadi' },
                        { data: 'BulunmamaSebebi' },
                        { data: 'BaslangicTarihi'},
                        { data: 'BitisTarihi' },
                        { data: 'Aciklama' },
                        { data: 'Duzenle' },
                        { data: 'Rapor', defaultContent: '', orderable: false, searchable: false }

                    ],
                    columnDefs: [
                        { type: 'turkish', targets: [1,2] }
                    ],
                    'order': [[3, 'desc']],//sort date desc
                    'language': {
                    'url': '" + UtilityHelper.TurkishTxtURLGetir() + @"',
                        'decimal': ',',
                        'thousands': '.'
                    },
                    responsive: true,
                    dom: 'frtip',
                });
            ";

            return tableString;
        }

        protected void BackBtn_Click(object sender, EventArgs e)
        {
            string currentUrl = System.Web.HttpContext.Current.Request.Url.ToString();
            string newUrl = currentUrl.Substring(0, currentUrl.LastIndexOf("/")) + "/" + ProjeConstants.PAGE_PERSONEL_LIST;
            Page.Response.Redirect(newUrl);
        }
        protected void CloseBtn_Click(object sender, EventArgs e)
        {
            string currentUrl = System.Web.HttpContext.Current.Request.Url.ToString();
            string newUrl = currentUrl.Substring(0, currentUrl.LastIndexOf("/")) + "/" + ProjeConstants.PAGE_HOME;
            Page.Response.Redirect(newUrl);
        }
    }
}
