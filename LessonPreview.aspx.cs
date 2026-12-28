using System;
using System.Linq;
using System.Web;
using System.Web.UI;
using LinguaLeapWebForms.Data;

namespace LinguaLeapWebForms
{
    // Public view of a lesson: guests see the free first lesson, members see any lesson.
    public partial class LessonPreview : Page
    {
        // Voice for the Listen buttons, read by the lesson section in the markup.
        protected string VoiceCode { get; private set; } = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            int lessonId;
            if (!int.TryParse(Request.QueryString["id"], out lessonId))
            {
                Response.StatusCode = 404;
                Response.End();
                return;
            }

            using (var db = new ApplicationDbContext())
            {
                var lesson = db.Lessons.FirstOrDefault(l => l.Id == lessonId);
                if (lesson == null)
                {
                    Response.StatusCode = 404;
                    Response.End();
                    return;
                }

                var language = db.Languages.First(l => l.Id == lesson.LanguageId);

                var backUrl = ResolveUrl("~/LanguageDetails.aspx?id=" + lesson.LanguageId);
                LanguageCrumb.Text = HttpUtility.HtmlEncode(language.Name);
                LanguageCrumb.NavigateUrl = backUrl;

                // Whether a lesson is free is decided here, so guessing a locked lesson's URL doesn't help.
                var previewLessonId = db.Lessons
                    .Where(l => l.LanguageId == lesson.LanguageId)
                    .OrderBy(l => l.SortOrder).ThenBy(l => l.Id)
                    .Select(l => (int?)l.Id)
                    .FirstOrDefault();

                var signedIn = Request.IsAuthenticated;
                var isFreeSample = lesson.Id == previewLessonId;

                if (!signedIn && !isFreeSample)
                {
                    CrumbTitle.Text = "Locked";
                    LockedTitle.Text = HttpUtility.HtmlEncode(lesson.Title);
                    LockedBackLink.Text = "Back to " + HttpUtility.HtmlEncode(language.Name);
                    LockedBackLink.NavigateUrl = backUrl;
                    LockedPanel.Visible = true;

                    // Stop before the body is set: nothing of the lesson is sent.
                    return;
                }

                CrumbTitle.Text = HttpUtility.HtmlEncode(lesson.Title);
                LessonTitle.Text = HttpUtility.HtmlEncode(lesson.Title);
                LessonMeta.Text = HttpUtility.HtmlEncode(language.Name) + " &middot; Lesson " + lesson.SortOrder;

                // Lesson HTML is cleaned when saved (Data/ContentSanitizer.cs).
                LessonBody.Text = lesson.Content;
                VoiceCode = Pronunciation.VoiceFor(language.Name);

                FreeBadge.Visible = isFreeSample && !signedIn;
                SignUpPrompt.Visible = !signedIn;
                BackLink.Text = "Back to " + HttpUtility.HtmlEncode(language.Name);
                BackLink.NavigateUrl = backUrl;
                LessonPanel.Visible = true;
            }
        }
    }
}
