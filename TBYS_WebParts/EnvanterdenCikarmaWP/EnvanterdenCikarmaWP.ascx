<%@ Assembly Name="$SharePoint.Project.AssemblyFullName$" %>
<%@ Assembly Name="Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %> 
<%@ Register Tagprefix="SharePoint" Namespace="Microsoft.SharePoint.WebControls" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %> 
<%@ Register Tagprefix="Utilities" Namespace="Microsoft.SharePoint.Utilities" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="asp" Namespace="System.Web.UI" Assembly="System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" %>
<%@ Import Namespace="Microsoft.SharePoint" %> 
<%@ Register Tagprefix="WebPartPages" Namespace="Microsoft.SharePoint.WebPartPages" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="EnvanterdenCikarmaWP.ascx.cs" Inherits="TBYS_WebParts.EnvanterdenCikarmaWP.EnvanterdenCikarmaWP" %>
<style type="text/css">
    .tbys-exit { max-width: 1180px; margin: 16px auto; color: #192f42; font: 16px/1.5 "Segoe UI", Arial, sans-serif; }
    .tbys-exit .exit-card { background: #fff; border: 1px solid #cbd6da; border-radius: 14px; box-shadow: 0 6px 24px rgba(28, 52, 68, .09); }
    .tbys-exit .exit-header { display: flex; align-items: center; justify-content: space-between; gap: 16px;
        padding: 18px 26px; background: #173b4d; color: #fff; border-radius: 13px 13px 0 0; }
    .tbys-exit .exit-header h2 { margin: 0; color: inherit; font: 600 25px/1.25 "Segoe UI", Arial, sans-serif; }
    .tbys-exit .exit-close { display: grid; place-items: center; flex: none; width: 38px; height: 38px;
        color: white; border: 1px solid #71909c; border-radius: 8px; text-decoration: none; font-size: 23px; }
    .tbys-exit .exit-close:hover { color: white; background: #305467; }
    .tbys-exit .exit-body { display: grid; grid-template-columns: minmax(210px, 26%) minmax(0, 1fr); }
    .tbys-exit .exit-source { background: #eef4f4; border-right: 1px solid #d4dfe0; padding: 25px 22px; }
    .tbys-exit h3, .tbys-exit .exit-picker-title { display: block; margin: 0 0 16px; color: #173b4d; font-size: 20px; font-weight: 650; }
    .tbys-exit .exit-source h3 { display: flex; flex-wrap: wrap; align-items: baseline; gap: 8px; }
    .tbys-exit .exit-source h3 span { color: #366677; font-size: 16px; font-variant-numeric: tabular-nums; }
    .tbys-exit .exit-facts { display: grid; gap: 15px; margin: 0; }
    .tbys-exit .exit-facts dt { color: #4c636e; font-size: 14px; font-weight: 600; }
    .tbys-exit .exit-facts dd { margin: 3px 0 0; font-size: 16px; overflow-wrap: anywhere; }
    .tbys-exit .exit-facts > div:first-child { padding-bottom: 13px; border-bottom: 1px solid #cad8d9; }
    .tbys-exit .exit-facts > div:first-child dd { font-size: 18px; font-weight: 600; }
    .tbys-exit .exit-work { min-width: 0; }
    .tbys-exit .exit-section:not(.exit-source), .tbys-exit .tbys-hedef-secimi { padding: 24px clamp(16px, 2.5vw, 30px); }
    .tbys-exit .exit-fields { display: grid; grid-template-columns: minmax(0, 2fr) repeat(2, minmax(0, 1fr)); gap: 14px; }
    .tbys-exit .exit-notes { grid-column: 1 / -1; }
    .tbys-exit .exit-links { border-top: 1px solid #d4dfe0; }
    .tbys-exit .exit-links th { color: #304956; background: #eef4f4; white-space: nowrap; }
    .tbys-exit .exit-links td { overflow-wrap: anywhere; }
    .tbys-exit .exit-links td:first-child, .tbys-exit .exit-links td:last-child { white-space: nowrap; }
    .tbys-exit label { display: block; margin-bottom: 5px; color: #304956; font-size: 15px; font-weight: 600; }
    .tbys-exit .form-control, .tbys-exit .form-select { box-sizing: border-box; width: 100%; max-width: 100%; min-height: 42px;
        padding: 7px 11px; border: 1px solid #aebfc7; border-radius: 7px; font: inherit; background-color: white; color: #1a3442; }
    .tbys-exit select.form-select { padding-right: 32px; }
    .tbys-exit select.form-select, .tbys-exit select.form-select option { font-size: 18px; }
    .tbys-exit .form-control:disabled, .tbys-exit .form-select:disabled, .tbys-exit textarea[readonly] { background-color: #f0f3f4; }
    .tbys-exit .tbys-hedef-secimi { border-top: 1px solid #d4dfe0; }
    .tbys-exit .exit-merge-sources { margin-bottom: 20px; }
    .tbys-exit .exit-source-list { max-height: 225px; overflow: auto; margin: 6px 0; padding: 0;
        background: #fff; border: 1px solid #cad6d9; border-radius: 7px; list-style: none; }
    .tbys-exit .exit-source-list li { display: flex; align-items: baseline; gap: 10px; padding: 7px 12px; }
    .tbys-exit .exit-source-list li[hidden] { display: none; }
    .tbys-exit .exit-source-list li + li { border-top: 1px solid #e5ebed; }
    .tbys-exit .exit-source-list label { flex: 1; margin: 0; font-weight: 400; cursor: pointer; }
    .tbys-exit .exit-search-status, .tbys-exit .exit-copy-note, .tbys-exit .exit-count { display: block; margin: 8px 0; color: #48616d; font-size: 14px; }
    .tbys-exit .exit-target { margin: 12px 0; padding: 18px; border: 1px solid #c5d6da; border-left: 4px solid #447c83;
        border-radius: 8px; background: #f7faf9; }
    .tbys-exit .exit-target fieldset { min-width: 0; margin: 0; padding: 0; border: 0; }
    .tbys-exit .exit-target legend { float: none; width: auto; margin-bottom: 13px; padding: 0; color: #254955; font-size: 18px; font-weight: 650; }
    .tbys-exit .exit-target-fields { display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); gap: 12px; margin-top: 16px; }
    .tbys-exit .tbys-hedef-secimi .btn { margin: 8px 6px 0 0; }
    .tbys-exit .btn { min-height: 40px; padding: 8px 15px; border-radius: 7px; font-size: 15px; font-weight: 600; }
    .tbys-exit .btn-danger { color: #fff; background: #963348; border-color: #963348; }
    .tbys-exit .btn-danger:hover { background: #79283a; }
    .tbys-exit .exit-actions { display: flex; align-items: center; flex-wrap: wrap; gap: 10px; padding: 16px 24px; border-top: 1px solid #d4dfe0; }
    .tbys-exit .exit-back { margin-right: auto; }
    .tbys-exit :focus-visible { outline: 3px solid #26728e; outline-offset: 2px; }
    @media (max-width: 850px) {
        .tbys-exit .exit-body { grid-template-columns: 1fr; }
        .tbys-exit .exit-source { border: 0; border-bottom: 1px solid #d4dfe0; }
        .tbys-exit .exit-facts { grid-template-columns: repeat(2, minmax(0, 1fr)); }
        .tbys-exit .exit-facts > div:first-child { border: 0; padding: 0; }
    }
    @media (max-width: 600px) {
        .tbys-exit .exit-fields, .tbys-exit .exit-target-fields, .tbys-exit .exit-facts { grid-template-columns: 1fr; }
        .tbys-exit .exit-actions .btn { flex: 1 1 125px; }
    }
</style>
<script type="text/javascript">
    (function () {
        function searchText(text) {
            return text.toLocaleLowerCase('tr-TR').replace(/ı/g, 'i')
                .normalize('NFD').replace(/[\u0300-\u036f]/g, '');
        }
        function bindSourceSearch() {
            document.querySelectorAll('.tbys-exit .exit-merge-sources, .tbys-exit .exit-target-search').forEach(function (panel) {
                var input = panel.querySelector('.exit-search');
                if (!input || input.dataset.bound) return;
                input.dataset.bound = '1';
                var status = panel.querySelector('.exit-search-status');
                var entries = Array.from(panel.querySelectorAll('.exit-source-list li'), function (li) {
                    return { row: li, text: searchText(li.textContent), box: li.querySelector('input') };
                });
                function filter() {
                    var words = searchText(input.value.trim()).split(/\s+/);
                    var visible = 0, selected = 0;
                    entries.forEach(function (entry) {
                        var matches = words.every(function (word) { return entry.text.indexOf(word) >= 0; });
                        entry.row.hidden = !matches;
                        if (matches) visible++;
                        if (entry.box.checked) selected++;
                    });
                    var kind = panel.classList.contains('exit-target-search') ? 'hedef' : 'kaynak';
                    status.textContent = (visible ? visible + ' ' + kind + ' gösteriliyor' : 'Eşleşen ' + kind + ' bulunamadı') +
                        ' · ' + selected + ' seçili';
                }
                input.addEventListener('input', filter);
                input.addEventListener('keydown', function (event) {
                    if (event.key === 'Enter') event.preventDefault();
                });
                panel.addEventListener('change', filter);
                filter();
            });
        }
        if (window.Sys && Sys.Application) Sys.Application.add_load(bindSourceSearch);
        else document.addEventListener('DOMContentLoaded', bindSourceSearch);
    })();
    function OpenModal() {
        var myModalInstance = bootstrap.Modal.getOrCreateInstance(document.getElementById('ModalOnayDiv'));
        myModalInstance.show();
    }
    function CloseModal() {
        var myModalInstance = bootstrap.Modal.getOrCreateInstance(document.getElementById('ModalOnayDiv'));
        myModalInstance.hide();
    }
</script>
<div id="MainPanel" class="tbys-exit" runat="server">
    <asp:UpdatePanel runat="server" ID="UpdatePanel" UpdateMode="Conditional">
        <ContentTemplate>
            <div id="BagisciMainPanel" class="exit-card" runat="server">
                <div class="exit-header" id="CardHeader" runat="server">
                    <h2><asp:Label ID="TitleLbl" runat="server" Text="Envanterden Çıkarma" /></h2>
                    <asp:LinkButton ID="CloseBtn" CssClass="exit-close" runat="server" aria-label="Formu kapat" ToolTip="Formu kapat" OnClick="CloseBtn_Click">&times;</asp:LinkButton>
                </div>
                <div class="exit-body">
                    <aside class="exit-section exit-source" aria-label="Kaynak taşınmaz">
                        <h3>Kaynak taşınmaz <asp:Label ID="IdLbl" runat="server" /></h3>
                        <dl class="exit-facts">
                            <div><dt>Tapu bilgileri</dt><dd><asp:Label ID="AdiLbl" runat="server" /></dd></div>
                            <div><dt>Kullanım ve mülkiyet</dt><dd><asp:Label ID="KullanimSekliLbl" runat="server" /></dd></div>
                            <div><dt>İlçe / İl</dt><dd><asp:Label ID="Il_IlceLbl" runat="server" /></dd></div>
                            <div><dt>Adres</dt><dd><asp:Label ID="AdresLbl" runat="server" /></dd></div>
                        </dl>
                        <p class="mt-3 mb-0"><a href="/_layouts/15/TBYS_WebParts/Kilavuzlar/EnvanterdenCikarmaKilavuzu.pdf" target="_blank" rel="noopener noreferrer" title="Kılavuzu yeni sekmede aç">Envanterden çıkarma kılavuzu (PDF)</a></p>
                    </aside>
                    <div class="exit-work">
                        <section class="exit-section">
                            <h3>Çıkış bilgileri</h3>
                            <div class="exit-fields">
                                <div>
                                    <asp:Label runat="server" AssociatedControlID="CikarmaSebebiDDL" Text="Çıkarma sebebi" />
                                    <asp:DropDownList ID="CikarmaSebebiDDL" runat="server" AutoPostBack="true" OnSelectedIndexChanged="CikarmaSebebiDegisti" CssClass="form-select" />
                                </div>
                                <div>
                                    <asp:Label runat="server" AssociatedControlID="BedelTxt" Text="Çıkış bedeli" />
                                    <input runat="server" type="text" id="BedelTxt" name="BedelTxt" class="form-control input-money text-end" />
                                </div>
                                <div>
                                    <asp:Label runat="server" AssociatedControlID="EnvanterdenCikmaTarTxt" Text="Çıkarma tarihi" />
                                    <input runat="server" type="text" id="EnvanterdenCikmaTarTxt" name="EnvanterdenCikmaTarTxt" class="form-control DateTimePickerV1 input-date" placeholder="gg.aa.yyyy" />
                                </div>
                                <div class="exit-notes">
                                    <asp:Label runat="server" AssociatedControlID="AciklamaTxt" Text="Açıklama" />
                                    <asp:TextBox ID="AciklamaTxt" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" ToolTip="Envanterden çıkarmaya dair ayrıntılı bilgi" />
                                </div>
                            </div>
                        </section>
                        <asp:Panel ID="BagliHedeflerPanel" runat="server" CssClass="exit-section exit-links" Visible="false">
                            <h3>Bağlı hedefler</h3>
                            <div class="table-responsive">
                                <asp:GridView ID="BagliHedefler" runat="server" AutoGenerateColumns="false" GridLines="None"
                                    CssClass="table align-middle mb-0" DataKeyNames="BaglantiId,HedefTasinmazId" OnRowCommand="BagliHedefler_RowCommand">
                                    <Columns>
                                        <asp:BoundField HeaderText="Hedef" DataField="HedefTasinmazId" DataFormatString="#{0}" />
                                        <asp:BoundField HeaderText="Edinme nedeni" DataField="EdinmeSekli" NullDisplayText="—" />
                                        <asp:BoundField HeaderText="Adres" DataField="Adres" NullDisplayText="—" />
                                        <asp:ButtonField HeaderText="İşlem" Text="Ayır" CommandName="HedefAyir" ButtonType="Link"
                                            CausesValidation="false" ControlStyle-CssClass="btn btn-outline-danger" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <p class="exit-copy-note">Ayırma işlemi yalnızca seçilen hedefin bu taşınmazla bağlantısını kaldırır. Taşınmaz kartları ve bağış kayıtları korunur.</p>
                        </asp:Panel>
                        <asp:PlaceHolder ID="HedefSecimAlani" runat="server" OnInit="HedefSecimAlani_Init" />
                    </div>
                </div>
                <div class="exit-actions">
                    <asp:LinkButton ID="BackBtn" CssClass="btn btn-outline-secondary exit-back" runat="server" Text="Geri" OnClick="BackBtn_Click" />
                    <asp:LinkButton ID="HedefSecBtn" CssClass="btn btn-outline-primary" runat="server" Text="Hedefleri seç" CausesValidation="false" OnClick="HedefSecBtn_Click" Visible="false" />
                    <asp:LinkButton ID="EnvanterdenCikarBtn" CssClass="btn btn-danger" runat="server" Text="Envanterden çıkar" OnClick="EnvanterdenCikarBtn_Click" />
                    <asp:Label ID="EnvantereAlEngelLbl" runat="server" CssClass="text-muted" Visible="false" Text="Bağlı hedefi olan taşınmaz yeniden envantere alınamaz." />
                    <asp:LinkButton ID="EnvantereAlBtn" CssClass="btn btn-outline-success" runat="server" Text="Yeniden envantere al" CausesValidation="false" Visible="false" OnClick="EnvantereAlBtn_Click" />
                    <asp:LinkButton ID="UpdateBtn" CssClass="btn btn-primary" runat="server" Text="Güncelle" OnClick="UpdateBtn_Click" />
                </div>
            </div>
            <div class="modal" id="ModalOnayDiv" role="dialog" aria-labelledby="tbysCikisOnayBasligi" tabindex="-1">
                <div class="modal-dialog modal-dialog-centered">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h2 class="modal-title fs-5" id="tbysCikisOnayBasligi">
                                <asp:Label ID="OnayBasligiLbl" runat="server" Text="Envanterden çıkışı onayla" />
                            </h2>
                        </div>
                        <div class="modal-body">
                            <asp:Label ID="MesajLbl" runat="server" Text="Envanterden çıkarmayı onaylıyor musunuz?" />
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Vazgeç</button>
                            <asp:LinkButton CssClass="btn btn-danger" ID="HedefAyirOnayBtn" runat="server" Text="Hedefi ayır" CausesValidation="false" OnClientClick="CloseModal();" OnClick="HedefAyirOnayBtn_Click" Visible="false" />
                            <asp:LinkButton CssClass="btn btn-success" ID="EnvantereAlOnayBtn" runat="server" Text="Envantere al" CausesValidation="false" OnClientClick="CloseModal();" OnClick="EnvantereAlOnayBtn_Click" Visible="false" />
                            <asp:LinkButton CssClass="btn btn-danger" ID="EnvanterdenCikarNowBtn" runat="server" Text="Envanterden çıkar" OnClientClick="CloseModal();" OnClick="EnvanterdenCikarNowBtn_Click" Visible="false" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>
