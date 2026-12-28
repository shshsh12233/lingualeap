<%@ Page Title="Discussion" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="ForumPost.aspx.cs" Inherits="LinguaLeapWebForms.ForumPostPage" %>

<asp:Content ID="TitleSection" ContentPlaceHolderID="TitleContent" runat="server">Discussion</asp:Content>

<asp:Content ID="BodySection" ContentPlaceHolderID="MainContent" runat="server">

    <nav aria-label="breadcrumb">
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="<%: ResolveUrl("~/Forum.aspx") %>">Community Forum</a></li>
            <li class="breadcrumb-item active" aria-current="page"><asp:Literal ID="CrumbTitle" runat="server" /></li>
        </ol>
    </nav>

    <asp:PlaceHolder ID="StatusPanel" runat="server" Visible="false">
        <div class="alert alert-success" role="status"><asp:Literal ID="StatusText" runat="server" /></div>
    </asp:PlaceHolder>

    <asp:PlaceHolder ID="HiddenPostNotice" runat="server" Visible="false">
        <div class="alert alert-warning" role="status">
            This post is <strong>hidden</strong>. Only administrators can see it.
            Restore it to put it back on the forum.
        </div>
    </asp:PlaceHolder>

    <asp:PlaceHolder ID="ReportedPostNotice" runat="server" Visible="false">
        <div class="alert alert-warning" role="status">
            &#9873; This post was <strong>reported</strong> and is hidden until it is reviewed.
            <a href="<%: ResolveUrl("~/Admin/Reports.aspx") %>">See the report</a>, or use
            Restore / Delete here.
        </div>
    </asp:PlaceHolder>

    <article class="mb-4">
        <header class="d-flex justify-content-between align-items-start gap-3 flex-wrap">
            <div>
                <h1 class="h3"><asp:Literal ID="PostTitle" runat="server" /></h1>
                <p class="text-muted small mb-0 d-flex align-items-center flex-wrap gap-1"><asp:Literal ID="PostMeta" runat="server" /></p>
            </div>
            <%-- Author only. The edit/delete pages check ownership again. --%>
            <asp:PlaceHolder ID="OwnerControls" runat="server" Visible="false">
                <div class="btn-group btn-group-sm flex-shrink-0" role="group" aria-label="Post actions">
                    <asp:HyperLink ID="EditLink" runat="server" CssClass="btn btn-outline-secondary" Text="Edit" />
                    <asp:HyperLink ID="DeleteLink" runat="server" CssClass="btn btn-outline-danger" Text="Delete" />
                </div>
            </asp:PlaceHolder>
            <asp:HyperLink ID="ReportPostLink" runat="server" CssClass="ll-report-link flex-shrink-0"
                ToolTip="Report this post to an administrator" Visible="false">&#9873; Report</asp:HyperLink>
            <%-- Admin moderation (checked again on the server). --%>
            <asp:PlaceHolder ID="PostModControls" runat="server" Visible="false">
                <div class="ll-mod-bar flex-shrink-0" aria-label="Moderation">
                    <asp:LinkButton ID="HidePostButton" runat="server" CommandName="Hide"
                        OnCommand="PostModeration_Command" CausesValidation="false"
                        CssClass="btn btn-outline-secondary"
                        data-ll-confirm="Members and guests will no longer see this post or its replies. You can restore it later."
                        data-ll-confirm-title="Hide this post?" data-ll-confirm-ok="Hide post">Hide post</asp:LinkButton>
                    <asp:LinkButton ID="RestorePostButton" runat="server" CommandName="Restore"
                        OnCommand="PostModeration_Command" CausesValidation="false"
                        CssClass="btn btn-outline-success">Restore post</asp:LinkButton>
                    <asp:LinkButton ID="DeletePostButton" runat="server" CommandName="Delete"
                        OnCommand="PostModeration_Command" CausesValidation="false"
                        CssClass="btn btn-outline-danger"
                        data-ll-confirm="This permanently deletes the post and all of its replies. It cannot be undone."
                        data-ll-confirm-title="Delete this post?" data-ll-confirm-ok="Delete post">Delete post</asp:LinkButton>
                </div>
            </asp:PlaceHolder>
        </header>
        <asp:Literal ID="SharedBadgeCard" runat="server" />
        <section class="border rounded p-3 mt-3" style="background-color: var(--ll-surface-1);">
            <p class="mb-0" style="white-space: pre-line;"><asp:Literal ID="PostBody" runat="server" /></p>
        </section>
    </article>

    <section>
        <header>
            <h2 class="h5"><asp:Literal ID="ReplyHeading" runat="server" /></h2>
        </header>

        <asp:PlaceHolder ID="NoReplies" runat="server" Visible="false">
            <p class="text-muted">No replies yet.</p>
        </asp:PlaceHolder>

        <asp:Repeater ID="CommentList" runat="server" OnItemCommand="CommentList_ItemCommand">
            <HeaderTemplate>
                <ul class="list-unstyled">
            </HeaderTemplate>
            <ItemTemplate>
                <li id='reply-<%# Eval("Id") %>' class='border-start ps-3 mb-3<%# (bool)Eval("IsRemoved") ? " ll-hidden-item" : "" %>'>
                    <article>
                        <p class="mb-1" style="white-space: pre-line;"><%# Eval("Body") %></p>
                        <footer class="text-muted small d-flex align-items-center flex-wrap gap-2">
                            <span class="d-inline-flex align-items-center gap-1">
                                <%# Eval("AuthorAvatar") %> <%# Eval("Author") %> <%# Eval("AuthorBadge") %>
                                <span aria-hidden="true">&middot;</span> <span class="text-nowrap"><%# Eval("PostedOn") %></span>
                            </span>
                            <asp:PlaceHolder runat="server" Visible='<%# (bool)Eval("IsRemoved") && !(bool)Eval("IsReported") %>'>
                                <span class="ll-chip ll-chip-hidden">Hidden</span>
                            </asp:PlaceHolder>
                            <asp:PlaceHolder runat="server" Visible='<%# (bool)Eval("IsReported") %>'>
                                <a class="ll-chip ll-chip-reported" href='<%# ResolveUrl("~/Admin/Reports.aspx") %>'>&#9873; Reported &middot; review</a>
                            </asp:PlaceHolder>
                            <asp:PlaceHolder runat="server" Visible='<%# (bool)Eval("CanReport") %>'>
                                <a class="ll-report-link ms-auto" href='<%# ResolveUrl("~/Member/Report.aspx?reply=" + Eval("Id")) %>'
                                   title="Report this reply to an administrator">&#9873; Report</a>
                            </asp:PlaceHolder>
                            <%-- The reply's author can change or remove what they wrote. --%>
                            <asp:PlaceHolder runat="server" Visible='<%# (bool)Eval("IsOwn") %>'>
                                <span class="ll-mod-bar ms-auto">
                                    <a class="btn btn-outline-secondary" href='<%# ResolveUrl("~/Member/EditReply.aspx?id=" + Eval("Id")) %>'>Edit</a>
                                    <asp:LinkButton runat="server" CommandName="DeleteOwn" CommandArgument='<%# Eval("Id") %>'
                                        CausesValidation="false" CssClass="btn btn-outline-danger"
                                        data-ll-confirm="Your reply will be removed from the discussion. This cannot be undone."
                                        data-ll-confirm-title="Delete your reply?" data-ll-confirm-ok="Delete reply">Delete</asp:LinkButton>
                                </span>
                            </asp:PlaceHolder>
                            <asp:PlaceHolder runat="server" Visible='<%# IsModerator %>'>
                                <span class="ll-mod-bar ms-auto">
                                    <asp:LinkButton runat="server" CommandName="Hide" CommandArgument='<%# Eval("Id") %>'
                                        CausesValidation="false" CssClass="btn btn-outline-secondary"
                                        Visible='<%# !(bool)Eval("IsRemoved") %>'
                                        data-ll-confirm="Members and guests will no longer see this reply. You can restore it later."
                                        data-ll-confirm-title="Hide this reply?" data-ll-confirm-ok="Hide reply">Hide</asp:LinkButton>
                                    <asp:LinkButton runat="server" CommandName="Restore" CommandArgument='<%# Eval("Id") %>'
                                        CausesValidation="false" CssClass="btn btn-outline-success"
                                        Visible='<%# (bool)Eval("IsRemoved") %>'>Restore</asp:LinkButton>
                                    <asp:LinkButton runat="server" CommandName="Delete" CommandArgument='<%# Eval("Id") %>'
                                        CausesValidation="false" CssClass="btn btn-outline-danger"
                                        data-ll-confirm="This permanently deletes the reply. It cannot be undone."
                                        data-ll-confirm-title="Delete this reply?" data-ll-confirm-ok="Delete reply">Delete</asp:LinkButton>
                                </span>
                            </asp:PlaceHolder>
                        </footer>
                    </article>
                </li>
            </ItemTemplate>
            <FooterTemplate>
                </ul>
            </FooterTemplate>
        </asp:Repeater>

        <asp:PlaceHolder ID="ReplyForm" runat="server" Visible="false">
            <article class="mt-4">
                <h3 class="h6">Add a reply</h3>
                <div class="mb-2">
                    <asp:Label runat="server" AssociatedControlID="CommentBody" CssClass="visually-hidden">Your reply</asp:Label>
                    <asp:TextBox ID="CommentBody" runat="server" ValidateRequestMode="Disabled" CssClass="form-control" TextMode="MultiLine"
                        Rows="3" MaxLength="2000" placeholder="Write your reply..." />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="CommentBody"
                        ErrorMessage="Please write a reply before posting." Display="Dynamic"
                        CssClass="text-danger small" ValidationGroup="Comment" />
                    <asp:RegularExpressionValidator runat="server" ControlToValidate="CommentBody"
                        ValidationExpression="^[\s\S]{2,2000}$"
                        ErrorMessage="A reply must be between 2 and 2000 characters." Display="Dynamic"
                        CssClass="text-danger small" ValidationGroup="Comment" />
                </div>
                <asp:Button ID="PostReplyButton" runat="server" Text="Post reply"
                    CssClass="btn btn-primary btn-sm" OnClick="PostReplyButton_Click" ValidationGroup="Comment" />
            </article>
        </asp:PlaceHolder>

        <asp:PlaceHolder ID="GuestNotice" runat="server" Visible="false">
            <aside class="alert alert-info mt-3">
                <a href="<%: ResolveUrl("~/Account/Login.aspx") %>">Sign in</a> to reply to this discussion.
            </aside>
        </asp:PlaceHolder>
    </section>

</asp:Content>
