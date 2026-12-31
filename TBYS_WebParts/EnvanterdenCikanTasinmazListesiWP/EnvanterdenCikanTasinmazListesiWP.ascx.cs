using Model.Ortak;
using Model.Services.TBYS;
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
            var query = Page.Request.QueryString;
            int selectedId;
            if (!int.TryParse(query["TasinmazId"] ?? query["SecilenId"], out selectedId) || selectedId <= 0)
                selectedId = 0;

            var options = new
            {
                groups = GruplariGetir(),
                selectedId,
                languageUrl = UtilityHelper.TurkishTxtURLGetir(),
                cardUrl = ProjeConstants.PAGE_TASINMAZ_GIRIS,
                editUrl = ProjeConstants.PAGE_TASINMAZ_ENVANTERDEN_CIKARMA
            };
            var serializer = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };
            var json = serializer.Serialize(options).Replace("<", "\\u003c");
            UtilityHelper.ScriptCalistir("jQuery(function () { envanterdenCikanListeyiKur(jQuery, " + json + "); });");
        }

        private DataTable GetDataTable()
        {
            return new TasinmazService(LoggingContext).SelectAllEnvanterdenCikanReturnDataTable();
        }

        private List<List<TasinmazSatiri>> GruplariGetir()
        {
            var groups = new List<List<TasinmazSatiri>>();
            var data = GetDataTable();
            if (data == null || data.Rows.Count == 0) return groups;

            var links = new TasinmazService(LoggingContext).GetOutOfInventoryReplacementLinks();
            var targets = (links?.Rows.Cast<DataRow>() ?? Enumerable.Empty<DataRow>())
                .ToLookup(link => Convert.ToInt32(link["KaynakTasinmazId"]), link => new Hedef
                {
                    Id = Convert.ToInt32(link["HedefTasinmazId"]),
                    EnvanterdeMi = Convert.ToInt32(link["EnvanterdeMi"])
                });

            // The report can have multiple donation rows for one property.
            var items = new Dictionary<int, TasinmazSatiri>();
            foreach (var rows in data.Rows.Cast<DataRow>().GroupBy(row => Convert.ToInt32(row["TasinmazId"])))
            {
                var row = rows.First();
                var donations = rows.Select(r => new
                {
                    Name = r["Bagisci"].ToString(),
                    Date = r["BagisTarihi"].ConvertToDatetimeEmptyIfNull()
                }).Distinct().ToList();
                items.Add(rows.Key, new TasinmazSatiri
                {
                    TasinmazId = rows.Key,
                    Bolge = row["SorumluBolge"].ToString(),
                    Bagisci = string.Join(" / ", donations.Select(d => d.Name)),
                    BagisTarihi = string.Join(" / ", donations.Select(d => d.Date)),
                    BagisYili = row["BagisYili"].ToString(),
                    KullanimSekli = row["KullanimSekli"].ToString(),
                    EnvanterdenCikmaSebebi = row["EnvanterdenCikmaSebebi"].ToString(),
                    EnvanterdenCikmaYili = row["EnvanterdenCikmaYili"].ToString(),
                    Adres = row["Adres"].ToString(),
                    Il = row["Ili"].ToString(),
                    Ilce = row["Ilcesi"].ToString(),
                    Aciklama = row["Aciklama"].ToString(),
                    Hedefler = targets[rows.Key].ToList()
                });
            }

            // Follow both directions, including merges through a target still in inventory.
            // Only properties in the exit report get rows and edit actions.
            var sources = items.Values.SelectMany(item => item.Hedefler, (item, target) => new { item, target })
                .ToLookup(link => link.target.Id, link => link.item.TasinmazId);
            var visited = new HashSet<int>();
            foreach (int id in items.Keys.OrderBy(key => key))
            {
                if (!visited.Add(id)) continue;
                var component = new List<TasinmazSatiri>();
                var pending = new Queue<int>();
                pending.Enqueue(id);
                while (pending.Count > 0)
                {
                    int current = pending.Dequeue();
                    TasinmazSatiri item;
                    if (items.TryGetValue(current, out item))
                    {
                        item.IlkKaynak = !sources.Contains(current);
                        component.Add(item);
                        foreach (var target in item.Hedefler)
                            if (visited.Add(target.Id)) pending.Enqueue(target.Id);
                    }
                    foreach (int source in sources[current])
                        if (visited.Add(source)) pending.Enqueue(source);
                }
                groups.Add(KaynaktanHedefeSirala(component, sources));
            }
            return groups;
        }

        private static List<TasinmazSatiri> KaynaktanHedefeSirala(List<TasinmazSatiri> component, ILookup<int, int> sources)
        {
            // Show a shared target once, after all of its sources. Break legacy cycles deterministically.
            var remaining = component.ToDictionary(item => item.TasinmazId);
            var incoming = remaining.Keys.ToDictionary(id => id, id => sources[id].Count());
            var ready = new Queue<int>(remaining.Keys.Where(id => incoming[id] == 0).OrderBy(id => id));
            var ordered = new List<TasinmazSatiri>();
            while (remaining.Count > 0)
            {
                int id = ready.Count > 0 ? ready.Dequeue() : remaining.Keys.Min();
                var item = remaining[id];
                remaining.Remove(id);
                ordered.Add(item);
                foreach (var target in item.Hedefler)
                    if (remaining.ContainsKey(target.Id) && --incoming[target.Id] == 0)
                        ready.Enqueue(target.Id);
            }
            return ordered;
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
        private sealed class Hedef
        {
            public int Id { get; set; }
            public int EnvanterdeMi { get; set; }
        }

        private sealed class TasinmazSatiri
        {
            public int TasinmazId { get; set; }
            public bool IlkKaynak { get; set; }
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
            public List<Hedef> Hedefler { get; set; }
        }
    }
}
