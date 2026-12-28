using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using LinguaLeapWebForms.Data;
using LinguaLeapWebForms.Models;
using Microsoft.AspNet.Identity;

namespace LinguaLeapWebForms
{
    // Called ForumPostPage because ForumPost is already a model class.
    public partial class ForumPostPage : Page
    {
        private int PostId
        {
            get
            {
                int id;
                return int.TryParse(Request.QueryString["id"], out id) ? id : 0;
            }
        }

        // Administrators moderate the post and its replies in place on this page.
        protected bool IsModerator
        {
            get { return User.IsInRole(Roles.Administrator); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (PostId == 0)
            {
                Response.StatusCode = 404;
                Response.End();
                return;
            }

            if (!IsPostBack)
            {
                StatusMessage.ShowIn(StatusPanel, StatusText);

                BindPost();
            }
        }

        private void BindPost()
        {
            using (var db = new ApplicationDbContext())
            {
                // A hidden post is a 404 for everyone except admins.
                var showHidden = IsModerator;
                var post = db.ForumPosts.FirstOrDefault(p => p.Id == PostId && (showHidden || !p.IsRemoved));
                if (post == null)
                {
                    Response.StatusCode = 404;
                    Response.End();
                    return;
                }

                var authorName = db.Users.Where(u => u.Id == post.UserId)
                    .Select(u => u.UserName).FirstOrDefault();

                CrumbTitle.Text = HttpUtility.HtmlEncode(post.Title);
                PostTitle.Text = HttpUtility.HtmlEncode(post.Title);
                PostBody.Text = HttpUtility.HtmlEncode(post.Body);

                // A post sharing a badge shows the badge card above the message.
                SharedBadgeCard.Text = Badges.ShareCardHtml(Badges.Find(db, post.SharedBadgeKey));
                var teachers = Forum.TeacherIds(db);
                var showcase = Badges.ShowcaseFor(db, db.ForumComments
                    .Where(c => c.ForumPostId == PostId).Select(c => c.UserId).ToList()
                    .Concat(new[] { post.UserId }));
                // The avatar and badges are markup the page builds itself; the name is encoded.
                PostMeta.Text = Avatars.Html(post.UserId, authorName, "ll-avatar-sm") + " "
                                + HttpUtility.HtmlEncode(Forum.DisplayNameOf(authorName)) + " "
                                + Forum.TeacherBadge(teachers, post.UserId)
                                + Badges.ChipFor(showcase, post.UserId)
                                // The dot is separate, so a wrapped date doesn't start with a dot.
                                + " <span aria-hidden=\"true\">&middot;</span> <span class=\"text-nowrap\">"
                                + post.CreatedAt.ToString("d MMMM yyyy 'at' HH:mm") + "</span>";

                // Hidden by a report (waiting for review) or hidden by an admin.
                var postReported = IsModerator && ForumReports.PendingPostIds(db).Contains(post.Id);
                HiddenPostNotice.Visible = post.IsRemoved && !postReported;
                ReportedPostNotice.Visible = postReported;
                PostModControls.Visible = IsModerator;
                HidePostButton.Visible = !post.IsRemoved;
                RestorePostButton.Visible = post.IsRemoved;

                // Anyone but the author and admins can report. Guests are asked to sign in first.
                var me = User.Identity.GetUserId();
                var canReport = !IsModerator && (!Request.IsAuthenticated || Roles.CanWriteForum(User));
                ReportPostLink.NavigateUrl = ResolveUrl("~/Member/Report.aspx?post=" + post.Id);
                ReportPostLink.Visible = canReport && !post.IsRemoved && post.UserId != me;
                var reportedReplies = IsModerator ? ForumReports.PendingReplyIds(db, post.Id) : new HashSet<int>();

                var comments = db.ForumComments
                    .Where(c => c.ForumPostId == PostId && (showHidden || !c.IsRemoved))
                    .OrderBy(c => c.CreatedAt)
                    .Select(c => new { c.Id, c.Body, c.CreatedAt, c.IsRemoved, c.UserId, AuthorName = c.User.UserName })
                    .ToList();

                var canWrite = Roles.CanWriteForum(User);
                var currentUserId = CurrentUserId(db);

                var rows = comments.Select(c => new
                {
                    c.Id,
                    c.IsRemoved,
                    Body = HttpUtility.HtmlEncode(c.Body),
                    Author = HttpUtility.HtmlEncode(Forum.DisplayNameOf(c.AuthorName)),
                    AuthorAvatar = Avatars.Html(c.UserId, c.AuthorName, "ll-avatar-sm"),
                    AuthorBadge = Forum.TeacherBadge(teachers, c.UserId) + Badges.ChipFor(showcase, c.UserId),
                    PostedOn = c.CreatedAt.ToString("d MMM yyyy 'at' HH:mm"),

                    // Author can edit/delete their reply (checked again on the server).
                    IsOwn = canWrite && currentUserId != null && c.UserId == currentUserId && !c.IsRemoved,
                    CanReport = canReport && !c.IsRemoved && !post.IsRemoved && c.UserId != me,
                    IsReported = reportedReplies.Contains(c.Id)
                }).ToList();

                // Count only visible replies.
                var visibleCount = rows.Count(r => !r.IsRemoved);
                ReplyHeading.Text = visibleCount + (visibleCount == 1 ? " Reply" : " Replies");
                NoReplies.Visible = rows.Count == 0;
                CommentList.DataSource = rows;
                CommentList.DataBind();

                ReplyForm.Visible = canWrite && !post.IsRemoved;

                // Sign-in prompt for guests only.
                GuestNotice.Visible = !Request.IsAuthenticated;

                if (canWrite && currentUserId != null && post.UserId == currentUserId)
                {
                    EditLink.NavigateUrl = ResolveUrl("~/Member/EditPost.aspx?id=" + post.Id);
                    DeleteLink.NavigateUrl = ResolveUrl("~/Member/DeletePost.aspx?id=" + post.Id);
                    OwnerControls.Visible = true;
                }
            }
        }

        protected void PostModeration_Command(object sender, CommandEventArgs e)
        {
            if (!IsModerator)
            {
                Response.Redirect("~/Account/AccessDenied.aspx");
                return;
            }

            string message = null;
            using (var db = new ApplicationDbContext())
            {
                switch (e.CommandName)
                {
                    case "Hide":
                        if (ForumModeration.SetPostHidden(db, PostId, true, User.Identity.Name)) { message = "Post hidden from the forum."; }
                        break;
                    case "Restore":
                        if (ForumModeration.SetPostHidden(db, PostId, false, User.Identity.Name)) { message = "Post restored."; }
                        break;
                    case "Delete":
                        if (ForumModeration.DeletePost(db, PostId, User.Identity.Name))
                        {
                            // The page it would return to no longer exists.
                            StatusMessage.Set("Post and its replies deleted.");
                            Response.Redirect("~/Forum.aspx");
                            return;
                        }
                        break;
                }
            }

            if (message != null)
            {
                StatusMessage.Set(message);
            }

            Response.Redirect("~/ForumPost.aspx?id=" + PostId);
        }

        protected void CommentList_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int commentId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out commentId))
            {
                return;
            }

            if (e.CommandName == "DeleteOwn")
            {
                DeleteOwnReply(commentId);
                return;
            }

            if (!IsModerator)
            {
                Response.Redirect("~/Account/AccessDenied.aspx");
                return;
            }

            string message = null;
            using (var db = new ApplicationDbContext())
            {
                // Only replies that belong to this post.
                if (!db.ForumComments.Any(c => c.Id == commentId && c.ForumPostId == PostId))
                {
                    return;
                }

                switch (e.CommandName)
                {
                    case "Hide":
                        if (ForumModeration.SetCommentHidden(db, commentId, true, User.Identity.Name)) { message = "Reply hidden from the forum."; }
                        break;
                    case "Restore":
                        if (ForumModeration.SetCommentHidden(db, commentId, false, User.Identity.Name)) { message = "Reply restored."; }
                        break;
                    case "Delete":
                        if (ForumModeration.DeleteComment(db, commentId, User.Identity.Name)) { message = "Reply deleted."; }
                        break;
                }
            }

            if (message != null)
            {
                StatusMessage.Set(message);
            }

            Response.Redirect("~/ForumPost.aspx?id=" + PostId);
        }

        // The author deletes their own reply (ownership checked in the database).
        private void DeleteOwnReply(int commentId)
        {
            if (!Roles.CanWriteForum(User))
            {
                Response.Redirect("~/Account/AccessDenied.aspx");
                return;
            }

            using (var db = new ApplicationDbContext())
            {
                var userId = CurrentUserId(db);
                var comment = db.ForumComments.FirstOrDefault(c => c.Id == commentId && c.ForumPostId == PostId);
                if (comment == null)
                {
                    Response.Redirect("~/ForumPost.aspx?id=" + PostId);
                    return;
                }

                if (userId == null || comment.UserId != userId)
                {
                    Response.Redirect("~/Account/AccessDenied.aspx");
                    return;
                }

                db.ForumComments.Remove(comment);
                db.SaveChanges();
                ForumReports.ResolveReply(db, commentId, ForumReport.Deleted, User.Identity.Name + " (author)");
            }

            StatusMessage.Set("Your reply was deleted.");
            Response.Redirect("~/ForumPost.aspx?id=" + PostId);
        }

        protected void PostReplyButton_Click(object sender, EventArgs e)
        {
            // Any member or teacher can reply.
            if (!Page.IsValid || !Roles.CanWriteForum(User))
            {
                return;
            }

            using (var db = new ApplicationDbContext())
            {
                var post = db.ForumPosts.Where(p => p.Id == PostId && !p.IsRemoved)
                    .Select(p => new { p.UserId, p.Title })
                    .FirstOrDefault();
                if (post == null)
                {
                    Response.StatusCode = 404;
                    Response.End();
                    return;
                }

                var userId = CurrentUserId(db);
                if (userId == null)
                {
                    return;
                }

                var reply = new ForumComment
                {
                    ForumPostId = PostId,
                    UserId = userId,
                    Body = CommentBody.Text.Trim(),
                    CreatedAt = DateTime.UtcNow
                };
                db.ForumComments.Add(reply);
                db.SaveChanges();

                // Tell the post's author, unless they replied to their own post.
                if (post.UserId != userId)
                {
                    Notifications.Notify(db, post.UserId, "reply",
                        Forum.DisplayNameOf(User.Identity.Name) + " replied to your post " + Notifications.Quote(post.Title),
                        "~/ForumPost.aspx?id=" + PostId + "#reply-" + reply.Id);
                    db.SaveChanges();
                }

                if (User.IsInRole(Roles.RegisteredMember))
                {
                    Badges.Award(db, userId);
                }
            }

            // Redirect so refreshing can't post the reply twice.
            StatusMessage.Set("Your reply was posted.");
            Response.Redirect("~/ForumPost.aspx?id=" + PostId);
        }

        private string CurrentUserId(ApplicationDbContext db)
        {
            if (!Request.IsAuthenticated)
            {
                return null;
            }

            return db.Users.Where(u => u.UserName == User.Identity.Name)
                .Select(u => u.Id).FirstOrDefault();
        }
    }
}
