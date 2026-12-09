using DocumentFormat.OpenXml.Packaging;
using Microsoft.SharePoint;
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
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Utility.HelperClasses;
using Utility.ProjeGlobal;
using Word = DocumentFormat.OpenXml.Wordprocessing;

namespace TBYS_WebParts.TasinmazBagisciBilgiListesiWP
{
    [ToolboxItemAttribute(false)]
    public partial class TasinmazBagisciBilgiListesiWP : WebPart
    {
        private PortalLogContext LoggingContext
        {
            get
            {
                return PortalLogContext.FromCurrentRequest("TBYS", "TasinmazBagisciBilgiListesiWP");
            }
        }

        // Uncomment the following SecurityPermission attribute only when doing Performance Profiling on a farm solution
        // using the Instrumentation method, and then remove the SecurityPermission attribute when the code is ready
        // for production. Because the SecurityPermission attribute bypasses the security check for callers of
        // your constructor, it's not recommended for production purposes.
        // [System.Security.Permissions.SecurityPermission(System.Security.Permissions.SecurityAction.Assert, UnmanagedCode = true)]
        public TasinmazBagisciBilgiListesiWP()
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
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.TasinmazBagisciBilgiListesiWP.Page_Load", error);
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
                    SagVefatDDLDoldur();
                    TabloOlustur();
                }
            }
            catch (Exception ex)
            {
                if (ex is System.Threading.ThreadAbortException) throw;
                TbysWebPartLog.WriteError(LoggingContext, "TBYS.TasinmazBagisciBilgiListesiWP.Page_Load", ex);
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.TasinmazBagisciBilgiListesiWP.Page_Load", ex);
            }
        }
        private void SagVefatDDLDoldur()
        {
            SagVefatDDL.Items.Clear();
            SagVefatDDL.Items.Add(new ListItem(ProjeConstants.BAGISCI_SAG, ProjeConstants.BAGISCI_SAG_INT.ToString()));
            SagVefatDDL.Items.Add(new ListItem(ProjeConstants.BAGISCI_VEFAT, ProjeConstants.BAGISCI_VEFAT_INT.ToString()));
            SagVefatDDL.Items.Add(new ListItem(ProjeConstants.HEPSI, ProjeConstants.HEPSI_INT.ToString()));
        }
        private void TabloOlustur()
        {
            var jsonData = TabloJson(); //veri çekilip json a çeviriliyor
            //var jsString = CreateDataTable(jsonData); //javascript kodu hazirlaniyor.
            UtilityHelper.ScriptCalistir("setDataSet(" + jsonData + ");");
        }
        private string TabloJson()
        {
            string jSon = string.Empty;

            try
            {
                List<BagisciListItem> list = GetDataList();
                var serializer = new JavaScriptSerializer();
                jSon = serializer.Serialize(list);
            }
            catch (Exception exception)
            {
                if (exception is System.Threading.ThreadAbortException) throw;
                TbysWebPartLog.WriteError(LoggingContext, "TBYS.TasinmazBagisciBilgiListesiWP.TabloJson", exception);
                ExceptionHelper exceptionHelper = new ExceptionHelper();
                exceptionHelper.Exceptions.Add(exception);
                TbysWebPartLog.ReportErrors(LoggingContext, "TBYS.TasinmazBagisciBilgiListesiWP.TabloJson", exceptionHelper.Exceptions);
            }
            return jSon;
        }
        private List<BagisciListItem> GetDataList()
        {
            IFormatProvider culturInfo = new CultureInfo(ProjeConstants.CULTUREINFO, true);
            TasinmazBagisci tasinmazBagisciDao = new TasinmazBagisci();
            List<BagisciListItem> returnList = new List<BagisciListItem>();
            List<TasinmazBagisci> bagisciListesi = new Model.Services.TBYS.TasinmazBagisciService(LoggingContext).GetAllBySagVefat(SagVefatDDL.SelectedItem.Text);
            var bagisService = new BagisService(LoggingContext);
            var bagisTarihleri = bagisService.GetBagisciBagisYilVeTarihleri().Rows.Cast<DataRow>()
                .ToLookup(row => row["BagisciId"].ConvertToInt());
            int SiraNo = 1;


            foreach (TasinmazBagisci tasinmazBagisci in bagisciListesi)
            {
                Bagis bagisdao = new Bagis();
                
                string adres = string.Empty;
                
                BagisciListItem bagisciListItem = new BagisciListItem();
                bagisciListItem.Sirano = SiraNo++.ToString();
                bagisciListItem.BagisciId = tasinmazBagisci.Id.ToString();
                bagisciListItem.Bolge = BolgeGetir(tasinmazBagisci.Ili);
                bagisciListItem.AdiSoyadi = tasinmazBagisci.Adi + " " + tasinmazBagisci.Soyadi;
                bagisciListItem.Meslegi = tasinmazBagisci.Meslegi;
                bagisciListItem.Tahsil = tasinmazBagisci.Tahsil;
                bagisciListItem.SagVefat = tasinmazBagisci.Sag_vefat;
                bagisciListItem.Adres = tasinmazBagisci.Adres;
                bagisciListItem.IlceIl = tasinmazBagisci.Ilcesi + "/" + tasinmazBagisci.Ili;
                bagisciListItem.Telefon = tasinmazBagisci.Telefon1 +" - " + tasinmazBagisci.Telefon2;
                var bagiscininBagislari = bagisTarihleri[tasinmazBagisci.Id];
                bagisciListItem.BagisYili = string.Join(", ", bagiscininBagislari
                    .Select(row => row["BagisYili"].ToString().Trim())
                    .Where(yil => yil.Length > 0).Distinct().OrderBy(yil => yil));
                bagisciListItem.BagisTarihi = string.Join(", ", bagiscininBagislari
                    .Select(row => row["BagisTarihi"].ConvertToDatetimeEmptyIfNull())
                    .Where(tarih => tarih.Length > 0).Distinct());

                string talepler = string.Empty;
                BagisciTalepleri bagisciTalepleridao = new BagisciTalepleri();
                List<BagisciTalepleri> talepList = new BagisciTalepleriService(LoggingContext).GetByBagisciId(tasinmazBagisci.Id);
           
                foreach (BagisciTalepleri talep in talepList)
                {

                    talepler += talep.Aciklama + "</br>" + System.Environment.NewLine ;

                }
                
                bagisciListItem.Talepleri = talepler;
                string bagislari = string.Empty;
                decimal tahminiRayicToplami = 0m;
                decimal? yaklasikPiyasaDegeriToplami = null;
                DataTable dataTable = bagisService.GetByBagisciIdGroupByKullanimSekli(tasinmazBagisci.Id);
                if (dataTable!=null)
                {
                    foreach (DataRow row in dataTable.Rows)
                    {
                        string kullanimSekli = row["KullanimSekli"].ToString();
                        string adet = row["Adet"].ToString();
                        string ili = row["Ili"].ToString();
                        decimal tahminiRayic = row["TahminiRayic"].ConvertToDecimal();

                        {
                            bagislari += adet + " Adet " + kullanimSekli + " Ili:" +ili +"</br>" + System.Environment.NewLine;
                            tahminiRayicToplami += tahminiRayic;
                            if (!row.IsNull("YaklasikPiyasaDegeri"))
                            {
                                yaklasikPiyasaDegeriToplami = yaklasikPiyasaDegeriToplami.GetValueOrDefault()
                                    + Convert.ToDecimal(row["YaklasikPiyasaDegeri"]);
                            }
                        }
                    } 
                }
                bagisciListItem.Bagislari = bagislari;
                bagisciListItem.TahminiRayic = tahminiRayicToplami.ToString("N", culturInfo);
                bagisciListItem.YaklasikPiyasaDegeri = yaklasikPiyasaDegeriToplami;


                returnList.Add(bagisciListItem);
            }
            return returnList;
        }

        protected void AdresEtiketiBtn_Click(object sender, EventArgs e)
        {
            AdresEtiketLnk.Visible = false;
            bool dosyaKaydedildi = false;
            try
            {
                int adet;
                if (!int.TryParse(EtiketAdediDDL.SelectedValue, out adet) || (adet != 1 && adet != 3 && adet != 21))
                {
                    Messages.Warning("Geçerli bir etiket adedi seçin.");
                    return;
                }

                var listedekiBagiscilar = new TasinmazBagisciService(LoggingContext)
                    .GetAllBySagVefat(SagVefatDDL.SelectedItem.Text).ToDictionary(bagisci => bagisci.Id);
                var bagiscilar = new List<TasinmazBagisci>();
                foreach (string secim in EtiketBagisciIdleri.Value.Split(',').Distinct())
                {
                    int id;
                    TasinmazBagisci bagisci;
                    if (int.TryParse(secim, out id) && listedekiBagiscilar.TryGetValue(id, out bagisci))
                        bagiscilar.Add(bagisci);
                }
                if (bagiscilar.Count == 0)
                {
                    Messages.Warning("Seçilen filtrelere uygun bağışçı bulunamadı. Filtreleri değiştirip tekrar deneyin.");
                    return;
                }

                SPWeb web = SPContext.Current.Web;
                SPFolder klasor = web.Lists[ProjeConstants.TBYSBELGELERI_LIB].RootFolder;
                SPFile sablon = web.GetFile(klasor.ServerRelativeUrl.TrimEnd('/') + "/" + ProjeConstants.NBYS_TASINMAZBAGISCI_ADRESETIKETI_TEMPLATE);
                if (!sablon.Exists)
                {
                    Messages.Warning("TBYSBelgeleri kitaplığında adres etiketi şablonu bulunamadı.");
                    return;
                }
                string dosyaAdi = "Bagisci-Adres-Etiketi-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N") + ".docx";
                using (var belge = new MemoryStream())
                {
                    using (Stream kaynak = sablon.OpenBinaryStream())
                        kaynak.CopyTo(belge);
                    belge.Position = 0;
                    AdresEtiketleriniDoldur(belge, bagiscilar, adet);
                    belge.Position = 0;
                    SPFile dosya = klasor.Files.Add(dosyaAdi, belge, false);
                    dosyaKaydedildi = true;
                    AdresEtiketLnk.NavigateUrl = web.Url + "/_layouts/15/download.aspx?SourceUrl=" + HttpUtility.UrlEncode(dosya.ServerRelativeUrl);
                }
                AdresEtiketLnk.Text = dosyaAdi;
                AdresEtiketLnk.Visible = true;
                int kisaltilanAdres = bagiscilar.Count(b => !b.Gizli && b.Adres != null && b.Adres.Length > 110);
                if (kisaltilanAdres > 0)
                    Messages.Warning("Adres etiketleri hazırlandı. " + kisaltilanAdres + " adres kısaltıldı. Yazdırmadan önce etiketleri kontrol edin.");
                else
                    Messages.Success("Adres etiketleri hazırlandı. Dosya bağlantısından indirebilirsiniz.", 5000);
            }
            catch (System.Threading.ThreadAbortException) { throw; }
            catch (Exception error)
            {
                const string operation = "TBYS.TasinmazBagisciBilgiListesiWP.AdresEtiketiBtn_Click";
                if (dosyaKaydedildi)
                {
                    TbysWebPartLog.WriteError(LoggingContext, operation, error);
                    Messages.Warning("Etiket dosyası kaydedildi. Dosyaya TBYSBelgeleri kitaplığından ulaşabilirsiniz.");
                }
                else TbysWebPartLog.ReportError(LoggingContext, operation, error);
            }
        }

        private static void AdresEtiketleriniDoldur(Stream belge, List<TasinmazBagisci> bagiscilar, int adet)
        {
            const int sayfaKapasitesi = 21;
            var alanDeseni = new Regex(@"(AdSoyad|Adres|SemtIlceIl)([1-9]|1[0-9]|2[01])Var");
            using (var word = WordprocessingDocument.Open(belge, true))
            {
                var govde = word.MainDocumentPart.Document.Body;
                var ilkSayfa = govde.Elements<Word.Table>().ToList();
                if (ilkSayfa.Count == 0)
                    throw new InvalidDataException("Adres etiketi şablonunda tablo bulunamadı.");
                var sablonTablolari = ilkSayfa.Select(t => (Word.Table)t.CloneNode(true)).ToList();
                var bolumSonu = govde.Elements<Word.SectionProperties>().LastOrDefault();
                int toplamEtiket = bagiscilar.Count * adet;
                for (int baslangic = 0; baslangic < toplamEtiket; baslangic += sayfaKapasitesi)
                {
                    var tablolar = ilkSayfa;
                    if (baslangic > 0)
                    {
                        govde.InsertBefore(new Word.Paragraph(new Word.Run(new Word.Break { Type = Word.BreakValues.Page })), bolumSonu);
                        tablolar = sablonTablolari.Select(t => govde.InsertBefore((Word.Table)t.CloneNode(true), bolumSonu)).ToList();
                    }
                    foreach (var metin in tablolar.SelectMany(t => t.Descendants<Word.Text>()))
                    {
                        metin.Text = alanDeseni.Replace(metin.Text, alan =>
                        {
                            int sira = baslangic + int.Parse(alan.Groups[2].Value) - 1;
                            if (sira >= toplamEtiket) return string.Empty;
                            var bagisci = bagiscilar[sira / adet];
                            if (bagisci.Gizli) return ProjeConstants.GIZLI_STRING;
                            switch (alan.Groups[1].Value)
                            {
                                case "AdSoyad": return bagisci.Adi + " " + bagisci.Soyadi;
                                case "SemtIlceIl": return bagisci.Ilcesi + "/" + bagisci.Ili;
                                default: return string.IsNullOrEmpty(bagisci.Adres) ? "Adresi yok" : bagisci.Adres.Substring(0, Math.Min(110, bagisci.Adres.Length));
                            }
                        });
                    }
                }
                word.MainDocumentPart.Document.Save();
            }
        }

        private string BolgeGetir(string ilAdi)
        {
            string bolgeAdi = string.Empty;
            Il il = new IlService().GetByName(ilAdi, LoggingContext);
            if (il != null)
            {
                Bolge bolge = new BolgeService().GetSelected(il.BolgeId, LoggingContext);
                bolgeAdi = bolge.KisaAdi;
            }
            return (bolgeAdi);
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
                TbysWebPartLog.WriteError(LoggingContext, "TBYS.TasinmazBagisciBilgiListesiWP.CloseBtn_Click", ex);
                TbysWebPartLog.ReportError(LoggingContext, "TBYS.TasinmazBagisciBilgiListesiWP.CloseBtn_Click", ex);
            }
        }
        private class BagisciListItem
        {
            public string Sirano { get; set; }
            public string BagisciId { get; set; }
            public string Bolge { get; set; }
            public string AdiSoyadi { get; set; }
            public string Meslegi { get; set; }
            public string Tahsil { get; set; }
            public string SagVefat { get; set; }
            public string Adres { get; set; }
            public string IlceIl { get; set; }
            public string Telefon { get; set; }
            public string BagisYili { get; set; }
            public string BagisTarihi { get; set; }
            public string Bagislari { get; set; }
            public string Talepleri { get; set; }
            public string TahminiRayic { get; set; }
            public decimal? YaklasikPiyasaDegeri { get; set; }
        }

        protected void SagVefatDDL_SelectedIndexChanged(object sender, EventArgs e)
        {
            AdresEtiketLnk.Visible = false;
            TabloOlustur();
        }
    }
}
