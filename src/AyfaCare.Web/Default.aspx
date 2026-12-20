<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="AyfaCare.Web.DefaultPage" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">

    <section class="hero p-5 mb-5 shadow-sm">
        <div class="row align-items-center">
            <div class="col-lg-8">
                <h1 class="display-5 fw-semibold">Book a doctor in minutes</h1>
                <p class="lead mb-4">
                    AyfaCare connects patients with general practitioners, dentists, gynaecologists and clinics.
                    Browse practitioners, see their open time slots and request an appointment online.
                </p>
                <a class="btn btn-light btn-lg me-2" href="FindDoctor.aspx">Find a doctor</a>
                <a class="btn btn-outline-light btn-lg" href="PatientRegister.aspx">Create an account</a>
            </div>
            <div class="col-lg-4 text-center d-none d-lg-block">
                <img src="Images/healthcare.png" alt="" class="img-fluid" style="max-height: 220px" />
            </div>
        </div>
    </section>

    <h2 class="h3 mb-4 text-center">How it works</h2>
    <div class="row g-4 mb-5">
        <div class="col-md-4">
            <div class="card h-100 shadow-sm">
                <div class="card-body">
                    <img src="Images/icons/stethoscope.png" alt="" class="feature-icon mb-3" />
                    <h3 class="h5">1. Choose a practitioner</h3>
                    <p class="text-muted mb-0">Filter by specialisation or search by name, hospital or area.</p>
                </div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="card h-100 shadow-sm">
                <div class="card-body">
                    <img src="Images/icons/maps-and-flags.png" alt="" class="feature-icon mb-3" />
                    <h3 class="h5">2. Pick an open slot</h3>
                    <p class="text-muted mb-0">Doctors publish their own availability, so you only see times that are really free.</p>
                </div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="card h-100 shadow-sm">
                <div class="card-body">
                    <img src="Images/icons/email.png" alt="" class="feature-icon mb-3" />
                    <h3 class="h5">3. Get confirmed</h3>
                    <p class="text-muted mb-0">The doctor accepts or declines your request and you can track it under My appointments.</p>
                </div>
            </div>
        </div>
    </div>

    <div class="card shadow-sm">
        <div class="card-body d-md-flex justify-content-between align-items-center">
            <div>
                <h2 class="h5 mb-1">Are you a healthcare practitioner?</h2>
                <p class="text-muted mb-md-0">Register your practice, publish your availability and manage bookings in one place.</p>
            </div>
            <a class="btn btn-brand" href="DoctorRegister.aspx">Register as a doctor</a>
        </div>
    </div>

</asp:Content>
