<%@ Page Title="My appointments" Language="C#" MasterPageFile="~/Portal.Master" AutoEventWireup="true" CodeBehind="MyAppointments.aspx.cs" Inherits="AyfaCare.Web.MyAppointmentsPage" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-end mb-3">
        <a class="btn btn-brand" href="FindDoctor.aspx"><i class="bi bi-calendar-plus me-2"></i>Book another</a>
    </div>

    <asp:Label ID="lblMessage" runat="server" Visible="false" />

    <div class="card">
        <div class="card-body">
            <asp:GridView ID="gvAppointments" runat="server" AutoGenerateColumns="False" GridLines="None"
                ItemType="AyfaCare.Web.Data.AppointmentView" DataKeyNames="AppointmentId"
                CssClass="table table-clean table-hover" UseAccessibleHeader="true"
                OnRowCommand="gvAppointments_RowCommand"
                EmptyDataText="You have no appointments yet.">
                <Columns>
                    <asp:BoundField DataField="SlotDate" HeaderText="Date" DataFormatString="{0:ddd, d MMM yyyy}" />
                    <asp:BoundField DataField="TimeRange" HeaderText="Time" />
                    <asp:BoundField DataField="DoctorName" HeaderText="Doctor" DataFormatString="Dr. {0}" />
                    <asp:BoundField DataField="Hospital" HeaderText="Where" />
                    <asp:BoundField DataField="Reason" HeaderText="Reason" />
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate><span class="<%#: Item.StatusPillCss %>"><%#: Item.Status %></span></ItemTemplate>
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
