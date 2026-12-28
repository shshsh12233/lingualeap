<%@ Page Title="Page not found" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="NotFound.aspx.cs" Inherits="LinguaLeapWebForms.NotFound" %>
<%-- Friendly 404 page for addresses that don't exist (set up in Web.config). --%>

<asp:Content ID="TitleSection" ContentPlaceHolderID="TitleContent" runat="server">Page not found</asp:Content>

<asp:Content ID="BodySection" ContentPlaceHolderID="MainContent" runat="server">

    <section class="text-center py-5">
        <div class="ll-empty-icon mx-auto mb-3" style="width: 64px; height: 64px;">&#128270;</div>
        <h1 class="h3">We couldn't find that page</h1>
        <p class="lead text-muted">It may have been moved or deleted, or the link may be mistyped.</p>
        <div class="ll-actions justify-content-center mt-3">
            <a class="btn btn-primary" href="<%: ResolveUrl("~/Default.aspx") %>">Go to the home page</a>
            <a class="btn btn-outline-secondary" href="<%: ResolveUrl("~/Languages.aspx") %>">Browse languages</a>
        </div>
    </section>

</asp:Content>
