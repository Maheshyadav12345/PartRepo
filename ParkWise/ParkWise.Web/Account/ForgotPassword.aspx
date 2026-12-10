<%@ Page Title="Forgot password" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="ForgotPassword.aspx.cs" Inherits="ParkWise.Web.Account.ForgotPassword" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="row justify-content-center">
        <div class="col-md-5">
            <div class="card shadow-sm">
                <div class="card-body p-4">
                    <h2 class="h4 mb-3">Forgot your password?</h2>
                    <p class="text-muted small">Enter your account email. If it exists, we will send a link to choose a new password.</p>
                    <asp:Label ID="lblMessage" runat="server" Visible="false" />
                    <div class="mb-3">
                        <asp:Label runat="server" AssociatedControlID="txtEmail" Text="Email" CssClass="form-label" />
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" MaxLength="150" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" Display="Dynamic"
                            ErrorMessage="Email is required." CssClass="text-danger small" />
                    </div>
                    <asp:Button ID="btnSend" runat="server" Text="Send reset link" CssClass="btn btn-primary w-100" OnClick="btnSend_Click" />
                    <p class="text-center mt-3 mb-0 small"><a href="Login.aspx">Back to sign in</a></p>
                </div>
            </div>
        </div>
    </div>
</asp:Content>