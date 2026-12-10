<%@ Page Title="Access denied" Language="C#" MasterPageFile="~/MasterPage.master" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="alert alert-warning">
        <h4 class="alert-heading">Access denied</h4>
        <p class="mb-0">Your account does not have permission to open that page.
            <a href="Default.aspx">Go to your home page</a>.</p>
    </div>
</asp:Content>
