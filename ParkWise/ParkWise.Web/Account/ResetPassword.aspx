<%@ Page Title="Reset password" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="ResetPassword.aspx.cs" Inherits="ParkWise.Web.Account.ResetPassword" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="row justify-content-center">
        <div class="col-md-5">
            <div class="card shadow-sm">
                <div class="card-body p-4">
                    <h2 class="h4 mb-3">Choose a new password</h2>
                    <asp:Label ID="lblMessage" runat="server" Visible="false" />
                    <asp:Panel ID="pnlForm" runat="server">
                        <div class="mb-3">
                            <asp:Label runat="server" AssociatedControlID="txtPassword" Text="New password (min 8 characters, letters + digits)" CssClass="form-label" />
                            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" MaxLength="100" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" Display="Dynamic"
                                ErrorMessage="Password is required." CssClass="text-danger small" />
                        </div>
                        <div class="mb-3">
                            <asp:Label runat="server" AssociatedControlID="txtConfirm" Text="Confirm new password" CssClass="form-label" />
                            <asp:TextBox ID="txtConfirm" runat="server" CssClass="form-control" TextMode="Password" MaxLength="100" />
                            <asp:CompareValidator runat="server" ControlToValidate="txtConfirm" ControlToCompare="txtPassword"
                                Display="Dynamic" ErrorMessage="Passwords do not match." CssClass="text-danger small" />
                        </div>
                        <asp:Button ID="btnReset" runat="server" Text="Change password" CssClass="btn btn-primary w-100" OnClick="btnReset_Click" />
                    </asp:Panel>
                    <p class="text-center mt-3 mb-0 small"><a href="Login.aspx">Go to sign in</a></p>
                </div>
            </div>
        </div>
    </div>
</asp:Content>