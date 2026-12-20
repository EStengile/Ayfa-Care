<%@ Page Title="Overview" Language="C#" MasterPageFile="~/Portal.Master" AutoEventWireup="true" CodeBehind="DoctorHome.aspx.cs" Inherits="AyfaCare.Web.DoctorHomePage" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">

    <div class="d-md-flex justify-content-between align-items-start mb-4 gap-3">
        <div>
            <h1 class="greeting"><asp:Literal ID="litGreeting" runat="server" Mode="Encode" /></h1>
            <p class="fs-5 text-muted mb-0"><asp:Literal ID="litDate" runat="server" Mode="Encode" /></p>
        </div>
        <a class="btn btn-brand btn-lg mt-3 mt-md-0" href="DoctorSlots.aspx"><i class="bi bi-plus-lg me-2"></i>Add time slot</a>
    </div>

    <div class="row g-3 mb-4">
        <div class="col-md-4">
            <div class="card stat-card p-3 h-100"><div class="d-flex align-items-center gap-3">
                <span class="icon-tile"><i class="bi bi-calendar-week"></i></span>
                <div><div class="stat-label fs-5">Appointments today</div><div class="stat-value"><asp:Literal ID="litToday" runat="server" /></div></div>
            </div></div>
        </div>
        <div class="col-md-4">
            <div class="card stat-card p-3 h-100"><div class="d-flex align-items-center gap-3">
                <span class="icon-tile"><i class="bi bi-hourglass-split"></i></span>
                <div><div class="stat-label fs-5">Requests to review</div><div class="stat-value"><asp:Literal ID="litPending" runat="server" /></div></div>
            </div></div>
        </div>
        <div class="col-md-4">
            <div class="card stat-card p-3 h-100"><div class="d-flex align-items-center gap-3">
                <span class="icon-tile"><i class="bi bi-clock"></i></span>
                <div><div class="stat-label fs-5">Open slots ahead</div><div class="stat-value"><asp:Literal ID="litOpenSlots" runat="server" /></div></div>
            </div></div>
        </div>
    </div>

    <div class="row g-4 mb-4">
        <div class="col-xl-8">
            <div class="card p-4 h-100">
                <div class="d-flex justify-content-between align-items-center mb-2">
                    <h2 class="card-title-serif mb-0">Upcoming schedule</h2>
                    <a class="fw-semibold text-decoration-none" href="DoctorAppointments.aspx">View all <i class="bi bi-arrow-right"></i></a>
                </div>
                <asp:GridView ID="gvSchedule" runat="server" AutoGenerateColumns="False" GridLines="None"
                    ItemType="AyfaCare.Web.Data.AppointmentView" CssClass="table table-clean" UseAccessibleHeader="true"
                    EmptyDataText="No upcoming appointments yet. Patients can book once you add open time slots.">
                    <Columns>
                        <asp:TemplateField HeaderText="When">
                            <ItemTemplate><span class="fw-semibold"><%#: DayLabel(Item.SlotDate) %></span> <%#: Item.StartTime.ToString(@"hh\:mm") %></ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Patient">
                            <ItemTemplate>
                                <span class="d-inline-flex align-items-center gap-2">
                                    <span class="<%#: Item.PatientAvatarCss %>"><%#: Item.PatientInitials %></span><%#: Item.PatientName %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Reason">
                            <ItemTemplate><span class="d-inline-block text-truncate" style="max-width: 16rem;"><%#: Item.Reason %></span></ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Status">
                            <ItemTemplate><span class="<%#: Item.StatusPillCss %>"><%#: Item.Status == "Accepted" ? "Confirmed" : Item.Status %></span></ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>

        <div class="col-xl-4">
            <div class="card card-soft p-4 h-100">
                <h2 class="card-title-serif mb-4">Next patient</h2>
                <asp:PlaceHolder ID="phNext" runat="server">
                    <div class="d-flex align-items-center gap-3 mb-4">
                        <span class="avatar avatar-lg avatar-c2"><asp:Literal ID="litNextInitials" runat="server" Mode="Encode" /></span>
                        <div class="border-start ps-3">
                            <div class="display-font fs-3"><asp:Literal ID="litNextName" runat="server" Mode="Encode" /></div>
                            <div class="text-muted fs-5"><asp:Literal ID="litNextWhen" runat="server" Mode="Encode" /></div>
                        </div>
                    </div>
                    <p class="mb-4"><span class="text-muted">Reason:</span> <asp:Literal ID="litNextReason" runat="server" Mode="Encode" /></p>
                    <a class="btn btn-brand btn-lg w-100 mb-2" href="DoctorAppointments.aspx">Open appointments <i class="bi bi-arrow-right ms-1"></i></a>
                    <asp:HyperLink ID="lnkEmail" runat="server" CssClass="btn btn-outline-brand btn-lg w-100" Text="Email patient" />
                </asp:PlaceHolder>
                <asp:PlaceHolder ID="phNoNext" runat="server" Visible="false">
                    <p class="text-muted fs-5">No upcoming patients yet.</p>
                    <a class="btn btn-outline-brand" href="DoctorSlots.aspx">Add availability</a>
                </asp:PlaceHolder>
            </div>
        </div>
    </div>

    <div class="card p-4">
        <div class="d-flex justify-content-between align-items-center mb-2">
            <h2 class="card-title-serif mb-0">Requests to review</h2>
            <a class="fw-semibold text-decoration-none" href="DoctorAppointments.aspx">Review all <i class="bi bi-arrow-right"></i></a>
        </div>
        <asp:GridView ID="gvPending" runat="server" AutoGenerateColumns="False" GridLines="None"
            ItemType="AyfaCare.Web.Data.AppointmentView" CssClass="table table-clean" UseAccessibleHeader="true"
            EmptyDataText="You're all caught up. There are no requests waiting for you.">
            <Columns>
                <asp:TemplateField HeaderText="Patient">
                    <ItemTemplate>
                        <span class="d-inline-flex align-items-center gap-2">
                            <span class="<%#: Item.PatientAvatarCss %>"><%#: Item.PatientInitials %></span><%#: Item.PatientName %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="Reason" HeaderText="Reason" />
                <asp:BoundField DataField="SlotDate" HeaderText="Requested slot" DataFormatString="{0:d MMM yyyy}" />
                <asp:TemplateField>
                    <ItemTemplate><a class="fw-semibold text-decoration-none text-nowrap" href="DoctorAppointments.aspx">Review <i class="bi bi-arrow-right"></i></a></ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
