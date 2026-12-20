<%@ Page Title="Doctor profile" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DoctorProfile.aspx.cs" Inherits="AyfaCare.Web.DoctorProfilePage" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <p><a href="FindDoctor.aspx">&larr; Back to all doctors</a></p>

    <asp:PlaceHolder ID="phNotFound" runat="server" Visible="false">
        <div class="alert alert-warning">We could not find that doctor.</div>
    </asp:PlaceHolder>

    <asp:Panel ID="pnlProfile" runat="server">
        <div class="row g-4">
            <div class="col-lg-4">
                <div class="card shadow-sm text-center">
                    <div class="card-body">
                        <asp:Image ID="imgPhoto" runat="server" CssClass="doctor-photo-lg mb-3" AlternateText="" />
                        <h1 class="h4"><asp:Literal ID="litName" runat="server" Mode="Encode" /></h1>
                        <p class="text-brand fw-semibold mb-3"><asp:Literal ID="litSpecialisation" runat="server" Mode="Encode" /></p>
                        <ul class="list-unstyled text-start small mb-0">
                            <li class="mb-2"><img src="Images/hospital.png" alt="" class="icon-inline" /><asp:Literal ID="litHospital" runat="server" Mode="Encode" /></li>
                            <li class="mb-2"><img src="Images/icons/maps-and-flags.png" alt="" class="icon-inline" /><asp:Literal ID="litAddress" runat="server" Mode="Encode" /></li>
                            <li class="mb-2"><img src="Images/icons/phone.png" alt="" class="icon-inline" /><asp:Literal ID="litPhone" runat="server" Mode="Encode" /></li>
                            <li><img src="Images/icons/email.png" alt="" class="icon-inline" /><asp:Literal ID="litEmail" runat="server" Mode="Encode" /></li>
                        </ul>
                    </div>
                </div>
            </div>

            <div class="col-lg-8">
                <div class="card shadow-sm">
                    <div class="card-header bg-white"><h2 class="h5 mb-0">Available time slots</h2></div>
                    <div class="card-body">
                        <asp:GridView ID="gvSlots" runat="server" AutoGenerateColumns="False" GridLines="None"
                            CssClass="table table-hover align-middle mb-0" UseAccessibleHeader="true"
                            EmptyDataText="This doctor has no open slots at the moment. Please check again later.">
                            <Columns>
                                <asp:BoundField DataField="Date" HeaderText="Date" DataFormatString="{0:ddd, d MMM yyyy}" />
                                <asp:TemplateField HeaderText="Time">
                                    <ItemTemplate><%# string.Format("{0:hh\\:mm} - {1:hh\\:mm}", Eval("StartTime"), Eval("EndTime")) %></ItemTemplate>
                                </asp:TemplateField>
                                <asp:HyperLinkField Text="Book" DataNavigateUrlFields="Id"
                                    DataNavigateUrlFormatString="~/BookAppointment.aspx?slot={0}"
                                    ControlStyle-CssClass="btn btn-sm btn-brand" ItemStyle-CssClass="text-end" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>
</asp:Content>
