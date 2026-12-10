<%@ Page Title="All Reservations" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="Reservations.aspx.cs" Inherits="ParkWise.Web.Admin.Reservations" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="h4 mb-3">All reservations</h2>
    <asp:Label ID="lblMessage" runat="server" Visible="false" />
    <div class="card shadow-sm mb-4">
        <div class="card-body">
            <div class="row g-3 align-items-end">
                <div class="col-md-3">
                    <asp:Label runat="server" AssociatedControlID="txtFrom" Text="From date" CssClass="form-label" />
                    <asp:TextBox ID="txtFrom" runat="server" TextMode="Date" CssClass="form-control" />
                </div>
                <div class="col-md-3">
                    <asp:Label runat="server" AssociatedControlID="txtTo" Text="To date" CssClass="form-label" />
                    <asp:TextBox ID="txtTo" runat="server" TextMode="Date" CssClass="form-control" />
                </div>
                <div class="col-md-3">
                    <asp:Label runat="server" AssociatedControlID="ddlStatus" Text="Status" CssClass="form-label" />
                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                        <asp:ListItem Value="">All</asp:ListItem>
                        <asp:ListItem>Confirmed</asp:ListItem>
                        <asp:ListItem>CheckedIn</asp:ListItem>
                        <asp:ListItem>Completed</asp:ListItem>
                        <asp:ListItem>Cancelled</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-md-2">
                    <asp:Button ID="btnFilter" runat="server" Text="Filter" CssClass="btn btn-primary" OnClick="btnFilter_Click" />
                </div>
            </div>
        </div>
    </div>
    <div class="table-responsive">
        <asp:GridView ID="gvReservations" runat="server" AutoGenerateColumns="false" GridLines="None"
            CssClass="table table-striped table-sm bg-white" EmptyDataText="No reservations match the filter.">
            <Columns>
                <asp:BoundField DataField="BookingReference" HeaderText="Reference" />
                <asp:BoundField DataField="FullName" HeaderText="Customer" />
                <asp:BoundField DataField="LocationName" HeaderText="Location" />
                <asp:BoundField DataField="SlotNumber" HeaderText="Slot" />
                <asp:BoundField DataField="VehicleNumber" HeaderText="Vehicle" />
                <asp:BoundField DataField="StartTime" HeaderText="Start" DataFormatString="{0:dd MMM yyyy HH:mm}" HtmlEncode="false" />
                <asp:BoundField DataField="EndTime" HeaderText="End" DataFormatString="{0:dd MMM yyyy HH:mm}" HtmlEncode="false" />
                <asp:BoundField DataField="EstimatedAmount" HeaderText="Estimate" DataFormatString="₹{0:N2}" HtmlEncode="false" />
                <asp:BoundField DataField="FinalAmount" HeaderText="Final" DataFormatString="₹{0:N2}" HtmlEncode="false" NullDisplayText="-" />
                <asp:BoundField DataField="Status" HeaderText="Status" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
