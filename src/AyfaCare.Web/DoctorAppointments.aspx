<%@ Page Title="Appointments" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DoctorAppointments.aspx.cs" Inherits="AyfaCare.Web.DoctorAppointmentsPage" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-center mb-3">
        <h1 class="h3 mb-0">Appointment requests</h1>
        <a class="btn btn-outline-primary" href="DoctorSlots.aspx">Manage availability</a>
    </div>

    <asp:Label ID="lblMessage" runat="server" Visible="false" />

    <div class="card shadow-sm">
        <div class="card-body">
            <asp:GridView ID="gvAppointments" runat="server" AutoGenerateColumns="False" GridLines="None"
                ItemType="AyfaCare.Web.Data.AppointmentView" DataKeyNames="AppointmentId"
                CssClass="table table-hover align-middle mb-0 js-datatable" UseAccessibleHeader="true"
                OnRowCommand="gvAppointments_RowCommand"
                EmptyDataText="No appointments yet. Make sure you have added some available time slots.">
                <Columns>
                    <asp:BoundField DataField="SlotDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                    <asp:BoundField DataField="TimeRange" HeaderText="Time" />
                    <asp:TemplateField HeaderText="Patient">
                        <ItemTemplate>
                            <div class="fw-semibold"><%#: Item.PatientName %></div>
                            <div class="small text-muted"><%#: Item.PatientEmail %> &middot; <%#: Item.PatientPhone %></div>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Reason" HeaderText="Reason" />
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate><span class="<%#: Item.StatusBadgeCss %>"><%#: Item.Status %></span></ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField ItemStyle-CssClass="text-end text-nowrap">
                        <ItemTemplate>
                            <asp:PlaceHolder ID="phActions" runat="server" Visible="<%# Item.IsPending %>">
                                <asp:Button ID="btnAccept" runat="server" Text="Accept" CssClass="btn btn-sm btn-success"
                                    CommandName="Accept" CommandArgument="<%# Item.AppointmentId %>" />
                                <asp:Button ID="btnDecline" runat="server" Text="Decline" CssClass="btn btn-sm btn-outline-danger"
                                    CommandName="Decline" CommandArgument="<%# Item.AppointmentId %>"
                                    OnClientClick="if (!confirm('Decline this appointment? The slot will become available again.')) return false;" />
                            </asp:PlaceHolder>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
