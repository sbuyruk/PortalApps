<%@ Assembly Name="$SharePoint.Project.AssemblyFullName$" %>
<%@ Assembly Name="Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %> 
<%@ Register Tagprefix="SharePoint" Namespace="Microsoft.SharePoint.WebControls" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %> 
<%@ Register Tagprefix="Utilities" Namespace="Microsoft.SharePoint.Utilities" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="asp" Namespace="System.Web.UI" Assembly="System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" %>
<%@ Import Namespace="Microsoft.SharePoint" %> 
<%@ Register Tagprefix="WebPartPages" Namespace="Microsoft.SharePoint.WebPartPages" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="EnvanterdenCikarmaWP.ascx.cs" Inherits="TBYS_WebParts.EnvanterdenCikarmaWP.EnvanterdenCikarmaWP" %>
<style type="text/css">
    .tbys-exit { max-width: 1080px; margin: 1rem auto; color: #253240; }
    .tbys-exit .exit-card { background: white; border: 1px solid #d8dfe5; border-radius: 12px; box-shadow: 0 4px 18px rgba(28, 45, 60, .08); }
    .tbys-exit .exit-header, .tbys-exit .exit-section, .tbys-exit .tbys-hedef-secimi,
    .tbys-exit .exit-actions { padding: 1.25rem clamp(1rem, 3vw, 2rem); }
    .tbys-exit .exit-header { display: flex; align-items: center; justify-content: space-between; gap: 1rem;
        border-top: 4px solid #8a3043; border-radius: 12px 12px 0 0; }
    .tbys-exit .exit-header h2 { margin: 0; color: #253240; font-size: 1.6rem; font-weight: 650; }
    .tbys-exit .exit-close { display: inline-grid; place-items: center; min-width: 40px; min-height: 40px;
        color: #435463; border: 1px solid #cbd5dc; border-radius: 50%; text-decoration: none; font-size: 24px; }
    .tbys-exit .exit-close:hover { background: #eef2f5; }
    .tbys-exit .exit-source { background: #f3f6f8; border-block: 1px solid #dce3e8; }
    .tbys-exit h3, .tbys-exit .exit-picker-title { display: block; margin: 0 0 .85rem;
        font-size: 1.15rem; font-weight: 650; color: #273e50; }
    .tbys-exit .exit-facts, .tbys-exit .exit-fields { display: grid; gap: .85rem 1.25rem; margin: 0; }
    .tbys-exit .exit-facts { grid-template-columns: repeat(auto-fit, minmax(min(100%, 12rem), 1fr)); }
    .tbys-exit .exit-facts dt { font-weight: 600; color: #516271; }
    .tbys-exit .exit-facts dd { margin: .2rem 0 0; overflow-wrap: anywhere; }
    .tbys-exit .exit-fields { grid-template-columns: minmax(0, 2fr) repeat(2, minmax(0, 1fr)); }
    .tbys-exit .exit-notes { grid-column: 1 / -1; }
    .tbys-exit label { display: block; margin-bottom: .3rem; font-weight: 600; }
    .tbys-exit .form-control, .tbys-exit .form-select { width: 100%; max-width: 100%; min-height: 42px; border-radius: 6px; }
    .tbys-exit select.form-select, .tbys-exit select.form-select option { font-size: 18px; line-height: 1.5; }
    .tbys-exit .tbys-hedef-secimi { border-top: 1px solid #dce3e8; }
    .tbys-exit .exit-merge-sources { margin-bottom: 1.25rem; }
    .tbys-exit .exit-count { display: block; margin-top: 1rem; font-weight: 600; }
    .tbys-exit .exit-target { margin: .75rem 0; padding: 1rem; background: #f7f9fa; border: 1px solid #dce3e8; border-radius: 8px; }
    .tbys-exit .exit-target legend { float: none; width: auto; font-size: 1.05rem; font-weight: 650; color: #273e50; }
    .tbys-exit .tbys-hedef-secimi .btn { margin: .5rem .5rem 0 0; }
    .tbys-exit .exit-actions { display: flex; align-items: center; flex-wrap: wrap; gap: .6rem; border-top: 1px solid #dce3e8; }
    .tbys-exit .exit-back { margin-right: auto; }
    .tbys-exit :focus-visible { outline: 3px solid #24699c; outline-offset: 2px; }
    @media (max-width: 700px) {
        .tbys-exit .exit-fields { grid-template-columns: 1fr; }
        .tbys-exit .exit-actions .btn { flex: 1 1 9rem; }
    }
</style>
<script type="text/javascript">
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
                <section class="exit-section exit-source">
                    <h3>Kaynak taşınmaz <asp:Label ID="IdLbl" runat="server" /></h3>
                    <dl class="exit-facts">
                        <div><dt>Tapu bilgileri</dt><dd><asp:Label ID="AdiLbl" runat="server" /></dd></div>
                        <div><dt>Kullanım ve mülkiyet</dt><dd><asp:Label ID="KullanimSekliLbl" runat="server" /></dd></div>
                        <div><dt>İlçe / İl</dt><dd><asp:Label ID="Il_IlceLbl" runat="server" /></dd></div>
                        <div><dt>Adres</dt><dd><asp:Label ID="AdresLbl" runat="server" /></dd></div>
                    </dl>
                </section>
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
                <asp:PlaceHolder ID="HedefSecimAlani" runat="server" OnInit="HedefSecimAlani_Init" />
                <div class="exit-actions">
                    <asp:LinkButton ID="BackBtn" CssClass="btn btn-outline-secondary exit-back" runat="server" Text="Geri" OnClick="BackBtn_Click" />
                    <asp:LinkButton ID="HedefSecBtn" CssClass="btn btn-outline-primary" runat="server" Text="Hedefleri seç" CausesValidation="false" OnClick="HedefSecBtn_Click" Visible="false" />
                    <asp:LinkButton ID="EnvanterdenCikarBtn" CssClass="btn btn-danger" runat="server" Text="Envanterden çıkar" OnClick="EnvanterdenCikarBtn_Click" />
                    <asp:LinkButton ID="UpdateBtn" CssClass="btn btn-primary" runat="server" Text="Güncelle" OnClick="UpdateBtn_Click" />
                </div>
            </div>
            <div class="modal" id="ModalOnayDiv" role="dialog" aria-labelledby="tbysCikisOnayBasligi" tabindex="-1">
                <div class="modal-dialog modal-dialog-centered">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h2 class="modal-title fs-5" id="tbysCikisOnayBasligi">Envanterden çıkışı onayla</h2>
                        </div>
                        <div class="modal-body">
                            <asp:Label ID="MesajLbl" runat="server" Text="Envanterden çıkarmayı onaylıyor musunuz?" />
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Vazgeç</button>
                            <asp:LinkButton CssClass="btn btn-danger" ID="EnvanterdenCikarNowBtn" runat="server" Text="Envanterden çıkar" OnClientClick="CloseModal();" OnClick="EnvanterdenCikarNowBtn_Click" Visible="false" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>
