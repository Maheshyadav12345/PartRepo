<%@ Page Title="Reports" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="Reports.aspx.cs" Inherits="ParkWise.Web.Admin.Reports" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="h4 mb-3">Revenue and booking reports</h2>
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
                <div class="col-md-2">
                    <asp:Label runat="server" AssociatedControlID="txtYear" Text="Year (monthly)" CssClass="form-label" />
                    <asp:TextBox ID="txtYear" runat="server" TextMode="Number" CssClass="form-control" />
                </div>
                <div class="col-md-2">
                    <asp:Button ID="btnRun" runat="server" Text="Run reports" CssClass="btn btn-primary" OnClick="btnRun_Click" />
                </div>
            </div>
        </div>
    </div>

    <div class="alert alert-info">Total revenue in selected period: <strong><asp:Label ID="lblTotal" runat="server" /></strong></div>

    <div class="row g-4">
        <div class="col-lg-6">
            <h3 class="h5">Daily revenue</h3>
            <asp:GridView ID="gvDaily" runat="server" AutoGenerateColumns="false" GridLines="None"
                CssClass="table table-striped table-sm bg-white" EmptyDataText="No payments in this period.">
                <Columns>
                    <asp:BoundField DataField="RevenueDate" HeaderText="Date" DataFormatString="{0:dd MMM yyyy}" HtmlEncode="false" />
                    <asp:BoundField DataField="PaymentCount" HeaderText="Payments" />
                    <asp:BoundField DataField="Revenue" HeaderText="Revenue" DataFormatString="₹{0:N2}" HtmlEncode="false" />
                </Columns>
            </asp:GridView>
        </div>
        <div class="col-lg-6">
            <h3 class="h5">Monthly revenue</h3>
            <asp:GridView ID="gvMonthly" runat="server" AutoGenerateColumns="false" GridLines="None"
                CssClass="table table-striped table-sm bg-white" EmptyDataText="No payments in this year.">
                <Columns>
                    <asp:BoundField DataField="MonthName" HeaderText="Month" />
                    <asp:BoundField DataField="PaymentCount" HeaderText="Payments" />
                    <asp:BoundField DataField="Revenue" HeaderText="Revenue" DataFormatString="₹{0:N2}" HtmlEncode="false" />
                </Columns>
            </asp:GridView>
        </div>
        <div class="col-12">
            <h3 class="h5">Most-used parking locations</h3>
            <asp:GridView ID="gvTop" runat="server" AutoGenerateColumns="false" GridLines="None"
                CssClass="table table-striped table-sm bg-white" EmptyDataText="No bookings in this period.">
                <Columns>
                    <asp:BoundField DataField="LocationName" HeaderText="Location" />
                    <asp:BoundField DataField="City" HeaderText="City" />
                    <asp:BoundField DataField="Bookings" HeaderText="Bookings" />
                    <asp:BoundField DataField="Revenue" HeaderText="Revenue" DataFormatString="₹{0:N2}" HtmlEncode="false" />
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
