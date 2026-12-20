<%@ Page Title="Patient registration" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PatientRegister.aspx.cs" Inherits="AyfaCare.Web.PatientRegisterPage" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card shadow-sm mx-auto form-card">
        <div class="card-header bg-brand text-white">
            <h1 class="h4 mb-0">Create your patient account</h1>
        </div>
        <div class="card-body">
            <asp:Label ID="lblMessage" runat="server" Visible="false" />

            <div class="row g-3">
                <div class="col-md-6">
                    <label for="<%= txtFullName.ClientID %>" class="form-label">Full name</label>
                    <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" MaxLength="100" required="required" />
                </div>
                <div class="col-md-6">
                    <label for="<%= txtEmail.ClientID %>" class="form-label">Email address</label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" MaxLength="256" required="required" />
                </div>
                <div class="col-md-6">
                    <label for="<%= txtPhone.ClientID %>" class="form-label">Phone number</label>
                    <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" TextMode="Phone" placeholder="082 123 4567" required="required" />
                </div>
                <div class="col-md-3">
                    <label for="<%= txtDateOfBirth.ClientID %>" class="form-label">Date of birth</label>
                    <asp:TextBox ID="txtDateOfBirth" runat="server" CssClass="form-control" TextMode="Date" required="required" />
                </div>
                <div class="col-md-3">
                    <label for="<%= ddlGender.ClientID %>" class="form-label">Gender</label>
                    <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select">
                        <asp:ListItem Text="Prefer not to say" Value="" />
                        <asp:ListItem Text="Female" Value="Female" />
                        <asp:ListItem Text="Male" Value="Male" />
                        <asp:ListItem Text="Other" Value="Other" />
                    </asp:DropDownList>
                </div>
                <div class="col-12">
                    <label for="<%= txtAddress.ClientID %>" class="form-label">Address</label>
                    <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" MaxLength="250" />
                </div>
                <div class="col-md-6">
                    <label for="<%= txtPassword.ClientID %>" class="form-label">Password</label>
                    <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" required="required" />
                    <div class="form-text">At least 8 characters with an uppercase letter, a lowercase letter and a number.</div>
                </div>
                <div class="col-md-6">
                    <label for="<%= txtConfirmPassword.ClientID %>" class="form-label">Confirm password</label>
                    <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password" required="required" />
                </div>
            </div>

            <div class="d-flex justify-content-between align-items-center mt-4">
                <span>Already registered? <a href="PatientLogin.aspx">Sign in</a></span>
                <asp:Button ID="btnRegister" runat="server" Text="Create account" CssClass="btn btn-brand" OnClick="btnRegister_Click" />
            </div>
        </div>
    </div>
</asp:Content>
