<%@ Page Title="Register" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="ParkWise.Web.Account.Register" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="row justify-content-center">
        <div class="col-md-6">
            <div class="card shadow-sm">
                <div class="card-body p-4">
                    <h2 class="h4 mb-3">Create your customer account</h2>
                    <asp:Label ID="lblMessage" runat="server" Visible="false" />
                    <div class="mb-3">
                        <asp:Label runat="server" AssociatedControlID="txtName" Text="Full name" CssClass="form-label" />
                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="100" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" Display="Dynamic"
                            ErrorMessage="Full name is required." CssClass="text-danger small" />
                    </div>
                    <div class="mb-3">
                        <asp:Label runat="server" AssociatedControlID="txtEmail" Text="Email" CssClass="form-label" />
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" MaxLength="150" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" Display="Dynamic"
                            ErrorMessage="Email is required." CssClass="text-danger small" />
                    </div>
                    <div class="mb-3">
                        <asp:Label runat="server" AssociatedControlID="txtPhone" Text="Phone (optional)" CssClass="form-label" />
                        <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" TextMode="Phone" MaxLength="15" />
                    </div>
                    <div class="mb-3">
                        <asp:Label runat="server" AssociatedControlID="txtPassword" Text="Password (min 8 characters, letters + digits)" CssClass="form-label" />
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" MaxLength="100" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" Display="Dynamic"
                            ErrorMessage="Password is required." CssClass="text-danger small" />
                    </div>
                    <div class="mb-3">
                        <asp:Label runat="server" AssociatedControlID="txtConfirm" Text="Confirm password" CssClass="form-label" />
                        <asp:TextBox ID="txtConfirm" runat="server" CssClass="form-control" TextMode="Password" MaxLength="100" />
                        <asp:CompareValidator runat="server" ControlToValidate="txtConfirm" ControlToCompare="txtPassword"
                            Display="Dynamic" ErrorMessage="Passwords do not match." CssClass="text-danger small" />
                    </div>
                    <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="btn btn-primary w-100" OnClick="btnRegister_Click" />
                    <p class="text-center mt-3 mb-0 small">Already registered? <a href="Login.aspx">Sign in</a></p>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
