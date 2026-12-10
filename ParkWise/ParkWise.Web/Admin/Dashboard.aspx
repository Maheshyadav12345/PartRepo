<%@ Page Title="Admin Dashboard" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="ParkWise.Web.Admin.Dashboard" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="h4 mb-3">Dashboard</h2>
    <div class="row g-3 mb-4">
        <div class="col-6 col-md-3"><div class="card stat-card shadow-sm"><div class="card-body">
            <div class="stat-label">Locations</div><div class="stat-value"><asp:Label ID="lblLocations" runat="server" /></div></div></div></div>
        <div class="col-6 col-md-3"><div class="card stat-card shadow-sm"><div class="card-body">
            <div class="stat-label">Active slots</div><div class="stat-value"><asp:Label ID="lblSlots" runat="server" /></div></div></div></div>
        <div class="col-6 col-md-3"><div class="card stat-card shadow-sm"><div class="card-body">
            <div class="stat-label">Today's bookings</div><div class="stat-value"><asp:Label ID="lblToday" runat="server" /></div></div></div></div>
        <div class="col-6 col-md-3"><div class="card stat-card shadow-sm"><div class="card-body">
            <div class="stat-label">Vehicles parked now</div><div class="stat-value"><asp:Label ID="lblParked" runat="server" /></div></div></div></div>
        <div class="col-6 col-md-3"><div class="card stat-card shadow-sm"><div class="card-body">
            <div class="stat-label">Today's revenue</div><div class="stat-value"><asp:Label ID="lblTodayRevenue" runat="server" /></div></div></div></div>
        <div class="col-6 col-md-3"><div class="card stat-card shadow-sm"><div class="card-body">
            <div class="stat-label">This month</div><div class="stat-value"><asp:Label ID="lblMonthRevenue" runat="server" /></div></div></div></div>
        <div class="col-6 col-md-3"><div class="card stat-card shadow-sm"><div class="card-body">
            <div class="stat-label">Customers</div><div class="stat-value"><asp:Label ID="lblCustomers" runat="server" /></div></div></div></div>
    </div>

    <h3 class="h5">Today's reservations</h3>
    <div class="table-responsive">
        <asp:GridView ID="gvToday" runat="server" AutoGenerateColumns="false" GridLines="None"
            CssClass="table table-striped bg-white" EmptyDataText="No reservations today.">
            <Columns>
                <asp:BoundField DataField="BookingReference" HeaderText="Reference" />
                <asp:BoundField DataField="LocationName" HeaderText="Location" />
                <asp:BoundField DataField="SlotNumber" HeaderText="Slot" />
                <asp:BoundField DataField="VehicleNumber" HeaderText="Vehicle" />
                <asp:BoundField DataField="FullName" HeaderText="Customer" />
                <asp:BoundField DataField="StartTime" HeaderText="Start" DataFormatString="{0:HH:mm}" HtmlEncode="false" />
                <asp:BoundField DataField="EndTime" HeaderText="End" DataFormatString="{0:HH:mm}" HtmlEncode="false" />
                <asp:BoundField DataField="Status" HeaderText="Status" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
