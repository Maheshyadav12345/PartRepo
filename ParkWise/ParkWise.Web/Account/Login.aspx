<%@ Page Title="Login" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ParkWise.Web.Account.Login" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="row justify-content-center">
        <div class="col-md-5">
            <div class="card shadow-sm">
                <div class="card-body p-4">
                    <h2 class="h4 mb-3">Sign in to ParkWise</h2>
                    <asp:Label ID="lblMessage" runat="server" Visible="false" />
                    <div class="mb-3">
                        <asp:Label runat="server" AssociatedControlID="txtEmail" Text="Email" CssClass="form-label" />
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" MaxLength="150" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" Display="Dynamic"
                            ErrorMessage="Email is required." CssClass="text-danger small" />
                    </div>
                    <div class="mb-3">
                        <asp:Label runat="server" AssociatedControlID="txtPassword" Text="Password" CssClass="form-label" />
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" MaxLength="100" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" Display="Dynamic"
                            ErrorMessage="Password is required." CssClass="text-danger small" />
                    </div>
                    <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn btn-primary w-100" OnClick="btnLogin_Click" />
                    <p class="text-center mt-2 mb-0 small"><a href="ForgotPassword.aspx">Forgot password?</a></p>
                    <p class="text-center mt-3 mb-0 small">New customer? <a href="Register.aspx">Create an account</a></p>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
