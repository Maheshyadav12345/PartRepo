<%@ Page Title="Invoice" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="Invoice.aspx.cs" Inherits="ParkWise.Web.Invoice" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <asp:Label ID="lblMessage" runat="server" Visible="false" />
    <asp:Panel ID="pnlInvoice" runat="server" Visible="false" CssClass="invoice-box">
        <div class="card shadow-sm">
            <div class="card-body p-4">
                <div class="d-flex justify-content-between mb-3">
                    <div><h2 class="h4 mb-0">ParkWise</h2><span class="text-muted small">Parking invoice</span></div>
                    <div class="text-end"><div class="pw-ref"><asp:Label ID="lblRef" runat="server" /></div>
                        <span class="text-muted small">Issued <asp:Label ID="lblIssued" runat="server" /></span></div>
                </div>
                <dl class="row">
                    <dt class="col-sm-4">Customer</dt><dd class="col-sm-8"><asp:Label ID="lblCustomer" runat="server" /></dd>
                    <dt class="col-sm-4">Vehicle</dt><dd class="col-sm-8"><asp:Label ID="lblVehicle" runat="server" /></dd>
                    <dt class="col-sm-4">Location</dt><dd class="col-sm-8"><asp:Label ID="lblLocation" runat="server" /></dd>
                    <dt class="col-sm-4">Slot</dt><dd class="col-sm-8"><asp:Label ID="lblSlot" runat="server" /></dd>
                    <dt class="col-sm-4">Booked window</dt><dd class="col-sm-8"><asp:Label ID="lblWindow" runat="server" /></dd>
                    <dt class="col-sm-4">Checked in</dt><dd class="col-sm-8"><asp:Label ID="lblIn" runat="server" /></dd>
                    <dt class="col-sm-4">Checked out</dt><dd class="col-sm-8"><asp:Label ID="lblOut" runat="server" /></dd>
                </dl>
                <table class="table">
                    <tr><td>Hourly rate</td><td class="text-end"><asp:Label ID="lblRate" runat="server" /></td></tr>
                    <tr><td>Billable hours (partial hour rounded up)</td><td class="text-end"><asp:Label ID="lblHours" runat="server" /></td></tr>
                    <tr class="fw-bold"><td>Total paid</td><td class="text-end"><asp:Label ID="lblTotal" runat="server" /></td></tr>
                </table>
                <p class="small text-muted mb-0">Payment: <asp:Label ID="lblPayment" runat="server" />
                    &middot; Ref <asp:Label ID="lblTxn" runat="server" /> (simulated payment, no real money moved)</p>
            </div>
        </div>
        <div class="text-center mt-3 no-print">
            <button type="button" class="btn btn-primary" onclick="window.print();">Print invoice</button>
        </div>
    </asp:Panel>
</asp:Content>
