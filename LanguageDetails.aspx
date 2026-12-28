<%@ Page Title="Language" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="LanguageDetails.aspx.cs" Inherits="LinguaLeapWebForms.LanguageDetails" %>

<asp:Content ID="TitleSection" ContentPlaceHolderID="TitleContent" runat="server">Language</asp:Content>

<asp:Content ID="BodySection" ContentPlaceHolderID="MainContent" runat="server">

    <nav aria-label="breadcrumb">
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="<%: ResolveUrl("~/Languages.aspx") %>">Languages</a></li>
            <li class="breadcrumb-item active" aria-current="page"><asp:Literal ID="CrumbName" runat="server" /></li>
        </ol>
    </nav>

    <section>
        <%-- Language heading banner. --%>
        <header class="mb-4 p-4 rounded" style="background-color: var(--ll-surface-1); border: 1px solid var(--ll-border);">
            <h1><asp:Literal ID="LanguageName" runat="server" /></h1>
            <p class="lead text-muted mb-0"><asp:Literal ID="LanguageDescription" runat="server" /></p>
        </header>

        <asp:PlaceHolder ID="GuestNotice" runat="server" Visible="false">
            <aside class="alert alert-info">
                You are browsing as a guest. The first lesson is open to everyone &mdash;
                <a href="<%: ResolveUrl("~/Account/Register.aspx") %>">create a free account</a>
                to unlock the rest, take the quizzes, and track your progress.
            </aside>
        </asp:PlaceHolder>

        <asp:PlaceHolder ID="EmptyState" runat="server" Visible="false">
            <p class="alert alert-warning">This language has no lessons yet.</p>
        </asp:PlaceHolder>

        <asp:Repeater ID="LessonList" runat="server">
            <HeaderTemplate>
                <ol class="list-group list-group-numbered">
            </HeaderTemplate>
            <ItemTemplate>
                <li class="list-group-item d-flex justify-content-between align-items-start">
                    <div class="ms-2 me-auto">
                        <div class="fw-semibold"><%#: Eval("Title") %></div>
                        <small class="text-muted"><%# Eval("QuizLabel") %></small>
                    </div>
                    <%# Eval("ActionHtml") %>
                </li>
            </ItemTemplate>
            <FooterTemplate>
                </ol>
            </FooterTemplate>
        </asp:Repeater>
    </section>

</asp:Content>
