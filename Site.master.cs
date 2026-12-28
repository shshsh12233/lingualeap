using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using LinguaLeapWebForms.Data;
using LinguaLeapWebForms.Models;
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;

namespace LinguaLeapWebForms
{
    // The shared layout for every page: menus by role, notification bell, theme and CSRF protection.
    public partial class SiteMaster : MasterPage
    {
        private const string AntiXsrfCookie = "LinguaLeap.AntiXsrf";

        // CSRF protection: ViewStateUserKey ties every postback to this browser's token,
        // so another site can't submit forms for a signed-in user. Covers every page.
        protected void Page_Init(object sender, EventArgs e)
        {
            var cookie = Request.Cookies[AntiXsrfCookie];
            Guid parsed;
            string token;

            if (cookie != null && Guid.TryParse(cookie.Value, out parsed))
            {
                token = cookie.Value;
            }
            else
            {
                token = Guid.NewGuid().ToString("N");
                Response.Cookies.Set(new HttpCookie(AntiXsrfCookie, token)
                {
                    HttpOnly = true,
                    Secure = Request.IsSecureConnection,
                    SameSite = SameSiteMode.Lax
                });
            }

            Page.ViewStateUserKey = token;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Native scrollbars and form controls follow the theme too.
            ColorSchemeMeta.Content = CurrentTheme;

            var signedIn = Request.IsAuthenticated;

            AnonymousNav.Visible = !signedIn;
            AuthenticatedNav.Visible = signedIn;

            // Role menus come from the cookie's role claims (no query). Pages check access themselves.
            MemberNav.Visible = signedIn && Page.User.IsInRole(Roles.RegisteredMember);
            TeacherNav.Visible = signedIn && Page.User.IsInRole(Roles.TeacherLecturer);
            AdminNav.Visible = signedIn && Page.User.IsInRole(Roles.Administrator);

            if (signedIn)
            {
                var name = Page.User.Identity.Name ?? string.Empty;

                // The bar shows the part before the @; the full email is inside the menu.
                AccountName.Text = Server.HtmlEncode(Forum.DisplayNameOf(name));
                AccountEmail.Text = Server.HtmlEncode(name);

                var role = Roles.Of(Page.User);
                AccountRole.Text = Server.HtmlEncode(role ?? "No role");
                RoleBadgeClass = Roles.BadgeClassFor(role);

                // Photo if uploaded, otherwise the first letter.
                AvatarMarkup.Text = Avatars.Html(Page.User.Identity.GetUserId(), name);

                // Streak from DailyStreak (already loaded). Members only.
                if (MemberNav.Visible)
                {
                    var streak = DailyStreak.CurrentStreakFor(Context);
                    if (streak.HasValue)
                    {
                        StreakCount.Text = streak.Value.ToString();
                        StreakPillHolder.Visible = true;
                    }
                }

                // Badges are a learner feature too.
                BadgesMenuItem.Visible = MemberNav.Visible;
            }
        }

        // Bell, admin reports count and "New badge!" banner. PreRender runs after the page's own
        // work (so new items are counted) and only for pages that are actually shown.
        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (!AuthenticatedNav.Visible)
            {
                return;
            }

            var userId = Page.User.Identity.GetUserId();
            using (var db = new ApplicationDbContext())
            {
                BindBell(db, userId);

                if (AdminNav.Visible)
                {
                    // Reports waiting: next to Reports in the Admin menu and pinned in the bell.
                    var pending = ForumReports.PendingItemCount(db);
                    if (pending > 0)
                    {
                        ReportCountBadge.Text = "<span class=\"ll-count-badge\">" + pending + "</span>";
                        PendingReportsText.Text = pending + (pending == 1 ? " report is" : " reports are") + " waiting for review";
                        PendingReportsRow.Visible = true;
                    }
                }

                if (MemberNav.Visible)
                {
                    var fresh = Badges.TakeUnannounced(db, userId);
                    NewBadgeList.DataSource = fresh.Select(b => new
                    {
                        Icon = Badges.IconHtml(b),
                        Name = HttpUtility.HtmlEncode(b.Name),
                        Description = HttpUtility.HtmlEncode(b.Description),
                        ShareUrl = ResolveUrl("~/Member/NewPost.aspx?badge=" + HttpUtility.UrlEncode(b.Key))
                    }).ToList();
                    NewBadgeList.DataBind();
                }
            }
        }

        private void BindBell(ApplicationDbContext db, string userId)
        {
            var unread = Notifications.UnreadCount(db, userId);
            var latest = Notifications.Latest(db, userId, Notifications.DropdownCount);

            BellLabel = unread == 0 ? "Notifications, none unread" : "Notifications, " + unread + " unread";
            BellCount.Text = unread == 0
                ? string.Empty
                : "<span class=\"ll-bell-count\" aria-hidden=\"true\">" + (unread > 9 ? "9+" : unread.ToString()) + "</span>";
            MarkReadHolder.Visible = unread > 0;
            BellEmpty.Visible = latest.Count == 0;

            // Messages can quote a post title, so they are encoded here.
            BellList.DataSource = latest.Select(n => new
            {
                n.IsRead,
                Icon = Notifications.Icon(n.Kind),
                Message = HttpUtility.HtmlEncode(n.Message),
                When = Notifications.Ago(n.CreatedAt),
                OpenUrl = ResolveUrl("~/Account/Notifications.aspx?open=" + n.Id)
            }).ToList();
            BellList.DataBind();
        }

        protected string BellLabel { get; private set; }

        protected string RoleBadgeClass { get; private set; }

        // "light" or "dark" for <html data-bs-theme> (always one of the two, so safe to output).
        protected string CurrentTheme
        {
            get { return Themes.CurrentFor(Context); }
        }

        // " active" for the nav link of the current page (or folder, for paths ending "/").
        protected string ActiveClass(params string[] virtualPaths)
        {
            var current = Request.AppRelativeCurrentExecutionFilePath ?? string.Empty;
            foreach (var path in virtualPaths)
            {
                var matches = path.EndsWith("/")
                    ? current.StartsWith(path, StringComparison.OrdinalIgnoreCase)
                    : string.Equals(current, path, StringComparison.OrdinalIgnoreCase);
                if (matches)
                {
                    return " active";
                }
            }

            return string.Empty;
        }

        // Adds the file's last-modified time to the URL so browsers load edited CSS/JS
        // instead of a cached copy. Checked every time, since editing CSS doesn't restart the app.
        // Public so pages can use it for their own scripts.
        public string Asset(string virtualPath)
        {
            var url = ResolveUrl(virtualPath);

            try
            {
                var file = Server.MapPath(virtualPath);
                if (!File.Exists(file))
                {
                    return url;
                }

                return url + "?v=" + File.GetLastWriteTimeUtc(file).Ticks.ToString("x");
            }
            catch (Exception)
            {
                // If the file can't be read, use the plain URL.
                return url;
            }
        }

        protected void LogoutButton_Click(object sender, EventArgs e)
        {
            Context.GetOwinContext().Authentication.SignOut(
                DefaultAuthenticationTypes.ApplicationCookie);

            Response.Redirect("~/Default.aspx");
        }
    }
}
