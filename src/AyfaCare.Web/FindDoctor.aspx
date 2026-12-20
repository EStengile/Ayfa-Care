<%@ Page Title="Find a doctor" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FindDoctor.aspx.cs" Inherits="AyfaCare.Web.FindDoctorPage" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
<div class="<%= ContentContainerCss %>">
    <asp:Label ID="lblMessage" runat="server" Visible="false" />

    <% if (!InPortal) { %>
    <div class="eyebrow mb-2">Our doctors</div>
    <h1 class="section-title mb-2">Find a doctor</h1>
    <% } %>
    <p class="fs-5 text-muted mb-4">Choose a practitioner to see their open time slots and book.</p>

    <asp:Panel ID="pnlSearch" runat="server" DefaultButton="btnSearch" CssClass="card mb-4">
        <div class="card-body row g-2 align-items-end">
            <div class="col-md-4">
                <label for="<%= ddlSpecialisation.ClientID %>" class="form-label">Service</label>
                <asp:DropDownList ID="ddlSpecialisation" runat="server" CssClass="form-select" />
            </div>
            <div class="col-md-6">
                <label for="<%= txtSearch.ClientID %>" class="form-label">Name, hospital or area</label>
                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="e.g. Soweto" />
            </div>
            <div class="col-md-2 d-grid">
                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-brand" OnClick="btnSearch_Click" />
            </div>
        </div>
    </asp:Panel>

    <div class="row g-4">
        <asp:Repeater ID="rptDoctors" runat="server" ItemType="AyfaCare.Core.Models.Doctor">
            <ItemTemplate>
                <div class="col-md-6 col-lg-4">
                    <div class="card h-100">
                        <div class="card-body d-flex gap-3 p-4">
                            <%# PhotoHtml(Item) %>
                            <div class="flex-grow-1">
                                <h2 class="h4 mb-1"><%#: Item.DisplayName %></h2>
                                <div class="text-muted mb-3">
                                    <i class="bi bi-heart-pulse text-accent me-2"></i><%#: Item.Specialisation %><br />
                                    <i class="bi bi-hospital text-accent me-2"></i><%#: Item.Hospital %><br />
                                    <i class="bi bi-geo-alt text-accent me-2"></i><%#: Item.Address %>
                                </div>
                                <a class="btn btn-outline-brand btn-sm" href="DoctorProfile.aspx?id=<%# Item.Id %>">View availability <i class="bi bi-arrow-right ms-1"></i></a>
                            </div>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <asp:PlaceHolder ID="phNoResults" runat="server" Visible="false">
        <div class="text-center text-muted py-5">No doctors match your search. Try a different specialisation or keyword.</div>
    </asp:PlaceHolder>
</div>
</asp:Content>
