using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Model.TBYS;
using Utility.HelperClasses;
using Utility.ProjeGlobal;

namespace TBYS_WebParts.EnvanterdenCikarmaWP
{
    // The exit form owns the final confirmation. Editing these rows only changes the draft.
    internal sealed class TasinmazHedefSecici : Panel, INamingContainer
    {
        private readonly Panel sourcePanel = new Panel { ID = "KaynakAlani", CssClass = "exit-merge-sources" };
        private readonly Label sourceLabel = new Label { AssociatedControlID = "Kaynaklar", CssClass = "form-label fw-bold" };
        private readonly ListBox extraSources = new ListBox { ID = "Kaynaklar", SelectionMode = ListSelectionMode.Multiple,
            Rows = 6, AutoPostBack = true, CssClass = "form-select" };
        private readonly Panel sourceAmounts = new Panel { ID = "KaynakBedelleri" };
        private readonly DropDownList mode = new DropDownList { ID = "Mod", AutoPostBack = true, CssClass = "form-select" };
        private readonly DropDownList existing = new DropDownList { ID = "Mevcut", CssClass = "form-select" };
        private readonly Panel rows = new Panel { ID = "Satirlar" };
        private readonly Label countLabel = new Label { CssClass = "exit-count" };
        private readonly Button add = new Button { ID = "Ekle", Text = "Bir hedef daha ekle", CausesValidation = false, CssClass = "btn btn-outline-primary" };
        private readonly Button remove = new Button { ID = "Kaldir", Text = "Son hedefi kaldır", CausesValidation = false, CssClass = "btn btn-outline-secondary" };
        public string Sebep { get { return ViewState["Sebep"] as string; } }
        private bool Tevhit { get { return Sebep == ProjeConstants.ENVANTERDEN_CIKARMA_TEVHIT; } }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            CssClass = "tbys-hedef-secimi";
            Controls.Add(sourcePanel);
            sourcePanel.Controls.Add(sourceLabel);
            sourcePanel.Controls.Add(extraSources);
            sourcePanel.Controls.Add(sourceAmounts);
            extraSources.SelectedIndexChanged += (s, args) => UpdateSourceAmounts();
            Controls.Add(new Label { Text = "Hedef seçimi", AssociatedControlID = mode.ID, CssClass = "exit-picker-title" });
            Controls.Add(mode);
            Controls.Add(existing);
            existing.Attributes["aria-label"] = "Mevcut tevhit hedefi";
            Controls.Add(countLabel);
            Controls.Add(rows);
            Controls.Add(add);
            Controls.Add(remove);
            mode.SelectedIndexChanged += (s, args) => { if (mode.SelectedValue == "yeni" && rows.Controls.Count == 0) AddRow(); };
            add.Click += (s, args) => { if (!Tevhit && mode.SelectedValue == "yeni") AddRow(); };
            remove.Click += (s, args) =>
            {
                if (rows.Controls.Count <= 1) return;
                rows.Controls.RemoveAt(rows.Controls.Count - 1);
                ViewState["Adet"] = rows.Controls.Count;
            };
        }

        protected override void LoadViewState(object savedState)
        {
            base.LoadViewState(savedState);
            // Recreate the same naming containers before ASP.NET applies child state and posted values.
            int count = (int?)ViewState["Adet"] ?? 0;
            for (int i = 0; i < count; i++) AddRow();
            foreach (int id in (int[])ViewState["BedelKaynaklari"] ?? new int[0]) AddSourceAmount(id);
        }

        public void Open(Tasinmaz source, string reason, bool allowDeferral, DataTable mergeTargets, DataTable mergeSources)
        {
            ViewState["Sebep"] = reason;
            ViewState["Il"] = source.Ili;
            ViewState["Ilce"] = source.Ilcesi;
            ViewState["Adres"] = source.Adres;
            ViewState["Adet"] = 0;
            rows.Controls.Clear();
            sourceAmounts.Controls.Clear();
            ViewState.Remove("BedelKaynaklari");
            extraSources.Items.Clear();
            sourcePanel.Visible = Tevhit;
            mode.Items.Clear();
            mode.Items.Add(new ListItem(allowDeferral ? "Hedefi daha sonra seç" : "Hedef türünü seçiniz", ""));
            mode.Items.Add(new ListItem("Yeni taşınmaz oluştur", "yeni"));
            existing.Items.Clear();
            if (Tevhit)
            {
                bool active = source.EnvanterdeMi == ProjeConstants.TASINMAZ_ENVANTERDE;
                sourceAmounts.Visible = active;
                sourceLabel.Text = "Ana kaynak #" + source.Id + ". " +
                    (active ? "Aynı tarihte çıkarılacak diğer taşınmazlar" : "Tevhitle çıkarılmış ve aynı hedefe bağlanacak diğer taşınmazlar") +
                    " (birden fazla seçim için Ctrl veya Shift kullanın)";
                if (mergeSources != null)
                    foreach (DataRow row in mergeSources.Rows)
                        extraSources.Items.Add(new ListItem(Convert.ToString(row["TapuBilgisi"]), Convert.ToString(row["Id"])));
                mode.Items.Add(new ListItem("Mevcut taşınmaza bağla", "mevcut"));
                existing.Items.Add(new ListItem("Tevhit hedefini seçiniz", ""));
                if (mergeTargets != null)
                    foreach (DataRow row in mergeTargets.Rows)
                        existing.Items.Add(new ListItem(Convert.ToString(row["TapuBilgisi"]), Convert.ToString(row["Id"])));
            }
            Visible = true;
        }

        private void AddSourceAmount(int id)
        {
            var box = new TextBox { ID = "Bedel" + id, CssClass = "form-control text-end", Text = "0" };
            sourceAmounts.Controls.Add(new Label { AssociatedControlID = box.ID, Text = "#" + id + " için çıkış bedeli" });
            sourceAmounts.Controls.Add(box);
        }

        private void UpdateSourceAmounts()
        {
            if (!sourceAmounts.Visible) return;
            var amounts = sourceAmounts.Controls.OfType<TextBox>().ToDictionary(box => box.ID, box => box.Text);
            sourceAmounts.Controls.Clear();
            var ids = extraSources.GetSelectedIndices().Select(index => int.Parse(extraSources.Items[index].Value)).ToArray();
            foreach (int id in ids)
            {
                AddSourceAmount(id);
                var box = (TextBox)sourceAmounts.FindControl("Bedel" + id);
                string previous;
                if (amounts.TryGetValue(box.ID, out previous)) box.Text = previous;
            }
            ViewState["BedelKaynaklari"] = ids;
        }

        public Dictionary<int, decimal> ReadSources(string reason)
        {
            var sources = new Dictionary<int, decimal>();
            if (!Visible || !Tevhit || reason != Sebep) return sources;
            foreach (int index in extraSources.GetSelectedIndices())
            {
                int id = int.Parse(extraSources.Items[index].Value);
                decimal amount = 0;
                if (sourceAmounts.Visible)
                {
                    var box = (TextBox)sourceAmounts.FindControl("Bedel" + id);
                    if (box == null || !box.Text.TryConvertToDecimal(CultureInfo.GetCultureInfo("tr-TR"), out amount))
                        throw new ValidationException(id + " numaralı taşınmazın çıkış bedelini kontrol ediniz.");
                }
                sources.Add(id, amount);
            }
            return sources;
        }

        private void AddRow()
        {
            var row = new HedefSatiri(rows.Controls.Count + 1, TasinmazEdinmeKurali.Bul(Sebep));
            rows.Controls.Add(row);
            row.KonumuAl.Click += (s, e) =>
            {
                row.Il.Text = ViewState["Il"] as string;
                row.Ilce.Text = ViewState["Ilce"] as string;
                row.Adres.Text = ViewState["Adres"] as string;
            };
            ViewState["Adet"] = rows.Controls.Count;
        }

        protected override void OnPreRender(EventArgs e)
        {
            rows.Visible = mode.SelectedValue == "yeni";
            countLabel.Visible = rows.Visible;
            countLabel.Text = "Yeni taşınmaz adedi: " + rows.Controls.Count;
            add.Visible = rows.Visible && !Tevhit;
            remove.Visible = add.Visible && rows.Controls.Count > 1;
            existing.Visible = mode.SelectedValue == "mevcut";
            base.OnPreRender(e);
        }

        public List<TasinmazHedefSecimi> Read(string reason)
        {
            var result = new List<TasinmazHedefSecimi>();
            if (!Visible || mode.SelectedValue == "") return result;
            if (reason != Sebep) throw new ValidationException("Çıkarma sebebi değişti. Hedefleri yeniden seçiniz.");
            if (mode.SelectedValue == "mevcut")
            {
                int id;
                if (!Tevhit || !int.TryParse(existing.SelectedValue, out id) || id <= 0)
                    throw new ValidationException("Mevcut tevhit hedefini seçiniz.");
                if (extraSources.Items.FindByValue(existing.SelectedValue)?.Selected == true)
                    throw new ValidationException("Bir kaynak taşınmaz kendi tevhit grubunun hedefi olamaz.");
                result.Add(new TasinmazHedefSecimi { MevcutHedefId = id });
                return result;
            }
            foreach (HedefSatiri row in rows.Controls) result.Add(row.Read());
            if (result.Count == 0) throw new ValidationException("En az bir hedef satırı ekleyiniz.");
            return result;
        }

        private sealed class HedefSatiri : Panel, INamingContainer
        {
            private readonly DropDownList edinme = new DropDownList { ID = "Edinme", CssClass = "form-select" };
            private readonly TextBox ada, parsel, bolum, tanim, alan, hisse;
            internal readonly TextBox Il, Ilce, Adres;
            internal readonly Button KonumuAl;

            internal HedefSatiri(int number, TasinmazEdinmeKurali rule)
            {
                ID = "Hedef" + number;
                GroupingText = number + ". yeni taşınmaz";
                CssClass = "exit-target";
                foreach (var option in rule.Secenekler)
                    edinme.Items.Add(new ListItem(option.Kosul == null ? option.EdinmeSekli :
                        option.EdinmeSekli + " — " + option.Kosul, option.EdinmeSekli));
                foreach (string sekil in TasinmazEdinmeKurali.EdinmeSekilleri)
                    if (edinme.Items.FindByValue(sekil) == null) edinme.Items.Add(sekil);
                edinme.SelectedValue = rule.Secenekler[0].EdinmeSekli;
                Controls.Add(new Label { Text = "Edinme şekli", AssociatedControlID = edinme.ID });
                Controls.Add(edinme);
                var grid = new Panel { CssClass = "row g-3 mt-1" };
                Controls.Add(grid);
                ada = Field(grid, "Ada", "Ada");
                parsel = Field(grid, "Parsel", "Parsel");
                bolum = Field(grid, "Bolum", "Bağımsız bölüm no");
                tanim = Field(grid, "Tanim", "Geçici tanım");
                alan = Field(grid, "Alan", "Yüzölçümü");
                hisse = Field(grid, "Hisse", "Vakıf hissesi");
                Il = Field(grid, "Il", "İl");
                Ilce = Field(grid, "Ilce", "İlçe");
                Adres = Field(grid, "Adres", "Adres");
                KonumuAl = new Button { ID = "Konum", Text = "Kaynak taşınmazın konumunu kullan", CssClass = "btn btn-link", CausesValidation = false };
                Controls.Add(KonumuAl);
            }

            private static TextBox Field(Panel grid, string id, string caption)
            {
                var group = new Panel { CssClass = "col-12 col-sm-6 col-lg-4" };
                var box = new TextBox { ID = id, CssClass = "form-control" };
                group.Controls.Add(new Label { Text = caption, AssociatedControlID = id });
                group.Controls.Add(box);
                grid.Controls.Add(group);
                return box;
            }

            internal TasinmazHedefSecimi Read()
            {
                if (string.IsNullOrEmpty(edinme.SelectedValue)) throw new ValidationException(GroupingText + " için edinme şeklini seçiniz.");
                return new TasinmazHedefSecimi
                {
                    EdinmeSekli = edinme.SelectedValue, AdaNo = ada.Text.Trim(), ParselNo = parsel.Text.Trim(),
                    BagimsizBolumNo = bolum.Text.Trim(), Tanim = tanim.Text.Trim(), Yuzolcumu = alan.Text.Trim(),
                    VakifHissesi = hisse.Text.Trim(), Ili = Il.Text.Trim(), Ilcesi = Ilce.Text.Trim(), Adres = Adres.Text.Trim()
                };
            }
        }
    }
}
