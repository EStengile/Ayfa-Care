<%@ Page Title="My appointments" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MyAppointments.aspx.cs" Inherits="AyfaCare.Web.MyAppointmentsPage" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-center mb-3">
        <h1 class="h3 mb-0">My appointments</h1>
        <a class="btn btn-brand" href="FindDoctor.aspx">Book another</a>
    </div>

    <asp:Label ID="lblMessage" runat="server" Visible="false" />

    <div class="card shadow-sm">
        <div class="card-body">
            <asp:GridView ID="gvAppointments" runat="server" AutoGenerateColumns="False" GridLines="None"
                ItemType="AyfaCare.Web.Data.AppointmentView" DataKeyNames="AppointmentId"
                CssClass="table table-hover align-middle mb-0" UseAccessibleHeader="true"
                OnRowCommand="gvAppointments_RowCommand"
                EmptyDataText="You have no appointments yet.">
                <Columns>
                    <asp:BoundField DataField="SlotDate" HeaderText="Date" DataFormatString="{0:ddd, d MMM yyyy}" />
                    <asp:BoundField DataField="TimeRange" HeaderText="Time" />
                    <asp:BoundField DataField="DoctorName" HeaderText="Doctor" DataFormatString="Dr. {0}" />
                    <asp:BoundField DataField="Hospital" HeaderText="Where" />
                    <asp:BoundField DataField="Reason" HeaderText="Reason" />
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate><span class="<%#: Item.StatusBadgeCss %>"><%#: Item.Status %></span></ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField ItemStyle-CssClass="text-end">
                        <ItemTemplate>
                            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-outline-danger"
                                CommandName="CancelAppointment" CommandArgument="<%# Item.AppointmentId %>"
                                Visible="<%# Item.CanCancel %>"
                                OnClientClick="return confirm('Cancel this appointment?');" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
