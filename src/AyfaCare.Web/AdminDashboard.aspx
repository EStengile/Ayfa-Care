<%@ Page Title="Management dashboard" Language="C#" MasterPageFile="~/Portal.Master" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="AyfaCare.Web.AdminDashboardPage" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">

    <div class="row g-3 mb-4">
        <div class="col-6 col-xl-3">
            <div class="card stat-card p-3 h-100"><div class="d-flex align-items-center gap-3">
                <span class="icon-tile"><i class="bi bi-people"></i></span>
                <div><div class="stat-label">Registered patients</div><div class="stat-value"><asp:Literal ID="litPatients" runat="server" /></div></div>
            </div></div>
        </div>
        <div class="col-6 col-xl-3">
            <div class="card stat-card p-3 h-100"><div class="d-flex align-items-center gap-3">
                <span class="icon-tile"><i class="bi bi-person-badge"></i></span>
                <div><div class="stat-label">Registered doctors</div><div class="stat-value"><asp:Literal ID="litDoctors" runat="server" /></div></div>
            </div></div>
        </div>
        <div class="col-6 col-xl-3">
            <div class="card stat-card p-3 h-100"><div class="d-flex align-items-center gap-3">
                <span class="icon-tile"><i class="bi bi-hourglass-split"></i></span>
                <div><div class="stat-label">Pending requests</div><div class="stat-value"><asp:Literal ID="litPending" runat="server" /></div></div>
            </div></div>
        </div>
        <div class="col-6 col-xl-3">
            <div class="card stat-card p-3 h-100"><div class="d-flex align-items-center gap-3">
                <span class="icon-tile"><i class="bi bi-calendar2-check"></i></span>
                <div><div class="stat-label">Confirmed appointments</div><div class="stat-value"><asp:Literal ID="litAccepted" runat="server" /></div></div>
            </div></div>
        </div>
    </div>

    <div class="card">
        <div class="card-header bg-white"><h2 class="card-title-serif fs-4 mb-0">Latest bookings</h2></div>
        <div class="card-body">
            <asp:GridView ID="gvRecent" runat="server" AutoGenerateColumns="False" GridLines="None"
                ItemType="AyfaCare.Web.Data.AppointmentView"
                CssClass="table table-clean table-hover js-datatable" UseAccessibleHeader="true"
                EmptyDataText="No bookings yet.">
                <Columns>
                    <asp:BoundField DataField="BookedAt" HeaderText="Booked" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                    <asp:BoundField DataField="PatientName" HeaderText="Patient" />
                    <asp:BoundField DataField="DoctorName" HeaderText="Doctor" DataFormatString="Dr. {0}" />
                    <asp:BoundField DataField="Specialisation" HeaderText="Specialisation" />
                    <asp:BoundField DataField="SlotDate" HeaderText="Appointment" DataFormatString="{0:yyyy-MM-dd}" />
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate><span class="<%#: Item.StatusPillCss %>"><%#: Item.Status %></span></ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
