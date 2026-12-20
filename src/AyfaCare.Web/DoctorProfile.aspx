<%@ Page Title="Doctor profile" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DoctorProfile.aspx.cs" Inherits="AyfaCare.Web.DoctorProfilePage" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
<div class="<%= ContentContainerCss %>">
    <p><a class="text-decoration-none fw-semibold" href="FindDoctor.aspx"><i class="bi bi-arrow-left me-1"></i>All doctors</a></p>

    <asp:PlaceHolder ID="phNotFound" runat="server" Visible="false">
        <div class="alert alert-warning">We could not find that doctor.</div>
    </asp:PlaceHolder>

    <asp:Panel ID="pnlProfile" runat="server">
        <div class="row g-4">
            <div class="col-lg-4">
                <div class="card text-center">
                    <div class="card-body">
                        <div class="mb-3"><asp:Literal ID="litPhoto" runat="server" Mode="PassThrough" /></div>
                        <h1 class="h2"><asp:Literal ID="litName" runat="server" Mode="Encode" /></h1>
                        <p class="text-brand fw-semibold mb-3"><asp:Literal ID="litSpecialisation" runat="server" Mode="Encode" /></p>
                        <ul class="list-unstyled text-start small mb-0">
                            <li class="mb-2"><i class="bi bi-hospital text-accent me-2"></i><asp:Literal ID="litHospital" runat="server" Mode="Encode" /></li>
                            <li class="mb-2"><i class="bi bi-geo-alt text-accent me-2"></i><asp:Literal ID="litAddress" runat="server" Mode="Encode" /></li>
                            <li class="mb-2"><i class="bi bi-telephone text-accent me-2"></i><asp:Literal ID="litPhone" runat="server" Mode="Encode" /></li>
                            <li><i class="bi bi-envelope text-accent me-2"></i><asp:Literal ID="litEmail" runat="server" Mode="Encode" /></li>
                        </ul>
                    </div>
                </div>
            </div>

            <div class="col-lg-8">
                <div class="card">
                    <div class="card-header bg-white py-3"><h2 class="card-title-serif fs-4 mb-0">Available time slots</h2></div>
                    <div class="card-body">
                        <asp:GridView ID="gvSlots" runat="server" AutoGenerateColumns="False" GridLines="None"
                            CssClass="table table-clean table-hover" UseAccessibleHeader="true"
                            EmptyDataText="This doctor has no open slots at the moment. Please check again later.">
                            <Columns>
                                <asp:BoundField DataField="Date" HeaderText="Date" DataFormatString="{0:ddd, d MMM yyyy}" />
                                <asp:TemplateField HeaderText="Time">
                                    <ItemTemplate><%# string.Format("{0:hh\\:mm} - {1:hh\\:mm}", Eval("StartTime"), Eval("EndTime")) %></ItemTemplate>
                                </asp:TemplateField>
                                <asp:HyperLinkField Text="Book" DataNavigateUrlFields="Id"
                                    DataNavigateUrlFormatString="~/BookAppointment.aspx?slot={0}"
                                    ControlStyle-CssClass="btn btn-sm btn-brand px-3" ItemStyle-CssClass="text-end" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>
</div>
</asp:Content>
