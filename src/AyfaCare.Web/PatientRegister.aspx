<%@ Page Title="Patient registration" Language="C#" MasterPageFile="~/Auth.Master" AutoEventWireup="true" CodeBehind="PatientRegister.aspx.cs" Inherits="AyfaCare.Web.PatientRegisterPage" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="eyebrow mb-3">Patient portal</div>
    <h1 class="mb-2">Create your account</h1>
    <p class="fs-5 text-muted mb-4">It takes a minute, and then you can book with any doctor on Ayfa Care.</p>
    <div>
        <div>
            <asp:Label ID="lblMessage" runat="server" Visible="false" />

            <div class="row g-3">
                <div class="col-sm-6">
                    <label for="<%= txtFullName.ClientID %>" class="form-label">Full name</label>
                    <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" MaxLength="100" required="required" />
                </div>
                <div class="col-sm-6">
                    <label for="<%= txtEmail.ClientID %>" class="form-label">Email address</label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" MaxLength="256" required="required" />
                </div>
                <div class="col-sm-6">
                    <label for="<%= txtPhone.ClientID %>" class="form-label">Phone number</label>
                    <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" TextMode="Phone" placeholder="082 123 4567" required="required" />
                </div>
                <div class="col-sm-6">
                    <label for="<%= txtDateOfBirth.ClientID %>" class="form-label">Date of birth</label>
                    <asp:TextBox ID="txtDateOfBirth" runat="server" CssClass="form-control" TextMode="Date" required="required" />
                </div>
                <div class="col-sm-6">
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
                <div class="col-sm-6">
                    <label for="<%= txtPassword.ClientID %>" class="form-label">Password</label>
                    <div class="input-icon">
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control has-toggle" TextMode="Password" required="required" />
                        <button type="button" class="toggle-password" aria-label="Show password"><i class="bi bi-eye"></i></button>
                    </div>
                    <div class="form-text">At least 8 characters with an uppercase letter, a lowercase letter and a number.</div>
                </div>
                <div class="col-sm-6">
                    <label for="<%= txtConfirmPassword.ClientID %>" class="form-label">Confirm password</label>
                    <div class="input-icon">
                        <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control has-toggle" TextMode="Password" required="required" />
                        <button type="button" class="toggle-password" aria-label="Show password"><i class="bi bi-eye"></i></button>
                    </div>
                </div>
            </div>

            <div class="d-flex flex-wrap gap-3 justify-content-between align-items-center mt-4">
                <span>Already registered? <a href="PatientLogin.aspx">Sign in</a></span>
                <asp:Button ID="btnRegister" runat="server" Text="Create account" CssClass="btn btn-brand btn-lg" OnClick="btnRegister_Click" />
            </div>
        </div>
    </div>
</asp:Content>
