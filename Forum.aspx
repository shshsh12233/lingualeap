<%@ Page Title="Community Forum" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="Forum.aspx.cs" Inherits="LinguaLeapWebForms.Forum" %>

<asp:Content ID="TitleSection" ContentPlaceHolderID="TitleContent" runat="server">Community Forum</asp:Content>

<asp:Content ID="BodySection" ContentPlaceHolderID="MainContent" runat="server">

    <section>
        <header class="mb-4 d-flex justify-content-between align-items-start flex-wrap gap-2">
            <div>
                <h1>Community Forum</h1>
                <p class="lead text-muted mb-0">Ask questions, share study tips, and help other learners.</p>
            </div>
            <asp:PlaceHolder ID="NewPostControls" runat="server" Visible="false">
                <a class="btn btn-primary" href="<%: ResolveUrl("~/Member/NewPost.aspx") %>">Start a discussion</a>
            </asp:PlaceHolder>
        </header>

        <asp:PlaceHolder ID="StatusPanel" runat="server" Visible="false">
            <div class="alert alert-success" role="status"><asp:Literal ID="StatusText" runat="server" /></div>
        </asp:PlaceHolder>

        <%-- Search titles, posts and replies. DefaultButton makes Enter search. --%>
        <asp:Panel ID="SearchPanel" runat="server" DefaultButton="SearchButton" CssClass="mb-4" role="search">
            <asp:Label runat="server" AssociatedControlID="SearchBox" CssClass="visually-hidden">Search the forum</asp:Label>
            <div class="input-group" style="max-width: 32rem;">
                <asp:TextBox ID="SearchBox" runat="server" CssClass="form-control" MaxLength="100"
                    ValidateRequestMode="Disabled" placeholder="Search posts and replies" />
                <asp:Button ID="SearchButton" runat="server" Text="Search" CssClass="btn btn-primary"
                    OnClick="SearchButton_Click" CausesValidation="false" />
            </div>
            <asp:PlaceHolder ID="SearchSummary" runat="server" Visible="false">
                <p class="small text-muted mt-2 mb-0">
                    <asp:Literal ID="SearchSummaryText" runat="server" />
                    &middot; <a href="<%: ResolveUrl("~/Forum.aspx") %>">Clear search</a>
                </p>
            </asp:PlaceHolder>
        </asp:Panel>

        <asp:PlaceHolder ID="GuestNotice" runat="server" Visible="false">
            <aside class="alert alert-info">
                Anyone can read the forum.
                <a href="<%: ResolveUrl("~/Account/Register.aspx") %>">Register</a> or
                <a href="<%: ResolveUrl("~/Account/Login.aspx") %>">sign in</a> to start a
                discussion or reply to one.
            </aside>
        </asp:PlaceHolder>

        <%-- Admins moderate here and also see hidden posts, to restore them. --%>
        <asp:PlaceHolder ID="AdminNotice" runat="server" Visible="false">
            <aside class="alert alert-light border small">
                <strong>You are moderating.</strong> <em>Hide</em> takes a post off the forum
                for everyone else and can be undone with <em>Restore</em>.
                <em>Delete</em> removes the post and its replies for good.
                To moderate a single reply, open the discussion. Content people have
                reported is waiting on the <a href="<%: ResolveUrl("~/Admin/Reports.aspx") %>">Reports</a> page.
            </aside>
        </asp:PlaceHolder>

        <asp:PlaceHolder ID="EmptyState" runat="server" Visible="false">
            <article class="text-center py-5 border rounded">
                <h2 class="h5"><asp:Literal ID="EmptyHeading" runat="server" Text="No discussions yet" /></h2>
                <p class="text-muted mb-0"><asp:Literal ID="EmptyHint" runat="server" /></p>
            </article>
        </asp:PlaceHolder>

        <asp:Repeater ID="PostList" runat="server" OnItemCommand="PostList_ItemCommand">
            <HeaderTemplate>
                <div class="list-group">
            </HeaderTemplate>
            <ItemTemplate>
                <article class='list-group-item<%# (bool)Eval("IsRemoved") ? " ll-hidden-item" : "" %>'>
                    <div class="d-flex w-100 justify-content-between gap-2">
                        <h2 class="h6 mb-1">
                            <a href='<%# ResolveUrl("~/ForumPost.aspx?id=" + Eval("Id")) %>'><%# Eval("Title") %></a>
                            <asp:PlaceHolder runat="server" Visible='<%# (bool)Eval("IsAchievement") %>'>
                                <span class="ll-chip ll-chip-achievement ms-1">&#127941; Achievement</span>
                            </asp:PlaceHolder>
                            <asp:PlaceHolder runat="server" Visible='<%# (bool)Eval("IsRemoved") && !(bool)Eval("IsReported") %>'>
                                <span class="ll-chip ll-chip-hidden ms-1">Hidden</span>
                            </asp:PlaceHolder>
                            <asp:PlaceHolder runat="server" Visible='<%# (bool)Eval("IsReported") %>'>
                                <a class="ll-chip ll-chip-reported ms-1" href='<%# ResolveUrl("~/Admin/Reports.aspx") %>'>&#9873; Reported &middot; review</a>
                            </asp:PlaceHolder>
                        </h2>
                        <small class="text-muted flex-shrink-0"><%# Eval("PostedOn") %></small>
                    </div>
                    <div class="d-flex justify-content-between align-items-center flex-wrap gap-2">
                        <p class="mb-0 text-muted small d-flex align-items-center flex-wrap gap-2">
                            <span class="d-inline-flex align-items-center gap-1"><%# Eval("AuthorAvatar") %> <%# Eval("Author") %> <%# Eval("AuthorBadge") %></span>
                            <span class="ll-chip ll-chip-progress">&#128172; <%# Eval("ReplyLabel") %></span>
                        </p>
                        <asp:PlaceHolder runat="server" Visible='<%# (bool)Eval("CanReport") %>'>
                            <a class="ll-report-link" href='<%# ResolveUrl("~/Member/Report.aspx?post=" + Eval("Id")) %>'
                               title="Report this post to an administrator">&#9873; Report</a>
                        </asp:PlaceHolder>
                        <asp:PlaceHolder runat="server" Visible='<%# IsModerator %>'>
                            <div class="ll-mod-bar">
                                <asp:LinkButton runat="server" CommandName="Hide" CommandArgument='<%# Eval("Id") %>'
                                    CausesValidation="false" CssClass="btn btn-outline-secondary"
                                    Visible='<%# !(bool)Eval("IsRemoved") %>'
                                    data-ll-confirm="Members and guests will no longer see this post or its replies. You can restore it later."
                                    data-ll-confirm-title="Hide this post?" data-ll-confirm-ok="Hide post">Hide</asp:LinkButton>
                                <asp:LinkButton runat="server" CommandName="Restore" CommandArgument='<%# Eval("Id") %>'
                                    CausesValidation="false" CssClass="btn btn-outline-success"
                                    Visible='<%# (bool)Eval("IsRemoved") %>'>Restore</asp:LinkButton>
                                <asp:LinkButton runat="server" CommandName="Delete" CommandArgument='<%# Eval("Id") %>'
                                    CausesValidation="false" CssClass="btn btn-outline-danger"
                                    data-ll-confirm="This permanently deletes the post and all of its replies. It cannot be undone."
                                    data-ll-confirm-title="Delete this post?" data-ll-confirm-ok="Delete post">Delete</asp:LinkButton>
                            </div>
                        </asp:PlaceHolder>
                    </div>
                </article>
            </ItemTemplate>
            <FooterTemplate>
                </div>
            </FooterTemplate>
        </asp:Repeater>
    </section>

</asp:Content>
