<%@ Page Title="Locations" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="Locations.aspx.cs" Inherits="ParkWise.Web.Admin.Locations" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="h4 mb-3">Parking locations</h2>
    <asp:Label ID="lblMessage" runat="server" Visible="false" />
    <div class="card shadow-sm mb-4">
        <div class="card-body">
            <asp:HiddenField ID="hfLocationId" runat="server" Value="0" />
            <div class="row g-3">
                <div class="col-md-4">
                    <asp:Label runat="server" AssociatedControlID="txtName" Text="Location name" CssClass="form-label" />
                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="100" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" Display="Dynamic" ValidationGroup="loc"
                        ErrorMessage="Name is required." CssClass="text-danger small" />
                </div>
                <div class="col-md-4">
                    <asp:Label runat="server" AssociatedControlID="txtAddress" Text="Address" CssClass="form-label" />
                    <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" MaxLength="300" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtAddress" Display="Dynamic" ValidationGroup="loc"
                        ErrorMessage="Address is required." CssClass="text-danger small" />
                </div>
                <div class="col-md-2">
                    <asp:Label runat="server" AssociatedControlID="txtCity" Text="City" CssClass="form-label" />
                    <asp:TextBox ID="txtCity" runat="server" CssClass="form-control" MaxLength="100" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCity" Display="Dynamic" ValidationGroup="loc"
                        ErrorMessage="City is required." CssClass="text-danger small" />
                </div>
                <div class="col-md-2">
                    <asp:Label runat="server" AssociatedControlID="txtRate" Text="Hourly rate (₹)" CssClass="form-label" />
                    <asp:TextBox ID="txtRate" runat="server" CssClass="form-control" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtRate" Display="Dynamic" ValidationGroup="loc"
                        ErrorMessage="Rate is required." CssClass="text-danger small" />
                    <asp:CompareValidator runat="server" ControlToValidate="txtRate" Operator="DataTypeCheck" Type="Currency"
                        Display="Dynamic" ValidationGroup="loc" ErrorMessage="Enter a number." CssClass="text-danger small" />
                </div>
            </div>
            <div class="form-check my-3">
                <asp:CheckBox ID="chkActive" runat="server" Checked="true" Text="Active (visible to customers)" />
            </div>
            <asp:Button ID="btnSave" runat="server" Text="Add location" CssClass="btn btn-primary" ValidationGroup="loc" OnClick="btnSave_Click" />
            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-outline-secondary" CausesValidation="false" OnClick="btnClear_Click" />
        </div>
    </div>

    <div class="table-responsive">
        <asp:GridView ID="gvLocations" runat="server" AutoGenerateColumns="false" GridLines="None"
            CssClass="table table-striped bg-white" DataKeyNames="LocationId" OnRowCommand="gvLocations_RowCommand">
            <Columns>
                <asp:BoundField DataField="LocationName" HeaderText="Location" />
                <asp:BoundField DataField="Address" HeaderText="Address" />
                <asp:BoundField DataField="City" HeaderText="City" />
                <asp:BoundField DataField="HourlyRate" HeaderText="Rate / hour" DataFormatString="₹{0:N2}" HtmlEncode="false" />
                <asp:CheckBoxField DataField="IsActive" HeaderText="Active" ReadOnly="true" />
                <asp:ButtonField ButtonType="Link" CommandName="EditRow" Text="Edit" />
                <asp:HyperLinkField DataNavigateUrlFields="LocationId" DataNavigateUrlFormatString="ManageSlots.aspx?locationId={0}" Text="Manage slots" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
