<%@ Page Title="Book Parking" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="BookParking.aspx.cs" Inherits="ParkWise.Web.Customer.BookParking" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="h4 mb-3">Confirm your reservation</h2>
    <asp:Label ID="lblMessage" runat="server" Visible="false" />

    <asp:Panel ID="pnlForm" runat="server">
        <div class="card shadow-sm" style="max-width:640px">
            <div class="card-body">
                <dl class="row mb-3">
                    <dt class="col-sm-4">Location</dt><dd class="col-sm-8"><asp:Label ID="lblLocation" runat="server" /></dd>
                    <dt class="col-sm-4">Slot</dt><dd class="col-sm-8"><asp:Label ID="lblSlot" runat="server" /></dd>
                    <dt class="col-sm-4">Arrive</dt><dd class="col-sm-8"><asp:Label ID="lblStart" runat="server" /></dd>
                    <dt class="col-sm-4">Leave</dt><dd class="col-sm-8"><asp:Label ID="lblEnd" runat="server" /></dd>
                    <dt class="col-sm-4">Rate</dt><dd class="col-sm-8"><asp:Label ID="lblRate" runat="server" /></dd>
                    <dt class="col-sm-4">Billable hours</dt><dd class="col-sm-8"><asp:Label ID="lblHours" runat="server" /></dd>
                    <dt class="col-sm-4">Estimated amount</dt><dd class="col-sm-8 fw-bold"><asp:Label ID="lblEstimate" runat="server" /></dd>
                </dl>
                <asp:Panel ID="pnlVehicle" runat="server">
                    <div class="mb-3">
                        <asp:Label runat="server" AssociatedControlID="ddlVehicle" Text="Vehicle" CssClass="form-label" />
                        <asp:DropDownList ID="ddlVehicle" runat="server" CssClass="form-select" />
                    </div>
                    <asp:Button ID="btnConfirm" runat="server" Text="Confirm booking" CssClass="btn btn-success" OnClick="btnConfirm_Click" />
                </asp:Panel>
                <asp:Panel ID="pnlNoVehicle" runat="server" Visible="false" CssClass="alert alert-warning mb-0">
                    You have no registered vehicle matching this slot type.
                    <a href="MyVehicles.aspx">Add a vehicle</a> first.
                </asp:Panel>
                <a href="SearchParking.aspx" class="btn btn-link">Back to search</a>
                <p class="text-muted small mt-3 mb-0">Final charge is calculated at check-out from actual parking time; partial hours are rounded up. Payment is simulated.</p>
            </div>
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlSuccess" runat="server" Visible="false">
        <div class="card shadow-sm border-success" style="max-width:640px">
            <div class="card-body text-center">
                <h3 class="h5 text-success">Booking confirmed</h3>
                <p class="mb-1">Your booking reference</p>
                <p class="pw-ref fw-bold"><asp:Label ID="lblRef" runat="server" /></p>
                <p class="text-muted">Show this reference to the parking operator at the gate.</p>
                <a href="MyBookings.aspx" class="btn btn-primary">View my bookings</a>
            </div>
        </div>
    </asp:Panel>
</asp:Content>
