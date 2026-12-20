<%@ Page Title="Doctor sign in" Language="C#" MasterPageFile="~/Auth.Master" AutoEventWireup="true" CodeBehind="DoctorLogin.aspx.cs" Inherits="AyfaCare.Web.DoctorLoginPage" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="eyebrow mb-3">Doctor portal</div>
    <h1 class="mb-2">Welcome back</h1>
    <p class="fs-5 text-muted mb-4">Sign in to manage your availability and appointment requests.</p>

    <asp:Label ID="lblMessage" runat="server" Visible="false" />

    <asp:Panel ID="pnlLogin" runat="server" DefaultButton="btnLogin">
        <div class="mb-4">
            <label for="<%= txtEmail.ClientID %>" class="form-label fs-5">Email address</label>
            <div class="input-icon">
                <i class="bi bi-envelope"></i>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control form-control-lg" TextMode="Email" required="required" autocomplete="username" />
            </div>
        </div>
        <div class="mb-4">
            <label for="<%= txtPassword.ClientID %>" class="form-label fs-5">Password</label>
            <div class="input-icon">
                <i class="bi bi-lock"></i>
                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control form-control-lg has-toggle" TextMode="Password" required="required" autocomplete="current-password" />
                <button type="button" class="toggle-password" aria-label="Show password"><i class="bi bi-eye"></i></button>
            </div>
        </div>
        <div class="d-grid mb-4">
            <asp:Button ID="btnLogin" runat="server" Text="Sign in" CssClass="btn btn-brand btn-lg" OnClick="btnLogin_Click" />
        </div>
    </asp:Panel>
    <p class="text-center fs-5">New to Ayfa Care? <a class="fw-semibold" href="DoctorRegister.aspx">Register your practice</a></p>
    <p class="text-center text-muted">Looking for a doctor? <a href="PatientLogin.aspx">Patient sign in</a></p>
</asp:Content>
