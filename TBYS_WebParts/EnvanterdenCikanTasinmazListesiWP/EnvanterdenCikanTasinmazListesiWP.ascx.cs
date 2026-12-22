using Model.Ortak;
using Model.Services.TBYS;
using Model.TBYS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Utility.HelperClasses;
using Utility.Logging;
using TBYS_WebParts.Logging;
using Utility.ProjeGlobal;


namespace TBYS_WebParts.EnvanterdenCikanTasinmazListesiWP
{
    [ToolboxItemAttribute(false)]
    public partial class EnvanterdenCikanTasinmazListesiWP : WebPart
    {
        private PortalLogContext LoggingContext
        {
            get
            {
                return PortalLogContext.FromCurrentRequest("TBYS", "EnvanterdenCikanTasinmazListesiWP");
            }
        }

        // Uncomment the following SecurityPermission attribute only when doing Performance Profiling on a farm solution
        // using the Instrumentation method, and then remove the SecurityPermission attribute when the code is ready
        // for production. Because the SecurityPermission attribute bypasses the security check for callers of
        // your constructor, it's not recommended for production purposes.
        // [System.Security.Permissions.SecurityPermission(System.Security.Permissions.SecurityAction.Assert, UnmanagedCode = true)]
        public EnvanterdenCikanTasinmazListesiWP()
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
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.EnvanterdenCikanTasinmazListesiWP.Page_Load", error);
            }
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            InitializeControl();
            this.ChromeType = PartChromeType.None;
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
                        ViewState["SecilenId"] = "0";
                    }
                }
                return ViewState["SecilenId"].ToString();
            }

            set
            {
                ViewState["SecilenId"] = value;
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    TabloOlustur();
                }
            }
            catch (Exception ex)
            {
                if (ex is System.Threading.ThreadAbortException) throw;
                TbysWebPartLog.WriteError(LoggingContext, "TBYS.EnvanterdenCikanTasinmazListesiWP.Page_Load", ex);
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.EnvanterdenCikanTasinmazListesiWP.Page_Load", ex);
            }
        }
        private void TabloOlustur()
        {
            var jsonData = TabloJson(); //veri çekilip json a çeviriliyor
            var jsString = CreateDataTable(jsonData); //javascript kodu hazirlaniyor.
            UtilityHelper.ScriptCalistir(jsString);
        }
        private string TabloJson()
        {
            string jSon = string.Empty;

            try
            {
                List<EnvanterdenCikanListesiListItem> list = GetDataList();


                var serializer = new JavaScriptSerializer();
                serializer.MaxJsonLength = Int32.MaxValue;
                jSon = serializer.Serialize(list);
            }
            catch (Exception exception)
            {
                if (exception is System.Threading.ThreadAbortException) throw;
                TbysWebPartLog.WriteError(LoggingContext, "TBYS.EnvanterdenCikanTasinmazListesiWP.TabloJson", exception);
                ExceptionHelper exceptionHelper = new ExceptionHelper();
                exceptionHelper.Exceptions.Add(exception);
                TbysWebPartLog.ReportErrors(LoggingContext, "TBYS.EnvanterdenCikanTasinmazListesiWP.TabloJson", exceptionHelper.Exceptions);
            }
            return jSon;
        }
        private List<EnvanterdenCikanListesiListItem> GetDataList()
        {
            DataTable dataTable = GetDataTable();

            List<EnvanterdenCikanListesiListItem> list = new List<EnvanterdenCikanListesiListItem>();
            if (dataTable == null || dataTable.Rows.Count == 0) return list;
            var links = new TasinmazService(LoggingContext).GetOutOfInventoryReplacementLinks();
            var targetsBySource = (links?.Rows.Cast<DataRow>() ?? Enumerable.Empty<DataRow>())
                .ToLookup(link => Convert.ToInt32(link["KaynakTasinmazId"]), HedefKartBaglantisi);

            foreach (DataRow row in dataTable.Rows)
            {
                string tasinmazId = row["TasinmazId"].ReturnZeroIfNull().ToString();
                string kullanimSekli = row["KullanimSekli"].ToString();
                string envanterdenCikmaSebebi = row["EnvanterdenCikmaSebebi"].ToString();
                string envanterdenCikmaYili = row["EnvanterdenCikmaYili"].ToString();
                string aciklama = row["Aciklama"].ToString();


                EnvanterdenCikanListesiListItem envanterdenCikanListesiListItem = new EnvanterdenCikanListesiListItem();
                envanterdenCikanListesiListItem.TasinmazId = tasinmazId;
                envanterdenCikanListesiListItem.Bolge = row["SorumluBolge"].ToString();
                envanterdenCikanListesiListItem.Bagisci = row["Bagisci"].ToString();
                envanterdenCikanListesiListItem.KullanimSekli = kullanimSekli;
                envanterdenCikanListesiListItem.EnvanterdenCikmaSebebi = envanterdenCikmaSebebi;
                envanterdenCikanListesiListItem.EnvanterdenCikmaYili = envanterdenCikmaYili;
                envanterdenCikanListesiListItem.BagisYili = row["BagisYili"].ToString();
                envanterdenCikanListesiListItem.BagisTarihi = row["BagisTarihi"].ConvertToDatetimeEmptyIfNull();
                envanterdenCikanListesiListItem.Adres = row["Adres"].ToString();
                envanterdenCikanListesiListItem.Il = row["Ili"].ToString();
                envanterdenCikanListesiListItem.Ilce = row["Ilcesi"].ToString();
                envanterdenCikanListesiListItem.Aciklama = aciklama;


                envanterdenCikanListesiListItem.Tasinmaz = "<a target='_blank' href=" + ProjeConstants.PAGE_TASINMAZ_GIRIS + "?EnvanterdeMi=0&DestinationApp=TD&SenderApp=STL&TasinmazId=" + tasinmazId + " class='btn btn-outline-info'>Taşınmaz</a>";
                string hedefler = string.Join(", ", targetsBySource[Convert.ToInt32(row["TasinmazId"])]);
                envanterdenCikanListesiListItem.HedefTasinmazlar = hedefler.Length == 0 ? "—" : hedefler;
                envanterdenCikanListesiListItem.Duzenle = "<a href=" + ProjeConstants.PAGE_TASINMAZ_ENVANTERDEN_CIKARMA + "?EnvanterdeMi=0&DestinationApp=ECD&SenderApp=STL&TasinmazId=" + tasinmazId + " class='btn btn-outline-primary'>Düzenle</a>";
                list.Add(envanterdenCikanListesiListItem);
            }
            return list;
        }

        private static string HedefKartBaglantisi(DataRow link)
        {
            int id = Convert.ToInt32(link["HedefTasinmazId"]);
            int durum = Convert.ToInt32(link["EnvanterdeMi"]);
            string url = ProjeConstants.PAGE_TASINMAZ_GIRIS + "?DestinationApp=TD&amp;SenderApp=STL&amp;TasinmazId=" + id + "&amp;EnvanterdeMi=" + durum;
            return "<a href='" + url + "' target='_blank' rel='noopener'>Taşınmaz #" + id + "</a>";
        }

        private DataTable GetDataTable()
        {
            Tasinmaz tasinmaz = new Tasinmaz();
            DataTable dataTable = new TasinmazService(LoggingContext).SelectAllEnvanterdenCikanReturnDataTable();
            return dataTable;
        }
        private string CreateDataTable(string jsonData)
        {
           
            string tableString = @"
            jQuery(document).ready(function () {

                    jQuery('#CustomDataTable').DataTable({
            'initComplete': function (settings, json) {//tablo yüklendiginde
                var api = this.api();
                var row = api.row(function (idx, data, node) { //secilen satira gider
                    return data['TasinmazId'] == " + SecilenIdQS + @";
                });
                if (row.length > 0) {
                    row.select()
                        .show()
                        .draw(false);
                }
            },

             data: " + jsonData + @",
            columns: [
                { data: 'TasinmazId' },
                { data: 'Bolge', render: jQuery.fn.dataTable.render.text() },
                { data: 'Bagisci' },
                { data: 'KullanimSekli' },
                { data: 'EnvanterdenCikmaSebebi' },
                { data: 'EnvanterdenCikmaYili' },
                { data: 'BagisYili' },
                { data: 'BagisTarihi', type: 'string', render: function (data, type) {
                    return type === 'sort' ? data.split('.').reverse().join('') : data;
                } },
                { data: 'Adres', width: '20%', render: jQuery.fn.dataTable.render.text() },
                { data: 'Il', render: jQuery.fn.dataTable.render.text() },
                { data: 'Ilce', render: jQuery.fn.dataTable.render.text() },
                { data: 'Aciklama' , 'width':'20%'},
                { data: 'Tasinmaz' },
                { data: 'HedefTasinmazlar' },
                { data: 'Duzenle' },
            ],
            'order': [[3, 'desc']], // Kullanım şekli
            'language': {
                'url': '" + UtilityHelper.TurkishTxtURLGetir() + @"',
                'decimal': ',',
                'thousands': '.'
            },
            responsive: true,
            dom: 'Bfrtip',
            buttons:
            [
                {
            extend: 'print',
                    exportOptions:
                {
                columns: ':visible'
                    }
            },
                {
            extend: 'excel',
                    exportOptions:
                {
                columns: ':visible'
                    }
            },
                {
            extend: 'pdf',
                    exportOptions:
                {
                columns: ':visible'
                    }
            },
                {
            extend: 'copy',
                    exportOptions:
                {
                columns: ':visible'
                    }
            },
                , 'pageLength', 'colvis'
            ]
        });
        });
        ";
            return tableString;
        }
        protected void ExcelBtn_Click(object sender, EventArgs e)
        {
            try
            {
                ExportToExcel();
            }
            catch (Exception ex)
            {
                if (ex is System.Threading.ThreadAbortException) throw;
                TbysWebPartLog.WriteError(LoggingContext, "TBYS.EnvanterdenCikanTasinmazListesiWP.ExcelBtn_Click", ex);
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.EnvanterdenCikanTasinmazListesiWP.ExcelBtn_Click", ex);
            }
        }
        protected void ExportToExcel()
        {
            GridView GridView1 = new GridView
            {
                AllowPaging = false,

                DataSource = GetDataTable()
            };
            GridView1.DataBind();

            Page.Response.Clear();
            Page.Response.Buffer = true;
            Page.Response.AddHeader("content-disposition",
             "attachment;filename=EnvanterdenCikanTasinmazListesi" + DateTime.Now.Day.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Year.ToString() + ".xls");
            Page.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1254");
            Page.Response.Charset = "windows-1254";//ISO-8859-9
            Page.Response.ContentType = "application/vnd.ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);

            for (int i = 0; i < GridView1.Rows.Count; i++)
            {
                //Apply text style to each Row
                GridView1.Rows[i].Attributes.Add("class", "textmode");
            }
            GridView1.RenderControl(hw);

            //style to format numbers to string
            string style = @"<style> .textmode { mso-number-format:\@; } </style>";
            Page.Response.Write(style);
            Page.Response.Output.Write(sw.ToString());
            Page.Response.Flush();
            Page.Response.End();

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
                TbysWebPartLog.WriteError(LoggingContext, "TBYS.EnvanterdenCikanTasinmazListesiWP.CloseBtn_Click", ex);
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.EnvanterdenCikanTasinmazListesiWP.CloseBtn_Click", ex);
            }
        }
        private class EnvanterdenCikanListesiListItem
        {
            public string TasinmazId { get; set; }
            public string Bolge { get; set; }
            public string Bagisci { get; set; }
            public string KullanimSekli { get; set; }
            public string EnvanterdenCikmaSebebi { get; set; }
            public string BagisYili { get; set; }
            public string EnvanterdenCikmaYili { get; set; }
            public string BagisTarihi { get; set; }
            public string Adres { get; set; }
            public string Il { get; set; }
            public string Ilce { get; set; }
            public string Aciklama { get; set; }
            public string Tasinmaz { get; set; }
            public string HedefTasinmazlar { get; set; }
            public string Duzenle { get; set; }

        }
    }
}
