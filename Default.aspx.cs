using System;
using System.Linq;
using System.Web.UI;
using LinguaLeapWebForms.Data;

namespace LinguaLeapWebForms
{
    // Home page: welcome banner and the list of languages on offer.
    public partial class Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            // Different call to action for guests and signed-in users.
            var signedIn = Request.IsAuthenticated;
            GuestCta.Visible = !signedIn;
            MemberCta.Visible = signedIn;

            using (var db = new ApplicationDbContext())
            {
                var languages = db.Languages
                    .OrderBy(l => l.Name)
                    .Select(l => new
                    {
                        l.Id,
                        l.Name,
                        l.Description,
                        LessonCount = l.Lessons.Count()
                    })
                    .ToList();

                LanguageList.DataSource = languages;
                LanguageList.DataBind();

                var lessonTotal = languages.Sum(l => l.LessonCount);
                CatalogueSummary.Text = string.Format(
                    "{0} {1}, {2} {3} in total.",
                    languages.Count,
                    languages.Count == 1 ? "language" : "languages",
                    lessonTotal,
                    lessonTotal == 1 ? "lesson" : "lessons");
            }
        }
    }
}
