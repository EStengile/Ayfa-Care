<%@ Page Title="My health" Language="C#" MasterPageFile="~/Portal.Master" AutoEventWireup="true" CodeBehind="PatientHome.aspx.cs" Inherits="AyfaCare.Web.PatientHomePage" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">

    <section class="welcome-banner mb-4">
        <img class="banner-art" src="Images/logo-mark.svg" alt="" />
        <h1 class="mb-2"><asp:Literal ID="litWelcome" runat="server" Mode="Encode" /></h1>
        <p class="fs-4 mb-4" style="max-width: 32rem;">Book with a doctor and keep track of your appointments in one place.</p>
        <a class="btn btn-brand btn-lg" href="FindDoctor.aspx"><i class="bi bi-calendar-plus me-2"></i>Book an appointment</a>
    </section>

    <div class="row g-3 mb-4">
        <div class="col-md-4">
            <a class="link-card" href="FindDoctor.aspx"><span class="icon-tile"><i class="bi bi-search"></i></span>Find a doctor<i class="bi bi-arrow-right"></i></a>
        </div>
        <div class="col-md-4">
            <a class="link-card" href="MyAppointments.aspx"><span class="icon-tile"><i class="bi bi-calendar3"></i></span>My appointments<i class="bi bi-arrow-right"></i></a>
        </div>
        <div class="col-md-4">
            <a class="link-card" href="Default.aspx#services"><span class="icon-tile"><i class="bi bi-grid"></i></span>Browse services<i class="bi bi-arrow-right"></i></a>
        </div>
    </div>

    <div class="row g-4">
        <div class="col-lg-5">
            <div class="card h-100 p-4">
                <asp:PlaceHolder ID="phNext" runat="server">
                    <div class="d-flex justify-content-between align-items-center mb-3">
                        <h2 class="card-title-serif mb-0">Next appointment</h2>
                        <span class="<%: NextPillCss %>"><asp:Literal ID="litNextStatus" runat="server" Mode="Encode" /></span>
                    </div>
                    <div class="d-flex align-items-center gap-3 pb-3 mb-3 border-bottom">
                        <span class="icon-tile rounded-circle" style="width:72px;height:72px;font-size:2rem;"><i class="bi bi-heart-pulse"></i></span>
                        <div>
                            <div class="display-font fs-4"><asp:Literal ID="litNextService" runat="server" Mode="Encode" /></div>
                            <div class="text-muted fs-5"><asp:Literal ID="litNextDoctor" runat="server" Mode="Encode" /></div>
                        </div>
                    </div>
                    <p class="fs-5 mb-2"><i class="bi bi-calendar3 me-3 text-muted"></i><asp:Literal ID="litNextWhen" runat="server" Mode="Encode" /></p>
                    <p class="fs-5 mb-4"><i class="bi bi-geo-alt me-3 text-muted"></i><asp:Literal ID="litNextWhere" runat="server" Mode="Encode" /></p>
                    <a class="btn btn-outline-brand btn-lg w-100" href="MyAppointments.aspx">View details</a>
                </asp:PlaceHolder>

                <asp:PlaceHolder ID="phNoNext" runat="server" Visible="false">
                    <h2 class="card-title-serif mb-3">Next appointment</h2>
                    <div class="text-center py-4">
                        <span class="icon-tile mb-3"><i class="bi bi-calendar-plus"></i></span>
                        <p class="text-muted fs-5">You have no upcoming appointments.</p>
                        <a class="btn btn-brand" href="FindDoctor.aspx">Book one now</a>
                    </div>
                </asp:PlaceHolder>
            </div>
        </div>

        <div class="col-lg-7">
            <div class="card h-100 p-4">
                <h2 class="card-title-serif mb-2">Recent activity</h2>
                <asp:Repeater ID="rptActivity" runat="server" ItemType="AyfaCare.Web.Data.AppointmentView">
                    <ItemTemplate>
                        <div class="activity-item">
                            <span class="icon-tile icon-tile-sm"><i class="bi <%#: Item.ActivityIcon %>"></i></span>
                            <span class="fs-5 flex-grow-1"><%#: Item.ActivityText %></span>
                            <span class="text-muted text-nowrap"><%#: RelativeTime(Item.UpdatedAt) %></span>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:PlaceHolder ID="phNoActivity" runat="server" Visible="false">
                    <p class="text-muted fs-5 mt-3 mb-0">Nothing yet. Your bookings and their updates will show up here.</p>
                </asp:PlaceHolder>
            </div>
        </div>
    </div>
</asp:Content>
