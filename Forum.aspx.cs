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
    // Community forum list: search, newest discussions first, and hide/delete for admins.
    public partial class Forum : Page
    {
        // Admins moderate on this page (checked again in the command handler).
        protected bool IsModerator
        {
            get { return User.IsInRole(Roles.Administrator); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            StatusMessage.ShowIn(StatusPanel, StatusText);

            var signedIn = Request.IsAuthenticated;
            GuestNotice.Visible = !signedIn;
            AdminNotice.Visible = IsModerator;

            // Learners and teachers post; administrators moderate instead.
            NewPostControls.Visible = Roles.CanWriteForum(User);

            // ?q= searches titles, posts and visible replies. Read unvalidated so "<" can be searched
            // for; it's only used as a search term and is encoded when shown.
            var query = (Request.Unvalidated.QueryString["q"] ?? string.Empty).Trim();
            if (query.Length > 100)
            {
                query = query.Substring(0, 100);
            }
            SearchBox.Text = query;

            using (var db = new ApplicationDbContext())
            {
                // Hidden posts are shown to admins only.
                var showHidden = IsModerator;
                var found = db.ForumPosts.Where(p => showHidden || !p.IsRemoved);
                if (query.Length > 0)
                {
                    found = found.Where(p => p.Title.Contains(query) || p.Body.Contains(query)
                                             || p.Comments.Any(c => !c.IsRemoved && c.Body.Contains(query)));
                }

                var posts = found
                    .OrderByDescending(p => p.CreatedAt)
                    .Select(p => new
                    {
                        p.Id,
                        p.Title,
                        p.CreatedAt,
                        p.IsRemoved,
                        p.UserId,
                        p.SharedBadgeKey,
                        AuthorName = p.User.UserName,
                        ReplyCount = p.Comments.Count(c => !c.IsRemoved)
                    })
                    .ToList();

                var teachers = TeacherIds(db);
                var showcase = Badges.ShowcaseFor(db, posts.Select(p => p.UserId));

                // Administrators see which hidden posts are waiting on a report.
                var reported = IsModerator ? ForumReports.PendingPostIds(db) : new HashSet<int>();
                var me = User.Identity.GetUserId();
                var canReport = !IsModerator && (!signedIn || Roles.CanWriteForum(User));

                var rows = posts.Select(p => new
                {
                    p.Id,
                    Title = HttpUtility.HtmlEncode(p.Title),
                    PostedOn = p.CreatedAt.ToString("d MMM yyyy"),
                    p.IsRemoved,
                    IsReported = reported.Contains(p.Id),

                    // Anyone but the author and admins can report. Guests are asked to sign in first.
                    CanReport = canReport && !p.IsRemoved && p.UserId != me,

                    // Only the part before the @ is shown, never the full email.
                    Author = HttpUtility.HtmlEncode(DisplayNameOf(p.AuthorName)),
                    AuthorAvatar = Avatars.Html(p.UserId, p.AuthorName, "ll-avatar-sm"),
                    AuthorBadge = TeacherBadge(teachers, p.UserId) + Badges.ChipFor(showcase, p.UserId),
                    IsAchievement = p.SharedBadgeKey != null,
                    ReplyLabel = p.ReplyCount + (p.ReplyCount == 1 ? " reply" : " replies")
                }).ToList();

                EmptyState.Visible = rows.Count == 0;
                EmptyHint.Text = signedIn
                    ? "Be the first to post something."
                    : "Sign in to start the first discussion.";

                if (query.Length > 0)
                {
                    SearchSummary.Visible = true;
                    SearchSummaryText.Text = rows.Count + (rows.Count == 1 ? " discussion" : " discussions")
                        + " matching “" + HttpUtility.HtmlEncode(query) + "”";
                    EmptyHeading.Text = "No matches";
                    EmptyHint.Text = "Try a different word.";
                }

                PostList.DataSource = rows;
                PostList.DataBind();
            }
        }

        protected void SearchButton_Click(object sender, EventArgs e)
        {
            var query = SearchBox.Text.Trim();
            Response.Redirect(query.Length == 0 ? "~/Forum.aspx" : "~/Forum.aspx?q=" + HttpUtility.UrlEncode(query));
        }

        protected void PostList_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            // Check the role again on postback, not just on load.
            if (!IsModerator)
            {
                Response.Redirect("~/Account/AccessDenied.aspx");
                return;
            }

            int postId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out postId))
            {
                return;
            }

            string message = null;
            using (var db = new ApplicationDbContext())
            {
                switch (e.CommandName)
                {
                    case "Hide":
                        if (ForumModeration.SetPostHidden(db, postId, true, User.Identity.Name)) { message = "Post hidden from the forum."; }
                        break;
                    case "Restore":
                        if (ForumModeration.SetPostHidden(db, postId, false, User.Identity.Name)) { message = "Post restored."; }
                        break;
                    case "Delete":
                        if (ForumModeration.DeletePost(db, postId, User.Identity.Name)) { message = "Post and its replies deleted."; }
                        break;
                }
            }

            if (message != null)
            {
                StatusMessage.Set(message);
            }

            Response.Redirect("~/Forum.aspx");
        }

        // All teacher ids, fetched once per page.
        internal static HashSet<string> TeacherIds(ApplicationDbContext db)
        {
            return new HashSet<string>(db.Roles
                .Where(r => r.Name == Roles.TeacherLecturer)
                .SelectMany(r => r.Users.Select(ur => ur.UserId))
                .ToList());
        }

        // Mark teachers' posts so learners know the advice is from staff.
        internal static string TeacherBadge(HashSet<string> teacherIds, string userId)
        {
            return userId != null && teacherIds.Contains(userId)
                ? "<span class=\"ll-chip ll-chip-teacher\">Teacher</span>"
                : string.Empty;
        }

        internal static string DisplayNameOf(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName))
            {
                return "Unknown member";
            }

            var at = userName.IndexOf('@');
            return at > 0 ? userName.Substring(0, at) : userName;
        }
    }
}
