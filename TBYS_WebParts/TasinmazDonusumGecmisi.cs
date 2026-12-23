using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Utility.ProjeGlobal;

namespace TBYS_WebParts
{
    internal static class TasinmazDonusumGecmisi
    {
        internal static bool Goster(DataTable veri, PlaceHolder merkez, PlaceHolder kaynaklar, PlaceHolder hedefler)
        {
            merkez.Controls.Clear();
            kaynaklar.Controls.Clear();
            hedefler.Controls.Clear();

            if (veri == null) return false;
            var rows = veri.Rows.Cast<DataRow>();
            var current = rows.FirstOrDefault(row => (int)row["Yon"] == 0);
            if (current == null) return false;

            int id = (int)current["Id"];
            TuremeDugumuEkle(merkez, current, false);
            TuremeDallariniGoster(kaynaklar, rows.Where(row => (int)row["Yon"] == -1), id, "Kayıtlı kaynak taşınmaz yok.");
            TuremeDallariniGoster(hedefler, rows.Where(row => (int)row["Yon"] == 1), id, "Kayıtlı hedef taşınmaz yok.");
            return true;
        }

        private static void TuremeDallariniGoster(PlaceHolder alan, IEnumerable<DataRow> dallar, int merkezId, string bosMesaj)
        {
            // Rows arrive nearest to farthest. Attach a shared node under each parent, and expand it only once.
            var dugumler = new Dictionary<int, Control> { { merkezId, alan } };
            foreach (var grup in dallar.GroupBy(row => (int)row["UstId"]))
            {
                var liste = new HtmlGenericControl("ul");
                dugumler[grup.Key].Controls.Add(liste);
                foreach (var row in grup)
                {
                    int id = (int)row["Id"];
                    var oge = new HtmlGenericControl("li");
                    liste.Controls.Add(oge);
                    TuremeDugumuEkle(oge, row, true);
                    if (!dugumler.ContainsKey(id)) dugumler.Add(id, oge);
                }
            }
            if (!alan.HasControls()) alan.Controls.Add(new HtmlGenericControl("p") { InnerText = bosMesaj });
        }

        private static void TuremeDugumuEkle(Control alan, DataRow row, bool baglanti)
        {
            int id = (int)row["Id"];
            var baslik = new List<string> { "Taşınmaz #" + id };
            string ada = row["AdaNo"].ToString(), parsel = row["ParselNo"].ToString(), bolum = row["BagimsizBolumNo"].ToString();
            if (!string.IsNullOrWhiteSpace(ada)) baslik.Add("Ada " + ada);
            if (!string.IsNullOrWhiteSpace(parsel)) baslik.Add("Parsel " + parsel);
            if (!string.IsNullOrWhiteSpace(bolum)) baslik.Add("Bölüm " + bolum);
            string metin = string.Join(" · ", baslik);
            if (baglanti)
            {
                // Resolve against the displayed page so links also work in the exported card.
                var link = new HtmlGenericControl("a") { InnerText = metin };
                string kartUrl = ProjeConstants.PAGE_TASINMAZ_GIRIS + "?DestinationApp=TD&TasinmazId=" + id + "&EnvanterdeMi=" + row["EnvanterdeMi"];
                link.Attributes["href"] = new Uri(alan.Page.Request.Url, TasinmazListeGezintisi.Detaya(kartUrl)).AbsoluteUri;
                link.Attributes["target"] = "_blank";
                link.Attributes["rel"] = "noopener";
                alan.Controls.Add(link);
            }
            else alan.Controls.Add(new HtmlGenericControl("strong") { InnerText = metin });
            string edinme = row["EdinmeSekli"].ToString();
            var neden = new HtmlGenericControl("span") { InnerText = "Edinme şekli: " + (string.IsNullOrWhiteSpace(edinme) ? "Belirtilmemiş" : edinme) };
            neden.Attributes["class"] = "lineage-method";
            alan.Controls.Add(neden);
        }
    }
}
