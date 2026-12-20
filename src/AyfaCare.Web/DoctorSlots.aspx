<%@ Page Title="My availability" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DoctorSlots.aspx.cs" Inherits="AyfaCare.Web.DoctorSlotsPage" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="h3 mb-3">My availability</h1>
    <asp:Label ID="lblMessage" runat="server" Visible="false" />

    <div class="row g-4">
        <div class="col-lg-4">
            <div class="card shadow-sm">
                <div class="card-header bg-brand text-white">
                    <h2 class="h5 mb-0"><asp:Literal ID="litFormTitle" runat="server" Text="Add a time slot" /></h2>
                </div>
                <div class="card-body">
                    <asp:HiddenField ID="hfSlotId" runat="server" />
                    <div class="mb-3">
                        <label for="<%= txtDate.ClientID %>" class="form-label">Date</label>
                        <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" TextMode="Date" required="required" />
                    </div>
                    <div class="row g-2 mb-3">
                        <div class="col">
                            <label for="<%= txtStart.ClientID %>" class="form-label">Start</label>
                            <asp:TextBox ID="txtStart" runat="server" CssClass="form-control" TextMode="Time" required="required" />
                        </div>
                        <div class="col">
                            <label for="<%= txtEnd.ClientID %>" class="form-label">End</label>
                            <asp:TextBox ID="txtEnd" runat="server" CssClass="form-control" TextMode="Time" required="required" />
                        </div>
                    </div>
                    <div class="mb-3">
                        <label for="<%= ddlStatus.ClientID %>" class="form-label">Status</label>
                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                            <asp:ListItem Text="Available for booking" Value="Available" />
                            <asp:ListItem Text="Unavailable (hidden from patients)" Value="Unavailable" />
                        </asp:DropDownList>
                    </div>
                    <div class="d-flex gap-2">
                        <asp:Button ID="btnSave" runat="server" Text="Add slot" CssClass="btn btn-brand" OnClick="btnSave_Click" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-outline-secondary" OnClick="btnClear_Click"
                            UseSubmitBehavior="false" formnovalidate="formnovalidate" />
                    </div>
                </div>
            </div>
        </div>

        <div class="col-lg-8">
            <div class="card shadow-sm">
                <div class="card-header bg-white"><h2 class="h5 mb-0">Your time slots</h2></div>
                <div class="card-body">
                    <asp:GridView ID="gvSlots" runat="server" AutoGenerateColumns="False" GridLines="None"
                        ItemType="AyfaCare.Core.Models.TimeSlot" DataKeyNames="Id"
                        CssClass="table table-hover align-middle mb-0 js-datatable" UseAccessibleHeader="true"
                        OnRowCommand="gvSlots_RowCommand"
                        EmptyDataText="You have not added any time slots yet.">
                        <Columns>
                            <asp:BoundField DataField="Date" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                            <asp:TemplateField HeaderText="Time">
                                <ItemTemplate><%#: Item.StartTime.ToString(@"hh\:mm") %> - <%#: Item.EndTime.ToString(@"hh\:mm") %></ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Status" HeaderText="Status" />
                            <asp:TemplateField ItemStyle-CssClass="text-end">
                                <ItemTemplate>
                                    <asp:PlaceHolder ID="phActions" runat="server" Visible="<%# Item.Status != AyfaCare.Core.Models.SlotStatus.Booked %>">
                                        <asp:Button ID="btnEdit" runat="server" Text="Edit" CssClass="btn btn-sm btn-outline-primary"
                                            CommandName="EditSlot" CommandArgument="<%# Item.Id %>" UseSubmitBehavior="false" formnovalidate="formnovalidate" />
                                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-sm btn-outline-danger"
                                            CommandName="DeleteSlot" CommandArgument="<%# Item.Id %>" UseSubmitBehavior="false" formnovalidate="formnovalidate"
                                            OnClientClick="if (!confirm('Delete this time slot?')) return false;" />
                                    </asp:PlaceHolder>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
