using Model.Ortak;
using Model.Services.TBYS;
using Model.TBYS;
using System;
using Utility.Logging;
using TBYS_WebParts.Logging;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Utility.HelperClasses;
using Utility.ProjeGlobal;

namespace TBYS_WebParts.TasinmazOnarimGirisiWP
{
    [ToolboxItemAttribute(false)]
    public partial class TasinmazOnarimGirisiWP : WebPart
    {
        private PortalLogContext LoggingContext
        {
            get
            {
                return PortalLogContext.FromCurrentRequest("TBYS", "TasinmazOnarimGirisiWP")
                    .WithEntity("Tasinmaz", TasinmazIdQS.ConvertToInt());
            }
        }

        // Uncomment the following SecurityPermission attribute only when doing Performance Profiling on a farm solution
        // using the Instrumentation method, and then remove the SecurityPermission attribute when the code is ready
        // for production. Because the SecurityPermission attribute bypasses the security check for callers of
        // your constructor, it's not recommended for production purposes.
        // [System.Security.Permissions.SecurityPermission(System.Security.Permissions.SecurityAction.Assert, UnmanagedCode = true)]
        public TasinmazOnarimGirisiWP()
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
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.TasinmazOnarimGirisiWP.Page_Load", error);
            }
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            InitializeControl();
            this.ChromeType = PartChromeType.None;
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

            if (!string.IsNullOrEmpty(TasinmazIdQS))
            {
                Tasinmaz tasinmaz = new Tasinmaz();
                tasinmaz = new TasinmazService(LoggingContext).GetById(TasinmazIdQS.ConvertToInt());
                if (tasinmaz != null)
                {
                    OnarimFormunuDoldur(tasinmaz);
                }
            }
            if (!Page.IsPostBack)
            {
                HarcamaUsuluDoldur();
            }
        }
        private void HarcamaUsuluDoldur()
        {
            HarcamaUsuluDDL.Items.Clear();
            HarcamaUsuluDDL.Items.Add(ProjeConstants.HARCAMAUSULU_PIYASADANALIM);
            HarcamaUsuluDDL.Items.Add(ProjeConstants.HARCAMAUSULU_YONETIMEKATILMA);

        }
        protected void OnarimEkleBtn_Click(object sender, EventArgs e)
        {
            PortalLogContext context = LoggingContext;
            try
            {
                Onarim onarim = new Onarim();
                onarim.YapilanIs = YapilanIsTxt.Text;
                onarim.HarcamaUsulu = HarcamaUsuluDDL.SelectedValue;
                onarim.OnayTarihi = OnayTarihiTxt.Value.ConvertToDatetime();
                onarim.Tutar = TutarTxt.Text.ConvertToDecimal();
                onarim.Aciklama = AciklamaTxt.Text;
                onarim.TasinmazId = TasinmazIdQS.ConvertToInt();
                onarim.Olusturan = CurrentUserName;
                int onarimId = new Model.Services.TBYS.OnarimService(LoggingContext).Save(onarim);
                if (onarimId > 0) context = context.WithEntity("Onarim", onarimId);
                string newUrl = System.Web.HttpContext.Current.Request.Url.ToString();
                int queryIndex = newUrl.IndexOf("?");
                if (queryIndex > 0)
                    newUrl = newUrl.Substring(0, queryIndex);

                Page.Response.Redirect(TasinmazListeGezintisi.Detaya(newUrl + "?TasinmazId=" + onarim.TasinmazId + "&SenderApp=" + SenderAppQS), true);
            }
            catch (System.Threading.ThreadAbortException) { throw; }
            catch (Exception error)
            {
                TbysWebPartLog.ReportError(context, "TBYS.TasinmazOnarimGirisiWP.OnarimEkleBtn_Click", error);
            }
        }
        protected void BackBtn_Click(object sender, EventArgs e)
        {
            Tasinmaz tasinmaz = new Tasinmaz();
            tasinmaz = new TasinmazService(LoggingContext).GetById(TasinmazIdQS.ConvertToInt());
            if (SenderAppQS.Equals("TD"))
            {
                //Page.Response.Redirect("/pages/TasinmazGirisi.aspx?visible=TD&tId=" + tasinmazId);
                string currentUrl = System.Web.HttpContext.Current.Request.Url.ToString();
                string newUrl = currentUrl.Substring(0, currentUrl.LastIndexOf("/"));
                newUrl += "/" + ProjeConstants.PAGE_TASINMAZ_GIRIS + "?DestinationApp=TD&TasinmazId=" + TasinmazIdQS;
                Page.Response.Redirect(TasinmazListeGezintisi.Detaya(newUrl), true);
            }

            else if (SenderAppQS.Equals("OL"))
            {
                //Page.Response.Redirect("/pages/OnarimListesi.aspx?tId=" + tasinmazId);
                string currentUrl = System.Web.HttpContext.Current.Request.Url.ToString();
                string newUrl = currentUrl.Substring(0, currentUrl.LastIndexOf("/"));
                newUrl += "/" + ProjeConstants.PAGE_TASINMAZONARIM_LIST;
                Page.Response.Redirect(newUrl, true);
            }

        }
        private void OnarimFormunuDoldur(Tasinmaz tasinmaz)
        {
            IFormatProvider culturInfo = new CultureInfo(ProjeConstants.CULTUREINFO, true);

            AdiLbl.Text = "</br> Tasinmaz : " + tasinmaz.Adres + System.Environment.NewLine +
                " - " + tasinmaz.Ili + " / " + tasinmaz.Ilcesi + System.Environment.NewLine +
                tasinmaz.Cinsi;
            IdLbl.Text = "(Onarim No:" + tasinmaz.Id + ")";
            //Column headers
            HeaderCell1.Text = "Yapilan Is";
            HeaderCell1.Visible = true;
            HeaderCell2.Text = "Harcama Usulü";
            HeaderCell2.Visible = true;
            HeaderCell3.Text = "Onay Tarihi";
            HeaderCell3.Visible = true;
            HeaderCell4.Text = "Tutar";
            HeaderCell4.Visible = true;
            HeaderCell5.Text = "Açiklama";
            HeaderCell5.Visible = true;

            List<Onarim> list = new OnarimService(LoggingContext).GetByTasinmazIdWithAddress(tasinmaz.Id);
            int SiraNo = 1;
            foreach (Onarim onarim in list)
            {
                TableRow row = new TableRow();

                TableCell SiraNoCell = new TableCell();

                SiraNoCell.Text = SiraNo++ + "";
                row.Controls.Add(SiraNoCell);

                TableCell YapilanIsCell = new TableCell();
                YapilanIsCell.Text = onarim.YapilanIs;
                row.Controls.Add(YapilanIsCell);

                TableCell HarcamaUsuluCell = new TableCell();
                HarcamaUsuluCell.Text = onarim.HarcamaUsulu;
                row.Controls.Add(HarcamaUsuluCell);

                TableCell OnayTarihiCell = new TableCell();
                OnayTarihiCell.Text = onarim.OnayTarihi.ConvertToDatetimeEmptyIfNull();
                row.Controls.Add(OnayTarihiCell);

                TableCell TutarCell = new TableCell();
                //TutarCell.Attributes = "text-end";
                TutarCell.Text = onarim.Tutar.ToString("N", culturInfo);
                row.Controls.Add(TutarCell);

                TableCell AciklamaCell = new TableCell();
                AciklamaCell.Text = onarim.Aciklama;
                row.Controls.Add(AciklamaCell);

                TableCell SilCell = new TableCell();
                LinkButton SilBtn = new LinkButton();
                SilBtn.Text = "Sil";
                SilBtn.CssClass = "btn btn-outline-danger";
                SilBtn.Click += delegate
                {
                    PortalLogContext context = LoggingContext.WithEntity("Onarim", onarim.Id);
                    try
                    {
                        int tasinmazId = onarim.TasinmazId;
                        if (!new Model.Services.TBYS.OnarimService(LoggingContext).Delete(onarim))
                        {
                            Messages.Error("Onarım kaydı silinemedi. Sayfayı yenileyip tekrar deneyiniz.");
                            return;
                        }
                        string newUrl = System.Web.HttpContext.Current.Request.Url.ToString();
                        int queryIndex = newUrl.IndexOf("?");
                        if (queryIndex > 0)
                            newUrl = newUrl.Substring(0, queryIndex);
                        Page.Response.Redirect(TasinmazListeGezintisi.Detaya(newUrl + "?TasinmazId=" + tasinmazId + "&SenderApp=" + SenderAppQS), true);
                    }
                    catch (System.Threading.ThreadAbortException) { throw; }
                    catch (Exception error)
                    {
                        TbysWebPartLog.ReportError(context, "TBYS.TasinmazOnarimGirisiWP.Delete", error);
                    }
                };
                SilCell.Controls.Add(SilBtn);
                row.Controls.Add(SilCell);

                OnarimTable.Controls.Add(row);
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
                TbysWebPartLog.WriteError(LoggingContext, "TBYS.TasinmazOnarimGirisiWP.CloseBtn_Click", ex);
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.TasinmazOnarimGirisiWP.CloseBtn_Click", ex);
            }
        }
    }
}
