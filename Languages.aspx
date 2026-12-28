<%@ Page Title="Languages" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="Languages.aspx.cs" Inherits="LinguaLeapWebForms.Languages" %>
<%-- All languages as cards, each linking to its lessons. --%>

<asp:Content ID="TitleSection" ContentPlaceHolderID="TitleContent" runat="server">Languages</asp:Content>

<asp:Content ID="BodySection" ContentPlaceHolderID="MainContent" runat="server">

    <section>
        <header class="mb-4">
            <h1>Languages</h1>
            <p class="lead text-muted">
                Browse the courses below. The first lesson of every language is free to read
                &mdash; no account needed.
            </p>
        </header>

        <asp:PlaceHolder ID="EmptyState" runat="server" Visible="false">
            <p class="alert alert-info">No languages have been published yet. Please check back soon.</p>
        </asp:PlaceHolder>

        <asp:Repeater ID="LanguageList" runat="server">
            <HeaderTemplate>
                <div class="row row-cols-1 row-cols-md-2 g-4">
            </HeaderTemplate>
            <ItemTemplate>
                <div class="col">
                    <article class="card h-100">
                        <div class="card-body">
                            <div class="d-flex align-items-center gap-3 mb-2">
                                <span class='<%# Language.BadgeCssClass(Container.ItemIndex) %>'><%#: Language.BadgeCode(Eval("Name")) %></span>
                                <h2 class="card-title h4 mb-0"><%#: Eval("Name") %></h2>
                            </div>
                            <p class="card-text"><%#: Eval("Description") %></p>
                        </div>
                        <footer class="card-footer bg-transparent d-flex justify-content-between align-items-center">
                            <span class="text-muted small"><%# Eval("LessonLabel") %></span>
                            <a class="btn btn-primary btn-sm"
                               href='<%# ResolveUrl("~/LanguageDetails.aspx?id=" + Eval("Id")) %>'>
                                View lessons
                            </a>
                        </footer>
                    </article>
                </div>
            </ItemTemplate>
            <FooterTemplate>
                </div>
            </FooterTemplate>
        </asp:Repeater>
    </section>

</asp:Content>
