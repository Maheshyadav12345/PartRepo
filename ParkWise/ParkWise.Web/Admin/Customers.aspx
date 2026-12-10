<%@ Page Title="Customers" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="Customers.aspx.cs" Inherits="ParkWise.Web.Admin.Customers" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="h4 mb-3">Customers</h2>
    <asp:Label ID="lblMessage" runat="server" Visible="false" />
    <div class="table-responsive">
        <asp:GridView ID="gvCustomers" runat="server" AutoGenerateColumns="false" GridLines="None"
            CssClass="table table-striped bg-white" DataKeyNames="UserId,IsActive"
            EmptyDataText="No customers registered yet." OnRowCommand="gvCustomers_RowCommand">
            <Columns>
                <asp:BoundField DataField="FullName" HeaderText="Name" />
                <asp:BoundField DataField="Email" HeaderText="Email" />
                <asp:BoundField DataField="Phone" HeaderText="Phone" />
                <asp:BoundField DataField="CreatedAt" HeaderText="Registered" DataFormatString="{0:dd MMM yyyy}" HtmlEncode="false" />
                <asp:CheckBoxField DataField="IsActive" HeaderText="Active" ReadOnly="true" />
                <asp:ButtonField ButtonType="Link" CommandName="ToggleActive" Text="Activate / Deactivate" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
