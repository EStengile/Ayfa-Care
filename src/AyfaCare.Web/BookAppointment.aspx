<%@ Page Title="Book appointment" Language="C#" MasterPageFile="~/Portal.Master" AutoEventWireup="true" CodeBehind="BookAppointment.aspx.cs" Inherits="AyfaCare.Web.BookAppointmentPage" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card mx-auto form-card">
        <div class="card-header bg-white py-3">
            <h2 class="card-title-serif mb-0">Confirm your appointment</h2>
        </div>
        <div class="card-body">
            <asp:Label ID="lblMessage" runat="server" Visible="false" />

            <asp:Panel ID="pnlBooking" runat="server">
                <dl class="row">
                    <dt class="col-sm-3">Doctor</dt>
                    <dd class="col-sm-9"><asp:Literal ID="litDoctor" runat="server" Mode="Encode" /></dd>
                    <dt class="col-sm-3">Where</dt>
                    <dd class="col-sm-9"><asp:Literal ID="litLocation" runat="server" Mode="Encode" /></dd>
                    <dt class="col-sm-3">When</dt>
                    <dd class="col-sm-9"><asp:Literal ID="litWhen" runat="server" Mode="Encode" /></dd>
                    <dt class="col-sm-3">Patient</dt>
                    <dd class="col-sm-9"><asp:Literal ID="litPatient" runat="server" Mode="Encode" /></dd>
                </dl>

                <div class="mb-3">
                    <label for="<%= txtReason.ClientID %>" class="form-label">Reason for your visit</label>
                    <asp:TextBox ID="txtReason" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" MaxLength="500"
                        placeholder="Briefly describe your symptoms or what you need help with." required="required" />
                </div>

                <div class="d-flex justify-content-between">
                    <asp:HyperLink ID="lnkBack" runat="server" CssClass="btn btn-outline-secondary" Text="Choose another time" />
                    <asp:Button ID="btnConfirm" runat="server" Text="Request appointment" CssClass="btn btn-brand" OnClick="btnConfirm_Click" />
                </div>
            </asp:Panel>
        </div>
    </div>
</asp:Content>
