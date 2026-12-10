<%@ Page Title="Manage Slots" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="ManageSlots.aspx.cs" Inherits="ParkWise.Web.Admin.ManageSlots" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="h4 mb-3">Parking slots</h2>
    <asp:Label ID="lblMessage" runat="server" Visible="false" />
    <div class="card shadow-sm mb-4">
        <div class="card-body">
            <div class="row g-3 align-items-end">
                <div class="col-md-4">
                    <asp:Label runat="server" AssociatedControlID="ddlLocation" Text="Location" CssClass="form-label" />
                    <asp:DropDownList ID="ddlLocation" runat="server" CssClass="form-select" AutoPostBack="true"
                        DataTextField="LocationName" DataValueField="LocationId" OnSelectedIndexChanged="ddlLocation_SelectedIndexChanged" />
                </div>
                <div class="col-md-3">
                    <asp:Label runat="server" AssociatedControlID="txtSlotNumber" Text="New slot number" CssClass="form-label" />
                    <asp:TextBox ID="txtSlotNumber" runat="server" CssClass="form-control" MaxLength="20" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtSlotNumber" Display="Dynamic" ValidationGroup="slot"
                        ErrorMessage="Slot number is required." CssClass="text-danger small" />
                </div>
                <div class="col-md-3">
                    <asp:Label runat="server" AssociatedControlID="ddlSlotType" Text="Slot type" CssClass="form-label" />
                    <asp:DropDownList ID="ddlSlotType" runat="server" CssClass="form-select">
                        <asp:ListItem>Car</asp:ListItem>
                        <asp:ListItem>Bike</asp:ListItem>
                        <asp:ListItem>EV</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-md-2">
                    <asp:Button ID="btnAddSlot" runat="server" Text="Add slot" CssClass="btn btn-primary" ValidationGroup="slot" OnClick="btnAddSlot_Click" />
                </div>
            </div>
        </div>
    </div>
    <asp:GridView ID="gvSlots" runat="server" AutoGenerateColumns="false" GridLines="None"
        CssClass="table table-striped bg-white" DataKeyNames="SlotId,IsActive"
        EmptyDataText="No slots at this location yet." OnRowCommand="gvSlots_RowCommand">
        <Columns>
            <asp:BoundField DataField="SlotNumber" HeaderText="Slot" />
            <asp:BoundField DataField="SlotType" HeaderText="Type" />
            <asp:CheckBoxField DataField="IsActive" HeaderText="Active" ReadOnly="true" />
            <asp:ButtonField ButtonType="Link" CommandName="ToggleActive" Text="Activate / Deactivate" />
        </Columns>
    </asp:GridView>
</asp:Content>
