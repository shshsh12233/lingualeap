<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="LinguaLeapWebForms.Default" %>

<asp:Content ID="TitleSection" ContentPlaceHolderID="TitleContent" runat="server">Home</asp:Content>

<asp:Content ID="HeadSection" ContentPlaceHolderID="HeadContent" runat="server">
    <%-- Homepage-only styles (the hero panel). --%>
    <style>
        .hero {
            background: linear-gradient(150deg, var(--ll-primary-light) 0%, var(--ll-surface) 65%);
            border: 1px solid var(--ll-border);
            border-radius: 20px;
            padding: 3.25rem 1.5rem;
            margin-bottom: 2.5rem;
        }

        .hero h1 {
            font-size: clamp(2.2rem, 6vw, 3.4rem);
            margin-bottom: .5rem;
        }

        .hero .hero-accent {
            color: var(--ll-primary);
        }

        .step-number {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            width: 2.1rem;
            height: 2.1rem;
            border-radius: 50%;
            background-color: var(--ll-primary);
            color: #fff;
            font-weight: 700;
            margin-bottom: .6rem;
        }
    </style>
</asp:Content>

<asp:Content ID="BodySection" ContentPlaceHolderID="MainContent" runat="server">

    <section class="hero text-center">
        <header>
            <h1>Learn a language, <span class="hero-accent">one lesson at a time</span></h1>
            <%-- Inline style: only this paragraph needs it. --%>
            <p class="lead mx-auto" style="max-width: 34rem;">
                Short lessons, quizzes that mark themselves, and a streak that rewards
                turning up. Self-paced, and free to start.
            </p>
        </header>
        <article class="mt-4">
            <asp:PlaceHolder ID="GuestCta" runat="server" Visible="false">
                <%-- Wrapping row with a gap, so the buttons don't touch when they stack on a phone. --%>
                <div class="ll-actions justify-content-center">
                    <a class="btn btn-primary btn-lg" href="<%: ResolveUrl("~/Account/Register.aspx") %>">
                        Start learning &mdash; it&rsquo;s free
                    </a>
                    <a class="btn btn-outline-secondary btn-lg" href="<%: ResolveUrl("~/Languages.aspx") %>">
                        Browse languages
                    </a>
                </div>
                <p class="text-muted small mt-3 mb-0">
                    No account needed to read the first lesson of any language.
                </p>
            </asp:PlaceHolder>
            <asp:PlaceHolder ID="MemberCta" runat="server" Visible="false">
                <a class="btn btn-primary btn-lg" href="<%: ResolveUrl("~/Languages.aspx") %>">Continue learning</a>
            </asp:PlaceHolder>
        </article>
    </section>

    <section class="mb-5">
        <header class="mb-3">
            <h2 class="h4">Available now</h2>
            <p class="text-muted mb-0"><asp:Literal ID="CatalogueSummary" runat="server" /></p>
        </header>

        <asp:Repeater ID="LanguageList" runat="server">
            <HeaderTemplate>
                <div class="row row-cols-1 row-cols-md-2 g-4">
            </HeaderTemplate>
            <ItemTemplate>
                <div class="col">
                    <article class="card h-100">
                        <div class="card-body">
                            <%-- Badge colour rotates by position (rule in Models/Language.cs). --%>
                            <div class="d-flex align-items-center gap-3 mb-2">
                                <span class='<%# Language.BadgeCssClass(Container.ItemIndex) %>'><%#: Language.BadgeCode(Eval("Name")) %></span>
                                <h3 class="card-title h5 mb-0"><%#: Eval("Name") %></h3>
                            </div>
                            <p class="card-text text-muted"><%#: Eval("Description") %></p>
                        </div>
                        <footer class="card-footer bg-transparent">
                            <a class="btn btn-sm btn-outline-primary"
                               href='<%# ResolveUrl("~/LanguageDetails.aspx?id=" + Eval("Id")) %>'>
                                See the <%# Eval("LessonCount") %> lessons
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

    <section class="mb-5">
        <header class="mb-3">
            <h2 class="h4">How it works</h2>
        </header>
        <div class="row row-cols-1 row-cols-md-3 g-4">
            <div class="col">
                <article class="card h-100">
                    <div class="card-body">
                        <span class="step-number">1</span>
                        <h3 class="h6">Read a lesson</h3>
                        <p class="text-muted small mb-0">
                            Short, focused lessons covering vocabulary and the grammar behind it
                            &mdash; not just word lists to memorise.
                        </p>
                    </div>
                </article>
            </div>
            <div class="col">
                <article class="card h-100">
                    <div class="card-body">
                        <span class="step-number">2</span>
                        <h3 class="h6">Check yourself</h3>
                        <p class="text-muted small mb-0">
                            Every lesson ends with a quiz that marks itself instantly, so you find
                            out straight away what stuck.
                        </p>
                    </div>
                </article>
            </div>
            <div class="col">
                <article class="card h-100">
                    <div class="card-body">
                        <span class="step-number">3</span>
                        <h3 class="h6">Keep your streak</h3>
                        <p class="text-muted small mb-0">
                            Your dashboard tracks lessons completed, quiz scores, and how many days
                            in a row you have shown up.
                        </p>
                    </div>
                </article>
            </div>
        </div>
    </section>

    <section class="mb-4">
        <article class="card">
            <div class="card-body text-center py-4">
                <h2 class="h4">Learning together</h2>
                <p class="text-muted mb-0">
                    Stuck on something? The
                    <a href="<%: ResolveUrl("~/Forum.aspx") %>">community forum</a>
                    is open for anyone to read, and members can ask questions and answer
                    each other.
                </p>
            </div>
        </article>
    </section>

</asp:Content>
