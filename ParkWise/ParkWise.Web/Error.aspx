<%@ Page Title="Something went wrong" Language="C#" MasterPageFile="~/MasterPage.master" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="alert alert-danger">
        <h4 class="alert-heading">Something went wrong</h4>
        <p class="mb-0">An unexpected error occurred and has been logged. Please try again, or
            <a href="Default.aspx">return to the home page</a>.</p>
    </div>
</asp:Content>
