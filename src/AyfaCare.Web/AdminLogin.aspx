<%@ Page Title="Management sign in" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminLogin.aspx.cs" Inherits="AyfaCare.Web.AdminLoginPage" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card shadow-sm mx-auto auth-card">
        <div class="card-body p-4">
            <div class="text-center mb-4">
                <img src="Images/user.png" alt="" width="64" height="64" />
                <h1 class="h4 mt-3">Management sign in</h1>
            </div>

            <asp:Label ID="lblMessage" runat="server" Visible="false" />

            <div class="mb-3">
                <label for="<%= txtUsername.ClientID %>" class="form-label">Username</label>
                <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" required="required" />
            </div>
            <div class="mb-4">
                <label for="<%= txtPassword.ClientID %>" class="form-label">Password</label>
                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" required="required" />
            </div>
            <div class="d-grid">
                <asp:Button ID="btnLogin" runat="server" Text="Sign in" CssClass="btn btn-brand" OnClick="btnLogin_Click" />
            </div>

        </div>
    </div>
</asp:Content>
