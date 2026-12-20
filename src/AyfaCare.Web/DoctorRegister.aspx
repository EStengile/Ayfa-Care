<%@ Page Title="Doctor registration" Language="C#" MasterPageFile="~/Auth.Master" AutoEventWireup="true" CodeBehind="DoctorRegister.aspx.cs" Inherits="AyfaCare.Web.DoctorRegisterPage" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="eyebrow mb-3">Doctor portal</div>
    <h1 class="mb-2">Register your practice</h1>
    <p class="fs-5 text-muted mb-4">Publish your availability and start receiving bookings.</p>
    <div>
        <div>
            <asp:Label ID="lblMessage" runat="server" Visible="false" />

            <div class="row g-3">
                <div class="col-sm-6">
                    <label for="<%= txtFullName.ClientID %>" class="form-label">Full name</label>
                    <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" MaxLength="100" required="required" />
                </div>
                <div class="col-sm-6">
                    <label for="<%= ddlSpecialisation.ClientID %>" class="form-label">Specialisation</label>
                    <asp:DropDownList ID="ddlSpecialisation" runat="server" CssClass="form-select" />
                </div>
                <div class="col-sm-6">
                    <label for="<%= txtEmail.ClientID %>" class="form-label">Email address</label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" MaxLength="256" required="required" />
                </div>
                <div class="col-sm-6">
                    <label for="<%= txtPhone.ClientID %>" class="form-label">Practice phone number</label>
                    <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" TextMode="Phone" placeholder="011 123 4567" required="required" />
                </div>
                <div class="col-sm-6">
                    <label for="<%= txtLicence.ClientID %>" class="form-label">HPCSA practice licence number</label>
                    <asp:TextBox ID="txtLicence" runat="server" CssClass="form-control" MaxLength="50" required="required" />
                </div>
                <div class="col-sm-6">
                    <label for="<%= txtHospital.ClientID %>" class="form-label">Hospital or practice name</label>
                    <asp:TextBox ID="txtHospital" runat="server" CssClass="form-control" MaxLength="150" required="required" />
                </div>
                <div class="col-12">
                    <label for="<%= txtAddress.ClientID %>" class="form-label">Practice address</label>
                    <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" MaxLength="250" required="required" />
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
                <div class="col-sm-8">
                    <label for="<%= fuPhoto.ClientID %>" class="form-label">Profile photo (JPG or PNG, max 2 MB)</label>
                    <asp:FileUpload ID="fuPhoto" runat="server" CssClass="form-control" accept=".jpg,.jpeg,.png" onchange="previewPhoto(this)" />
                </div>
                <div class="col-sm-4 text-center">
                    <img id="photoPreview" src="Images/logo-mark.svg" alt="Photo preview" class="doctor-photo-lg p-3" />
                </div>
            </div>

            <div class="d-flex flex-wrap gap-3 justify-content-between align-items-center mt-4">
                <span>Already registered? <a href="DoctorLogin.aspx">Sign in</a></span>
                <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="btn btn-brand btn-lg" OnClick="btnRegister_Click" />
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Scripts" ContentPlaceHolderID="ScriptsContent" runat="server">
    <script>
        function previewPhoto(input) {
            if (input.files && input.files[0]) {
                var reader = new FileReader();
                reader.onload = function (e) { document.getElementById("photoPreview").src = e.target.result; };
                reader.readAsDataURL(input.files[0]);
            }
        }
    </script>
</asp:Content>
