<%@ Page Title="Find a doctor" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FindDoctor.aspx.cs" Inherits="AyfaCare.Web.FindDoctorPage" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Label ID="lblMessage" runat="server" Visible="false" />

    <div class="d-md-flex justify-content-between align-items-end mb-4">
        <div>
            <h1 class="h3 mb-1">Find a doctor</h1>
            <p class="text-muted mb-md-0">Choose a practitioner to see their available time slots.</p>
        </div>
    </div>

    <asp:Panel ID="pnlSearch" runat="server" DefaultButton="btnSearch" CssClass="card shadow-sm mb-4">
        <div class="card-body row g-2 align-items-end">
            <div class="col-md-4">
                <label for="<%= ddlSpecialisation.ClientID %>" class="form-label">Specialisation</label>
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
                    <div class="card h-100 shadow-sm">
                        <div class="card-body d-flex">
                            <img class="doctor-photo me-3 flex-shrink-0" alt=""
                                 src="<%#: ResolveUrl(string.IsNullOrEmpty(Item.PhotoPath) ? "~/Images/user.png" : Item.PhotoPath) %>" />
                            <div>
                                <h2 class="h5 mb-1"><%#: Item.DisplayName %></h2>
                                <div class="small text-muted mb-2">
                                    <img src="Images/icons/stethoscope.png" alt="" class="icon-inline" /><%#: Item.Specialisation %><br />
                                    <img src="Images/hospital.png" alt="" class="icon-inline" /><%#: Item.Hospital %><br />
                                    <img src="Images/icons/maps-and-flags.png" alt="" class="icon-inline" /><%#: Item.Address %>
                                </div>
                                <a class="btn btn-sm btn-outline-primary" href="DoctorProfile.aspx?id=<%# Item.Id %>">View availability</a>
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
</asp:Content>
