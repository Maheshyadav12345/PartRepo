<%@ Page Title="My Vehicles" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="MyVehicles.aspx.cs" Inherits="ParkWise.Web.Customer.MyVehicles" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="h4 mb-3">My vehicles</h2>
    <asp:Label ID="lblMessage" runat="server" Visible="false" />
    <div class="card shadow-sm mb-4">
        <div class="card-body">
            <div class="row g-3 align-items-end">
                <div class="col-md-5">
                    <asp:Label runat="server" AssociatedControlID="txtNumber" Text="Vehicle number" CssClass="form-label" />
                    <asp:TextBox ID="txtNumber" runat="server" CssClass="form-control" MaxLength="20" placeholder="KA01AB1234" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNumber" Display="Dynamic"
                        ErrorMessage="Vehicle number is required." CssClass="text-danger small" />
                </div>
                <div class="col-md-3">
                    <asp:Label runat="server" AssociatedControlID="ddlType" Text="Type" CssClass="form-label" />
                    <asp:DropDownList ID="ddlType" runat="server" CssClass="form-select">
                        <asp:ListItem>Car</asp:ListItem>
                        <asp:ListItem>Bike</asp:ListItem>
                        <asp:ListItem>EV</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-md-2">
                    <asp:Button ID="btnAdd" runat="server" Text="Add vehicle" CssClass="btn btn-primary" OnClick="btnAdd_Click" />
                </div>
            </div>
        </div>
    </div>
    <asp:GridView ID="gvVehicles" runat="server" AutoGenerateColumns="false" GridLines="None"
        CssClass="table table-striped bg-white" EmptyDataText="No vehicles yet. Add one to start booking.">
        <Columns>
            <asp:BoundField DataField="VehicleNumber" HeaderText="Vehicle number" />
            <asp:BoundField DataField="VehicleType" HeaderText="Type" />
        </Columns>
    </asp:GridView>
</asp:Content>
