<%@ Page Title="Parking Desk" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="ManageParking.aspx.cs" Inherits="ParkWise.Web.Operator.ManageParking" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="h4 mb-3">Parking desk</h2>
    <asp:Label ID="lblMessage" runat="server" Visible="false" />

    <div class="card shadow-sm mb-4">
        <div class="card-body">
            <div class="row g-3 align-items-end">
                <div class="col-md-5">
                    <asp:Label runat="server" AssociatedControlID="txtReference" Text="Booking reference" CssClass="form-label" />
                    <asp:TextBox ID="txtReference" runat="server" CssClass="form-control" MaxLength="30" placeholder="PW261106-ABC234" />
                </div>
                <div class="col-md-2">
                    <asp:Button ID="btnSearch" runat="server" Text="Find booking" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                </div>
            </div>
        </div>
    </div>

    <asp:HiddenField ID="hfReference" runat="server" />
    <asp:Panel ID="pnlDetail" runat="server" Visible="false" CssClass="card shadow-sm mb-4">
        <div class="card-body">
            <h3 class="h5">Booking <span class="pw-ref"><asp:Label ID="lblRef" runat="server" /></span>
                <span class="badge bg-secondary ms-2"><asp:Label ID="lblStatus" runat="server" /></span></h3>
            <dl class="row mb-3">
                <dt class="col-sm-3">Customer</dt><dd class="col-sm-9"><asp:Label ID="lblCustomer" runat="server" /></dd>
                <dt class="col-sm-3">Vehicle</dt><dd class="col-sm-9 fw-bold"><asp:Label ID="lblVehicle" runat="server" /></dd>
                <dt class="col-sm-3">Location / slot</dt><dd class="col-sm-9"><asp:Label ID="lblSlot" runat="server" /></dd>
                <dt class="col-sm-3">Booked window</dt><dd class="col-sm-9"><asp:Label ID="lblWindow" runat="server" /></dd>
                <dt class="col-sm-3">Rate</dt><dd class="col-sm-9"><asp:Label ID="lblRate" runat="server" /></dd>
                <dt class="col-sm-3">Checked in at</dt><dd class="col-sm-9"><asp:Label ID="lblCheckIn" runat="server" /></dd>
            </dl>

            <asp:Panel ID="pnlCheckIn" runat="server" Visible="false">
                <div class="row g-3 align-items-end">
                    <div class="col-md-5">
                        <asp:Label runat="server" AssociatedControlID="txtPlate" Text="Vehicle number seen at gate" CssClass="form-label" />
                        <asp:TextBox ID="txtPlate" runat="server" CssClass="form-control" MaxLength="20" />
                    </div>
                    <div class="col-md-3">
                        <asp:Button ID="btnCheckIn" runat="server" Text="Check in vehicle" CssClass="btn btn-success" OnClick="btnCheckIn_Click" />
                    </div>
                </div>
            </asp:Panel>

            <asp:Panel ID="pnlCheckOut" runat="server" Visible="false">
                <p class="mb-2">Parked so far: <strong><asp:Label ID="lblParked" runat="server" /></strong> &middot;
                    Charge if checked out now: <strong><asp:Label ID="lblRunning" runat="server" /></strong></p>
                <div class="row g-3 align-items-end">
                    <div class="col-md-4">
                        <asp:Label runat="server" AssociatedControlID="ddlPayment" Text="Payment method (simulated)" CssClass="form-label" />
                        <asp:DropDownList ID="ddlPayment" runat="server" CssClass="form-select">
                            <asp:ListItem Value="Cash">Cash</asp:ListItem>
                            <asp:ListItem Value="UPI-Simulated">UPI (simulated)</asp:ListItem>
                            <asp:ListItem Value="Card-Simulated">Card (simulated)</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3">
                        <asp:Button ID="btnCheckOut" runat="server" Text="Check out and bill" CssClass="btn btn-warning" OnClick="btnCheckOut_Click" />
                    </div>
                </div>
            </asp:Panel>

            <asp:Panel ID="pnlDone" runat="server" Visible="false">
                <asp:HyperLink ID="hlInvoice" runat="server" Text="Open invoice" CssClass="btn btn-outline-primary" />
            </asp:Panel>
        </div>
    </asp:Panel>

    <h3 class="h5">Today's reservations</h3>
    <div class="table-responsive">
        <asp:GridView ID="gvToday" runat="server" AutoGenerateColumns="false" GridLines="None"
            CssClass="table table-striped table-sm bg-white" DataKeyNames="BookingReference"
            EmptyDataText="No reservations today." OnRowCommand="gvToday_RowCommand">
            <Columns>
                <asp:BoundField DataField="BookingReference" HeaderText="Reference" />
                <asp:BoundField DataField="LocationName" HeaderText="Location" />
                <asp:BoundField DataField="SlotNumber" HeaderText="Slot" />
                <asp:BoundField DataField="VehicleNumber" HeaderText="Vehicle" />
                <asp:BoundField DataField="StartTime" HeaderText="Start" DataFormatString="{0:HH:mm}" HtmlEncode="false" />
                <asp:BoundField DataField="EndTime" HeaderText="End" DataFormatString="{0:HH:mm}" HtmlEncode="false" />
                <asp:BoundField DataField="Status" HeaderText="Status" />
                <asp:ButtonField ButtonType="Link" CommandName="SelectBooking" Text="Select" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
