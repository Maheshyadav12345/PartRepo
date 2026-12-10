<%@ Page Title="My Bookings" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="MyBookings.aspx.cs" Inherits="ParkWise.Web.Customer.MyBookings" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="h4 mb-3">My bookings and parking history</h2>
    <asp:Label ID="lblMessage" runat="server" Visible="false" />
    <div class="table-responsive">
        <asp:GridView ID="gvBookings" runat="server" AutoGenerateColumns="false" GridLines="None"
            CssClass="table table-striped bg-white" DataKeyNames="ReservationId"
            EmptyDataText="You have no bookings yet." OnRowCommand="gvBookings_RowCommand">
            <Columns>
                <asp:BoundField DataField="BookingReference" HeaderText="Reference" />
                <asp:BoundField DataField="LocationName" HeaderText="Location" />
                <asp:BoundField DataField="SlotNumber" HeaderText="Slot" />
                <asp:BoundField DataField="VehicleNumber" HeaderText="Vehicle" />
                <asp:BoundField DataField="StartTime" HeaderText="Start" DataFormatString="{0:dd MMM yyyy HH:mm}" HtmlEncode="false" />
                <asp:BoundField DataField="EndTime" HeaderText="End" DataFormatString="{0:dd MMM yyyy HH:mm}" HtmlEncode="false" />
                <asp:BoundField DataField="EstimatedAmount" HeaderText="Estimate" DataFormatString="₹{0:N2}" HtmlEncode="false" />
                <asp:BoundField DataField="FinalAmount" HeaderText="Final" DataFormatString="₹{0:N2}" HtmlEncode="false" NullDisplayText="-" />
                <asp:BoundField DataField="Status" HeaderText="Status" />
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:LinkButton runat="server" Text="Cancel" CommandName="CancelBooking"
                            CommandArgument='<%# Eval("ReservationId") %>' CssClass="btn btn-sm btn-outline-danger"
                            Visible='<%# CanCancel(Eval("Status"), Eval("StartTime")) %>'
                            OnClientClick="return confirm('Cancel this booking?');" />
                        <asp:HyperLink runat="server" Text="Invoice" CssClass="btn btn-sm btn-outline-primary"
                            NavigateUrl='<%# "~/Invoice.aspx?ref=" + Eval("BookingReference") %>'
                            Visible='<%# Convert.ToString(Eval("Status")) == "Completed" %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
