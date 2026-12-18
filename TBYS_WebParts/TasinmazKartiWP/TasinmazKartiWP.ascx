<%@ Assembly Name="$SharePoint.Project.AssemblyFullName$" %>
<%@ Assembly Name="Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %> 
<%@ Register Tagprefix="SharePoint" Namespace="Microsoft.SharePoint.WebControls" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %> 
<%@ Register Tagprefix="Utilities" Namespace="Microsoft.SharePoint.Utilities" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="asp" Namespace="System.Web.UI" Assembly="System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" %>
<%@ Import Namespace="Microsoft.SharePoint" %> 
<%@ Register Tagprefix="WebPartPages" Namespace="Microsoft.SharePoint.WebPartPages" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="TasinmazKartiWP.ascx.cs" Inherits="TBYS_WebParts.TasinmazKartiWP.TasinmazKartiWP" %>
<style>
    /*@media all and (min-width:576px)*/
    .card-columns {
        -webkit-column-count: 4;
        -moz-column-count: 4;
        column-count: 4;
        -webkit-column-gap: 1.25rem;
        -moz-column-gap: 1.25rem;
        column-gap: 1.25rem;
    }
    .tbys-kart-gecmisi ul { padding-left: 1.25rem; border-left: 1px solid #afc5cb; }
    .tbys-kart-gecmisi li { margin-block: .4rem; overflow-wrap: anywhere; }
    .tbys-kart-gecmisi .lineage-method { display: block; color: #465b66; }
</style>
<script type="text/javascript">
    //excele export ettikten donup sonra kalmasın diye
    function setFormSubmitToFalse() {
        setTimeout(function () { _spFormOnSubmitCalled = false; }, 3000);
        return true;
    }
</script>

<div class="container shadow">
    <asp:UpdatePanel ID="TableUpdatePanel" runat="server">
        <ContentTemplate>
            <div class="card">
                <div class="card-header" id="CardHeader" runat="server">
                    <asp:LinkButton ID="CloseBtn" class="close" runat="server" OnClick="CloseBtn_Click">&times;</asp:LinkButton>
                    <h3 class="mb-2">
                        <asp:Label CssClass="col-form-label text-danger fw-bold mb-1" ID="TitleLbl" runat="server" Text="Taşınmaz Kartı "></asp:Label>
                        <asp:Label CssClass="col-form-label text-white" ID="IdLbl" runat="server"></asp:Label>
                        <asp:Label CssClass="col-form-label " ID="AdiLbl" runat="server"></asp:Label>
                    </h3>
                </div>
                <div class="card-body" id="MainCardDiv" runat="server">
                    <div class="table border-bottom">
                        <asp:Table ID="BagisciBilgileriTable" runat="server" CssClass="table table-sm table-hover table-bordered">
                        </asp:Table>
                    </div>
                    <div class="table border-bottom">
                        <asp:Table ID="TasinmazBilgileriTable" runat="server" CssClass="table table-sm table-hover table-bordered">
                        </asp:Table>
                    </div>
                    <asp:Panel ID="DonusumGecmisiPanel" runat="server" Visible="false" CssClass="tbys-kart-gecmisi border rounded p-3 mb-3">
                        <h3 class="h5">Taşınmazın Dönüşüm Geçmişi</h3>
                        <div class="border-bottom pb-2 mb-3">
                            <asp:PlaceHolder ID="GecmisMerkez" runat="server" EnableViewState="false" />
                        </div>
                        <div class="row">
                            <section class="col-12 col-md-6">
                                <h4 class="h6">Önceki taşınmazlar</h4>
                                <asp:PlaceHolder ID="GecmisKaynaklar" runat="server" EnableViewState="false" />
                            </section>
                            <section class="col-12 col-md-6">
                                <h4 class="h6">Sonraki taşınmazlar</h4>
                                <asp:PlaceHolder ID="GecmisHedefler" runat="server" EnableViewState="false" />
                            </section>
                        </div>
                    </asp:Panel>

                    <div class="table border-bottom">
                        <asp:Table ID="KiraciBilgileriTable" runat="server" CssClass="table table-sm table-hover table-bordered">
                        </asp:Table>
                    </div>
                    <div class="table border-bottom">
                        <asp:Table ID="OnarimTable" runat="server" CssClass="table table-sm table-hover table-bordered">
                        </asp:Table>
                    </div>
                     <div class="table border-bottom">
                        <asp:Table ID="ResimTable" runat="server" CssClass="table" CellPadding="3">
                        </asp:Table>
                    </div>
                </div>
                <div class="card-footer">
                    <a id="EmlakBeyaniDosyaLnk" runat="server" class="btn btn-outline-primary" data-fancybox data-type="pdf" data-width="960" data-height="720" href="#">Emlak Beyanı 
                    </a>
                    <a id="YapiKayitDosyaLnk" runat="server" class="btn btn-outline-primary" data-fancybox data-type="pdf" data-width="960" data-height="720" href="#">Yapı Kayıt Belgesi 
                    </a>
                    <asp:LinkButton CssClass="btn btn-outline-success float-end" ID="ExcelBtn" ClientIDMode="Static" runat="server" Text="Excele Aktar" OnClick="ExcelBtn_Click" OnClientClick="javascript:setFormSubmitToFalse()" />
                    <asp:LinkButton CssClass="btn btn-outline-secondary float-end" ID="TasinmazListesiBtn" runat="server" Text="Taşınmaz Listesi" CausesValidation="false" OnClick="TasinmazListesiBtn_Click" />
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>
