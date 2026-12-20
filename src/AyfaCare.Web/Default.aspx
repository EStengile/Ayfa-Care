<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="AyfaCare.Web.DefaultPage" %>
<%@ MasterType VirtualPath="~/Site.Master" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">

    <section class="hero d-flex align-items-center">
        <div class="container-xl py-5">
            <div class="row">
                <div class="col-lg-7 col-xl-6">
                    <h1 class="mb-4">Healthcare that fits your life.</h1>
                    <p class="lead mb-5">Find a doctor, see when they are free and book your appointment online, all in one place.</p>
                    <div class="d-flex flex-wrap gap-3">
                        <a class="btn btn-brand btn-lg" href="FindDoctor.aspx">Book an appointment <i class="bi bi-arrow-right ms-2"></i></a>
                        <a class="btn btn-outline-brand btn-lg" href="#services">Explore services</a>
                    </div>
                </div>
            </div>
        </div>

        <%-- Product illustration shown until a hero photo is set in site.css (--ac-hero-photo). --%>
        <div class="hero-art d-none d-lg-block" aria-hidden="true">
            <div class="card shadow border-0 p-4 position-absolute" style="top: 30px; left: 0; right: 30px;">
                <div class="d-flex justify-content-between align-items-center mb-3">
                    <span class="fw-bold fs-5">Next appointment</span>
                    <span class="pill pill-accepted"><i class="bi bi-check2 me-1"></i>Confirmed</span>
                </div>
                <div class="d-flex align-items-center gap-3 mb-3">
                    <span class="icon-tile rounded-circle"><i class="bi bi-heart-pulse"></i></span>
                    <div>
                        <div class="display-font fs-5">General consultation</div>
                        <div class="text-muted">Dr. N. Mokoena</div>
                    </div>
                </div>
                <div class="border-top pt-3 text-muted">
                    <div><i class="bi bi-calendar3 me-2"></i>Tuesday &middot; 09:00</div>
                    <div><i class="bi bi-geo-alt me-2"></i>Orlando Family Practice, Soweto</div>
                </div>
            </div>
            <div class="card shadow border-0 px-4 py-3 position-absolute d-flex flex-row align-items-center gap-3" style="bottom: 20px; left: 60px; right: 0;">
                <span class="icon-tile icon-tile-sm"><i class="bi bi-calendar2-check"></i></span>
                <div>
                    <div class="fw-bold">Appointment confirmed</div>
                    <div class="small text-muted">Your doctor accepted your request</div>
                </div>
            </div>
        </div>
    </section>

    <section id="services" class="container-xl py-5">
        <h2 class="section-title text-center mb-5">Our services</h2>
        <div class="row g-4">
            <div class="col-md-6 col-lg-4">
                <a class="link-card" href="FindDoctor.aspx?specialisation=General%20Practitioner">
                    <span class="icon-tile"><i class="bi bi-heart-pulse"></i></span>General consultations<i class="bi bi-arrow-right"></i>
                </a>
            </div>
            <div class="col-md-6 col-lg-4">
                <a class="link-card" href="FindDoctor.aspx?specialisation=Vitality%20Health%20Check">
                    <span class="icon-tile"><i class="bi bi-clipboard2-check"></i></span>Health screenings<i class="bi bi-arrow-right"></i>
                </a>
            </div>
            <div class="col-md-6 col-lg-4">
                <a class="link-card" href="FindDoctor.aspx?specialisation=Virtual%20Consult">
                    <span class="icon-tile"><i class="bi bi-laptop"></i></span>Virtual visits<i class="bi bi-arrow-right"></i>
                </a>
            </div>
            <div class="col-md-6 col-lg-4">
                <a class="link-card" href="FindDoctor.aspx?specialisation=Dentist">
                    <span class="icon-tile"><i class="bi bi-emoji-smile"></i></span>Dental care<i class="bi bi-arrow-right"></i>
                </a>
            </div>
            <div class="col-md-6 col-lg-4">
                <a class="link-card" href="FindDoctor.aspx?specialisation=Gynaecologist">
                    <span class="icon-tile"><i class="bi bi-gender-female"></i></span>Women's health<i class="bi bi-arrow-right"></i>
                </a>
            </div>
            <div class="col-md-6 col-lg-4">
                <a class="link-card" href="FindDoctor.aspx?specialisation=Clinic">
                    <span class="icon-tile"><i class="bi bi-hospital"></i></span>Community clinics<i class="bi bi-arrow-right"></i>
                </a>
            </div>
        </div>
    </section>

    <section class="bg-mint py-5">
        <div class="container-xl">
            <h2 class="section-title text-center mb-5">How it works</h2>
            <div class="row g-4 text-center">
                <div class="col-md-4">
                    <span class="icon-tile mb-3 bg-white"><i class="bi bi-search"></i></span>
                    <h3 class="h4">Choose a practitioner</h3>
                    <p class="text-muted mb-0">Filter by service, or search by name, practice or area.</p>
                </div>
                <div class="col-md-4">
                    <span class="icon-tile mb-3 bg-white"><i class="bi bi-calendar3"></i></span>
                    <h3 class="h4">Pick an open slot</h3>
                    <p class="text-muted mb-0">Doctors publish their own availability, so every time you see is really free.</p>
                </div>
                <div class="col-md-4">
                    <span class="icon-tile mb-3 bg-white"><i class="bi bi-check2-circle"></i></span>
                    <h3 class="h4">Get confirmed</h3>
                    <p class="text-muted mb-0">Your doctor accepts the request, and you can track it in your patient portal.</p>
                </div>
            </div>
        </div>
    </section>

    <section class="container-xl pt-5">
        <div class="card card-soft p-4 p-md-5">
            <div class="d-md-flex justify-content-between align-items-center gap-4">
                <div>
                    <div class="eyebrow mb-2">For practitioners</div>
                    <h2 class="mb-2">Fill your diary, not your inbox.</h2>
                    <p class="text-muted mb-md-0">Publish your availability and accept bookings from one simple dashboard.</p>
                </div>
                <a class="btn btn-brand btn-lg flex-shrink-0" href="DoctorRegister.aspx">Register your practice</a>
            </div>
        </div>
    </section>

</asp:Content>
