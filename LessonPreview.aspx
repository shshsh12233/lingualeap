<%@ Page Title="Lesson" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="LessonPreview.aspx.cs" Inherits="LinguaLeapWebForms.LessonPreview" %>
<%@ MasterType VirtualPath="~/Site.master" %>

<asp:Content ID="TitleSection" ContentPlaceHolderID="TitleContent" runat="server">Lesson</asp:Content>

<asp:Content ID="HeadSection" ContentPlaceHolderID="HeadContent" runat="server">
    <%-- Lesson typography lives in the shared Content/site.css. --%>
</asp:Content>

<asp:Content ID="BodySection" ContentPlaceHolderID="MainContent" runat="server">

    <nav aria-label="breadcrumb">
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="<%: ResolveUrl("~/Languages.aspx") %>">Languages</a></li>
            <li class="breadcrumb-item">
                <asp:HyperLink ID="LanguageCrumb" runat="server" />
            </li>
            <li class="breadcrumb-item active" aria-current="page"><asp:Literal ID="CrumbTitle" runat="server" /></li>
        </ol>
    </nav>

    <%-- The lesson body is only written when access is allowed, so a locked lesson never ships it. --%>
    <asp:PlaceHolder ID="LessonPanel" runat="server" Visible="false">
        <article>
            <header class="mb-3">
                <asp:PlaceHolder ID="FreeBadge" runat="server" Visible="false">
                    <span class="badge bg-success mb-2">Free sample lesson</span>
                </asp:PlaceHolder>
                <h1><asp:Literal ID="LessonTitle" runat="server" /></h1>
                <p class="text-muted"><asp:Literal ID="LessonMeta" runat="server" /></p>
            </header>

            <section class="lesson-body" data-ll-voice="<%: VoiceCode %>">
                <asp:Literal ID="LessonBody" runat="server" Mode="PassThrough" />
            </section>
        </article>

        <hr />

        <aside class="text-center py-3">
            <asp:PlaceHolder ID="SignUpPrompt" runat="server" Visible="false">
                <h2 class="h5">Enjoyed that?</h2>
                <p class="text-muted">
                    Create a free account to unlock every lesson, take the quizzes, and start a
                    daily learning streak.
                </p>
                <div class="ll-actions justify-content-center">
                    <a class="btn btn-primary" href="<%: ResolveUrl("~/Account/Register.aspx") %>">Create a free account</a>
                    <a class="btn btn-outline-secondary" href="<%: ResolveUrl("~/Account/Login.aspx") %>">Sign in</a>
                </div>
            </asp:PlaceHolder>
            <asp:HyperLink ID="BackLink" runat="server" CssClass="d-block mt-3" />
        </aside>
    </asp:PlaceHolder>

    <asp:PlaceHolder ID="LockedPanel" runat="server" Visible="false">
        <section class="text-center py-4">
            <header>
                <h1 class="h3">This lesson is for members</h1>
            </header>
            <article>
                <p class="lead text-muted">
                    &ldquo;<asp:Literal ID="LockedTitle" runat="server" />&rdquo; is part of the full course.
                </p>
                <p>
                    Only the first lesson of each language is open to guests. Creating an account
                    is free, and it also lets you take the self-assessment quizzes and track your
                    progress.
                </p>
                <div class="ll-actions justify-content-center mt-4 mb-3">
                    <a class="btn btn-primary" href="<%: ResolveUrl("~/Account/Register.aspx") %>">Create a free account</a>
                    <a class="btn btn-outline-secondary" href="<%: ResolveUrl("~/Account/Login.aspx") %>">Sign in</a>
                </div>
                <asp:HyperLink ID="LockedBackLink" runat="server" />
            </article>
        </section>
    </asp:PlaceHolder>

    <%-- Listen buttons: speaker icons that read lesson words aloud with the browser's own voices. --%>
    <script src="<%: Master.Asset("~/Scripts/pronounce.js") %>"></script>

</asp:Content>
