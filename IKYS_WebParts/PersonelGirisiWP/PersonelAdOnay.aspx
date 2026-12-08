<%@ Page Language="C#" DynamicMasterPageFile="~masterurl/default.master"
    Inherits="IKYS_WebParts.PersonelGirisiWP.PersonelAdOnay, $SharePoint.Project.AssemblyFullName$" %>
<asp:Content ContentPlaceHolderID="PlaceHolderPageTitle" runat="server">Personel AD hesabı onayı</asp:Content>
<asp:Content ContentPlaceHolderID="PlaceHolderMain" runat="server">
    <h2>Personel AD hesabı onayı</h2>
    <p><asp:Literal ID="OnayDurumu" Mode="Encode" runat="server" /></p>
    <asp:Button ID="OnayBtn" runat="server" Visible="false" Text="AD hesabını açtığımı onaylıyorum"
        CausesValidation="false" OnClick="OnayBtn_Click" />
</asp:Content>
