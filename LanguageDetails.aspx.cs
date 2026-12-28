using System;
using System.Linq;
using System.Web;
using System.Web.UI;
using LinguaLeapWebForms.Data;

namespace LinguaLeapWebForms
{
    // One language and its lessons. Guests can open lesson 1 only; other lessons need an account.
    public partial class LanguageDetails : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            int languageId;
            if (!int.TryParse(Request.QueryString["id"], out languageId))
            {
                Response.StatusCode = 404;
                Response.End();
                return;
            }

            using (var db = new ApplicationDbContext())
            {
                var language = db.Languages.FirstOrDefault(l => l.Id == languageId);
                if (language == null)
                {
                    Response.StatusCode = 404;
                    Response.End();
                    return;
                }

                CrumbName.Text = HttpUtility.HtmlEncode(language.Name);
                LanguageName.Text = HttpUtility.HtmlEncode(language.Name);
                LanguageDescription.Text = HttpUtility.HtmlEncode(language.Description ?? string.Empty);

                var lessons = db.Lessons
                    .Where(l => l.LanguageId == languageId)
                    .OrderBy(l => l.SortOrder).ThenBy(l => l.Id)
                    .Select(l => new { l.Id, l.Title, HasQuiz = l.Quizzes.Any() })
                    .ToList();

                // The free lesson is the lowest SortOrder, so renumbering lessons still works.
                var previewLessonId = lessons.Count == 0 ? (int?)null : lessons[0].Id;

                var signedIn = Request.IsAuthenticated;

                var rows = lessons.Select(l => new
                {
                    l.Id,
                    l.Title,
                    QuizLabel = l.HasQuiz ? "Includes a self-assessment quiz" : "Reading only",

                    // Signed in: any lesson. Guests: the free sample only.
                    ActionHtml = signedIn
                        ? "<a class=\"btn btn-primary btn-sm\" href=\""
                          + ResolveUrl("~/Member/StudyLesson.aspx?id=" + l.Id) + "\">Study</a>"
                        : l.Id == previewLessonId
                            ? "<a class=\"btn btn-success btn-sm\" href=\""
                              + ResolveUrl("~/LessonPreview.aspx?id=" + l.Id) + "\">Read free sample</a>"
                            : "<span class=\"ll-chip ll-chip-locked align-self-center\">🔒 Members only</span>"
                }).ToList();

                GuestNotice.Visible = !signedIn;
                EmptyState.Visible = rows.Count == 0;
                LessonList.DataSource = rows;
                LessonList.DataBind();
            }
        }
    }
}
