<%@ Page Title="Management dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="AyfaCare.Web.AdminDashboardPage" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="h3 mb-4">Management dashboard</h1>

    <div class="row g-3 mb-4">
        <div class="col-6 col-lg-3">
            <div class="card stat-card shadow-sm border-0 bg-brand text-white"><div class="card-body">
                <div class="small text-white-50">Registered patients</div>
                <div class="display-6"><asp:Literal ID="litPatients" runat="server" /></div>
            </div></div>
        </div>
        <div class="col-6 col-lg-3">
            <div class="card stat-card shadow-sm border-0 bg-info text-white"><div class="card-body">
                <div class="small text-white-50">Registered doctors</div>
                <div class="display-6"><asp:Literal ID="litDoctors" runat="server" /></div>
            </div></div>
        </div>
        <div class="col-6 col-lg-3">
            <div class="card stat-card shadow-sm border-0 bg-warning"><div class="card-body">
                <div class="small text-dark">Pending requests</div>
                <div class="display-6"><asp:Literal ID="litPending" runat="server" /></div>
            </div></div>
        </div>
        <div class="col-6 col-lg-3">
            <div class="card stat-card shadow-sm border-0 bg-success text-white"><div class="card-body">
                <div class="small text-white-50">Confirmed appointments</div>
                <div class="display-6"><asp:Literal ID="litAccepted" runat="server" /></div>
            </div></div>
        </div>
    </div>

    <div class="card shadow-sm">
        <div class="card-header bg-white"><h2 class="h5 mb-0">Latest bookings</h2></div>
        <div class="card-body">
            <asp:GridView ID="gvRecent" runat="server" AutoGenerateColumns="False" GridLines="None"
                ItemType="AyfaCare.Web.Data.AppointmentView"
                CssClass="table table-hover align-middle mb-0 js-datatable" UseAccessibleHeader="true"
                EmptyDataText="No bookings yet.">
                <Columns>
                    <asp:BoundField DataField="BookedAt" HeaderText="Booked" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                    <asp:BoundField DataField="PatientName" HeaderText="Patient" />
                    <asp:BoundField DataField="DoctorName" HeaderText="Doctor" DataFormatString="Dr. {0}" />
                    <asp:BoundField DataField="Specialisation" HeaderText="Specialisation" />
                    <asp:BoundField DataField="SlotDate" HeaderText="Appointment" DataFormatString="{0:yyyy-MM-dd}" />
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate><span class="<%#: Item.StatusBadgeCss %>"><%#: Item.Status %></span></ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
