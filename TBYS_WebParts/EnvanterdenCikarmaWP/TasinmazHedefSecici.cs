using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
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
        private readonly Label sourceLabel = new Label { AssociatedControlID = "KaynakAra", CssClass = "exit-picker-title" };
        private readonly TextBox search = new TextBox { ID = "KaynakAra", CssClass = "form-control exit-search", TextMode = TextBoxMode.Search };
        private readonly CheckBoxList extraSources = new CheckBoxList { ID = "Kaynaklar", RepeatLayout = RepeatLayout.UnorderedList,
            AutoPostBack = true, CssClass = "exit-source-list" };
        private readonly Panel sourceAmounts = new Panel { ID = "KaynakBedelleri" };
        private readonly DropDownList mode = new DropDownList { ID = "Mod", AutoPostBack = true, CssClass = "form-select" };
        private readonly DropDownList existing = new DropDownList { ID = "Mevcut", CssClass = "form-select" };
        private readonly Panel rows = new Panel { ID = "Satirlar" };
        private readonly Panel copies = new Panel { ID = "Kopyalar" };
        private Panel ActiveRows { get { return mode.SelectedValue == "kopya" ? copies : rows; } }
        private readonly Label countLabel = new Label { CssClass = "exit-count" };
        private readonly Button add = new Button { ID = "Ekle", Text = "Bir hedef daha ekle", CausesValidation = false, CssClass = "btn btn-outline-primary" };
        private readonly Button remove = new Button { ID = "Kaldir", Text = "Son hedefi kaldır", CausesValidation = false, CssClass = "btn btn-outline-secondary" };
        public string Sebep { get { return ViewState["Sebep"] as string; } }
        private bool Tevhit { get { return Sebep == ProjeConstants.ENVANTERDEN_CIKARMA_TEVHIT; } }
        private bool YalnizTekKopya => TasinmazEdinmeKurali.Bul(Sebep)?.YalnizTekKopya == true;
        private bool EkHedefEklenebilir => CreatesTarget && !Tevhit && !YalnizTekKopya;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            CssClass = "tbys-hedef-secimi";
            Controls.Add(sourcePanel);
            sourcePanel.Controls.Add(sourceLabel);
            search.Attributes["placeholder"] = "Kayıt no, il, ilçe, ada veya parsel ara";
            sourcePanel.Controls.Add(search);
            sourcePanel.Controls.Add(extraSources);
            sourcePanel.Controls.Add(new LiteralControl("<p class='exit-search-status' role='status'></p>"));
            sourcePanel.Controls.Add(sourceAmounts);
            extraSources.SelectedIndexChanged += (s, args) => UpdateSourceAmounts();
            Controls.Add(new Label { Text = "Hedef seçimi", AssociatedControlID = mode.ID, CssClass = "exit-picker-title" });
            Controls.Add(mode);
            Controls.Add(existing);
            existing.Attributes["aria-label"] = "Mevcut tevhit hedefi";
            Controls.Add(countLabel);
            Controls.Add(rows);
            Controls.Add(copies);
            Controls.Add(add);
            Controls.Add(remove);
            mode.SelectedIndexChanged += (s, args) => { if (CreatesTarget && ActiveRows.Controls.Count == 0) AddRow(ActiveRows); };
            add.Click += (s, args) => { if (EkHedefEklenebilir) AddRow(ActiveRows); };
            remove.Click += (s, args) =>
            {
                if (!CreatesTarget || ActiveRows.Controls.Count <= 1) return;
                ActiveRows.Controls.RemoveAt(ActiveRows.Controls.Count - 1);
                ViewState[ActiveRows.ID] = ActiveRows.Controls.Count;
            };
        }

        protected override void LoadViewState(object savedState)
        {
            base.LoadViewState(savedState);
            // Recreate the same naming containers before ASP.NET applies child state and posted values.
            foreach (Panel panel in new[] { rows, copies })
            {
                int count = (int?)ViewState[panel.ID] ?? 0;
                for (int i = 0; i < count; i++) AddRow(panel);
            }
            foreach (int id in (int[])ViewState["BedelKaynaklari"] ?? new int[0]) AddSourceAmount(id);
        }

        public void Open(Tasinmaz source, string reason, bool allowDeferral, DataTable mergeTargets, DataTable mergeSources)
        {
            ViewState["Sebep"] = reason;
            ViewState["Il"] = source.Ili;
            ViewState["Ilce"] = source.Ilcesi;
            ViewState["Adres"] = source.Adres;
            ViewState["Ada"] = source.AdaNo;
            ViewState["Parsel"] = source.ParselNo;
            ViewState["Bolum"] = source.BagimsizBolumNo;
            ViewState["Alan"] = source.Yuzolcumu;
            ViewState["Hisse"] = source.VakifHissesi;
            ViewState["KaynakEdinmeSekli"] = source.EdinmeSekli;
            ViewState.Remove(rows.ID);
            ViewState.Remove(copies.ID);
            rows.Controls.Clear();
            copies.Controls.Clear();
            search.Text = "";
            sourceAmounts.Controls.Clear();
            ViewState.Remove("BedelKaynaklari");
            extraSources.Items.Clear();
            sourcePanel.Visible = Tevhit;
            mode.Items.Clear();
            mode.Items.Add(new ListItem(allowDeferral ? "Hedefi daha sonra seç" : "Hedef türünü seçiniz", ""));
            if (!YalnizTekKopya) mode.Items.Add(new ListItem("Yeni taşınmaz oluştur", "yeni"));
            mode.Items.Add(new ListItem("Taşınmazın kopyasını oluştur", "kopya"));
            existing.Items.Clear();
            if (Tevhit)
            {
                bool active = source.EnvanterdeMi == ProjeConstants.TASINMAZ_ENVANTERDE;
                sourceAmounts.Visible = active;
                sourceLabel.Text = active ? "Tevhit için ek kaynakları ara" : "Tevhitle çıkarılmış kaynakları ara";
                if (mergeSources != null)
                    foreach (DataRow row in mergeSources.Rows)
                        extraSources.Items.Add(new ListItem(HttpUtility.HtmlEncode(Convert.ToString(row["TapuBilgisi"])), Convert.ToString(row["Id"])));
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
            var ids = SelectedSourceIds().ToArray();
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
            foreach (int id in SelectedSourceIds())
            {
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

        private IEnumerable<int> SelectedSourceIds()
        {
            return extraSources.Items.Cast<ListItem>().Where(item => item.Selected).Select(item => int.Parse(item.Value));
        }

        private bool CreatesTarget { get { return mode.SelectedValue == "yeni" || mode.SelectedValue == "kopya"; } }

        private void AddRow(Panel panel)
        {
            bool copy = panel == copies;
            var row = new HedefSatiri(panel.Controls.Count + 1, TasinmazEdinmeKurali.Bul(Sebep), copy, ViewState["KaynakEdinmeSekli"] as string);
            if (copy) row.FillFromSource(ViewState);
            panel.Controls.Add(row);
            row.KonumuAl.Click += (s, e) =>
            {
                row.Il.Text = ViewState["Il"] as string;
                row.Ilce.Text = ViewState["Ilce"] as string;
                row.Adres.Text = ViewState["Adres"] as string;
            };
            ViewState[panel.ID] = panel.Controls.Count;
        }

        protected override void OnPreRender(EventArgs e)
        {
            rows.Visible = mode.SelectedValue == "yeni";
            copies.Visible = mode.SelectedValue == "kopya";
            countLabel.Visible = CreatesTarget;
            countLabel.Text = "Oluşturulacak taşınmaz sayısı: " + ActiveRows.Controls.Count;
            add.Visible = EkHedefEklenebilir;
            remove.Visible = add.Visible && ActiveRows.Controls.Count > 1;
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
            foreach (HedefSatiri row in ActiveRows.Controls)
            {
                var selection = row.Read();
                selection.KaynaktanKopyala = ActiveRows == copies;
                result.Add(selection);
            }
            if (result.Count == 0) throw new ValidationException("En az bir hedef satırı ekleyiniz.");
            return result;
        }

        private sealed class HedefSatiri : Panel, INamingContainer
        {
            private readonly DropDownList edinme = new DropDownList { ID = "Edinme", CssClass = "form-select" };
            private readonly TextBox ada, parsel, bolum, tanim, alan, hisse;
            internal readonly TextBox Il, Ilce, Adres;
            internal readonly Button KonumuAl;

            internal HedefSatiri(int number, TasinmazEdinmeKurali rule, bool copy, string kaynakEdinmeSekli)
            {
                ID = (copy ? "Kopya" : "Hedef") + number;
                GroupingText = number + (copy ? ". taşınmaz kopyası" : ". yeni taşınmaz");
                CssClass = "exit-target";
                foreach (var option in rule.Secenekler)
                    edinme.Items.Add(new ListItem(option.Kosul == null ? option.EdinmeSekli :
                        option.EdinmeSekli + " — " + option.Kosul, option.EdinmeSekli));
                foreach (string sekil in TasinmazEdinmeKurali.EdinmeSekilleri)
                    if (edinme.Items.FindByValue(sekil) == null) edinme.Items.Add(sekil);
                string onerilen = rule.YalnizTekKopya ? kaynakEdinmeSekli?.Trim() : rule.Secenekler[0].EdinmeSekli;
                if (onerilen != null && edinme.Items.FindByValue(onerilen) != null)
                    edinme.SelectedValue = onerilen;
                else
                    edinme.Items.Insert(0, new ListItem("Edinme şeklini seçiniz", ""));
                Controls.Add(new Label { Text = "Edinme şekli", AssociatedControlID = edinme.ID });
                Controls.Add(edinme);
                if (copy)
                    Controls.Add(new LiteralControl("<p class='exit-copy-note'>Ana kaynağın tapu, kullanım ve yapı bilgileri kopyalanır. Aşağıdaki alanları kayıt öncesinde değiştirebilirsiniz. Belgeler ve bağlı kayıtlar kaynakta kalır.</p>"));
                var grid = new Panel { CssClass = "exit-target-fields" };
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
                KonumuAl.Visible = !copy;
            }

            internal void FillFromSource(StateBag state)
            {
                ada.Text = state["Ada"] as string;
                parsel.Text = state["Parsel"] as string;
                bolum.Text = state["Bolum"] as string;
                alan.Text = state["Alan"] as string;
                hisse.Text = state["Hisse"] as string;
                Il.Text = state["Il"] as string;
                Ilce.Text = state["Ilce"] as string;
                Adres.Text = state["Adres"] as string;
            }

            private static TextBox Field(Panel grid, string id, string caption)
            {
                var group = new Panel();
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
