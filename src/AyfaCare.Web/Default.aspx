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

    </section>

    <section id="services" class="container-xl py-5">
        <h2 class="section-title text-center mb-5">Our services</h2>
        <div class="row g-4">
            <div class="col-md-6 col-lg-4">
                <a class="link-card service-card" href="FindDoctor.aspx?specialisation=General%20Practitioner">
                    <img src="Images/photos/service-consultation.jpg" alt="A doctor listening to a patient's chest" loading="lazy" />
                    <span class="service-label"><span class="icon-tile"><i class="bi bi-heart-pulse"></i></span>General consultations<i class="bi bi-arrow-right"></i></span>
                </a>
            </div>
            <div class="col-md-6 col-lg-4">
                <a class="link-card service-card" href="FindDoctor.aspx?specialisation=Vitality%20Health%20Check">
                    <img src="Images/photos/service-screening.jpg" alt="A doctor checking a patient's blood pressure" loading="lazy" />
                    <span class="service-label"><span class="icon-tile"><i class="bi bi-clipboard2-check"></i></span>Health screenings<i class="bi bi-arrow-right"></i></span>
                </a>
            </div>
            <div class="col-md-6 col-lg-4">
                <a class="link-card service-card" href="FindDoctor.aspx?specialisation=Virtual%20Consult">
                    <img src="Images/photos/service-virtual.jpg" alt="A patient booking an appointment on her phone" loading="lazy" />
                    <span class="service-label"><span class="icon-tile"><i class="bi bi-laptop"></i></span>Virtual visits<i class="bi bi-arrow-right"></i></span>
                </a>
            </div>
            <div class="col-md-6 col-lg-4">
                <a class="link-card service-card" href="FindDoctor.aspx?specialisation=Dentist">
                    <img src="Images/photos/service-dental.jpg" alt="A bright practice waiting room" loading="lazy" />
                    <span class="service-label"><span class="icon-tile"><i class="bi bi-emoji-smile"></i></span>Dental care<i class="bi bi-arrow-right"></i></span>
                </a>
            </div>
            <div class="col-md-6 col-lg-4">
                <a class="link-card service-card" href="FindDoctor.aspx?specialisation=Gynaecologist">
                    <img src="Images/photos/service-womens-health.jpg" alt="A nurse welcoming a patient at reception" loading="lazy" />
                    <span class="service-label"><span class="icon-tile"><i class="bi bi-gender-female"></i></span>Women's health<i class="bi bi-arrow-right"></i></span>
                </a>
            </div>
            <div class="col-md-6 col-lg-4">
                <a class="link-card service-card" href="FindDoctor.aspx?specialisation=Clinic">
                    <img src="Images/photos/service-clinics.jpg" alt="A community clinic entrance" loading="lazy" />
                    <span class="service-label"><span class="icon-tile"><i class="bi bi-hospital"></i></span>Community clinics<i class="bi bi-arrow-right"></i></span>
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
        <div class="card card-soft p-3 p-md-4">
            <div class="row g-4 align-items-center">
                <div class="col-md-5">
                    <img class="practitioner-photo" src="Images/photos/practitioners.jpg" alt="A modern medical centre" loading="lazy" />
                </div>
                <div class="col-md-7 px-md-4">
                    <div class="eyebrow mb-2">For practitioners</div>
                    <h2 class="mb-2">Fill your diary, not your inbox.</h2>
                    <p class="text-muted mb-4">Publish your availability and accept bookings from one simple dashboard.</p>
                    <a class="btn btn-brand btn-lg" href="DoctorRegister.aspx">Register your practice</a>
                </div>
            </div>
        </div>
    </section>

</asp:Content>
