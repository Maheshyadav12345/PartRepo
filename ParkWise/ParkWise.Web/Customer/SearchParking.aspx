<%@ Page Title="Find Parking" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="SearchParking.aspx.cs" Inherits="ParkWise.Web.Customer.SearchParking" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="h4 mb-3">Find parking</h2>
    <asp:Label ID="lblMessage" runat="server" Visible="false" />
    <div class="card shadow-sm mb-4">
        <div class="card-body">
            <div class="row g-3 align-items-end">
                <div class="col-md-3">
                    <asp:Label runat="server" AssociatedControlID="ddlCity" Text="City" CssClass="form-label" />
                    <asp:DropDownList ID="ddlCity" runat="server" CssClass="form-select" />
                </div>
                <div class="col-md-3">
                    <asp:Label runat="server" AssociatedControlID="txtStart" Text="Arrive" CssClass="form-label" />
                    <asp:TextBox ID="txtStart" runat="server" TextMode="DateTimeLocal" CssClass="form-control" />
                </div>
                <div class="col-md-3">
                    <asp:Label runat="server" AssociatedControlID="txtEnd" Text="Leave" CssClass="form-label" />
                    <asp:TextBox ID="txtEnd" runat="server" TextMode="DateTimeLocal" CssClass="form-control" />
                </div>
                <div class="col-md-2">
                    <asp:Label runat="server" AssociatedControlID="ddlSlotType" Text="Slot type" CssClass="form-label" />
                    <asp:DropDownList ID="ddlSlotType" runat="server" CssClass="form-select">
                        <asp:ListItem Value="">Any</asp:ListItem>
                        <asp:ListItem>Car</asp:ListItem>
                        <asp:ListItem>Bike</asp:ListItem>
                        <asp:ListItem>EV</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-md-1">
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary w-100" OnClick="btnSearch_Click" />
                </div>
            </div>
        </div>
    </div>

    <asp:GridView ID="gvLocations" runat="server" AutoGenerateColumns="false" GridLines="None"
        CssClass="table table-striped bg-white" DataKeyNames="LocationId,LocationName"
        EmptyDataText="No parking locations found." OnRowCommand="gvLocations_RowCommand">
        <Columns>
            <asp:BoundField DataField="LocationName" HeaderText="Location" />
            <asp:BoundField DataField="Address" HeaderText="Address" />
            <asp:BoundField DataField="City" HeaderText="City" />
            <asp:BoundField DataField="HourlyRate" HeaderText="Rate / hour" DataFormatString="₹{0:N2}" HtmlEncode="false" />
            <asp:BoundField DataField="AvailableSlots" HeaderText="Free slots" />
            <asp:BoundField DataField="TotalSlots" HeaderText="Total" />
            <asp:ButtonField ButtonType="Link" CommandName="ViewSlots" Text="View slots" ControlStyle-CssClass="btn btn-sm btn-outline-primary" />
        </Columns>
    </asp:GridView>

    <asp:Panel ID="pnlSlots" runat="server" Visible="false" CssClass="mt-4">
        <h3 class="h5">Available slots at <asp:Label ID="lblSelectedLocation" runat="server" /></h3>
        <asp:GridView ID="gvSlots" runat="server" AutoGenerateColumns="false" GridLines="None"
            CssClass="table table-striped bg-white" DataKeyNames="SlotId"
            EmptyDataText="No free slots for this time range." OnRowCommand="gvSlots_RowCommand">
            <Columns>
                <asp:BoundField DataField="SlotNumber" HeaderText="Slot" />
                <asp:BoundField DataField="SlotType" HeaderText="Type" />
                <asp:ButtonField ButtonType="Link" CommandName="BookSlot" Text="Book this slot" ControlStyle-CssClass="btn btn-sm btn-success" />
            </Columns>
        </asp:GridView>
    </asp:Panel>
</asp:Content>
