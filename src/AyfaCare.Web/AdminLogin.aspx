<%@ Page Title="Management sign in" Language="C#" MasterPageFile="~/Auth.Master" AutoEventWireup="true" CodeBehind="AdminLogin.aspx.cs" Inherits="AyfaCare.Web.AdminLoginPage" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="eyebrow mb-3">Management</div>
    <h1 class="mb-2">Welcome back</h1>
    <p class="fs-5 text-muted mb-4">Sign in to see bookings across the platform.</p>

    <asp:Label ID="lblMessage" runat="server" Visible="false" />

    <asp:Panel ID="pnlLogin" runat="server" DefaultButton="btnLogin">
        <div class="mb-4">
            <label for="<%= txtUsername.ClientID %>" class="form-label fs-5">Username</label>
            <div class="input-icon">
                <i class="bi bi-person"></i>
                <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control form-control-lg"  required="required" autocomplete="username" />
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

</asp:Content>
