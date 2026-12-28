using System;
using System.Linq;
using System.Web.UI;
using LinguaLeapWebForms.Data;

namespace LinguaLeapWebForms
{
    // List of all languages with how many lessons each one has.
    public partial class Languages : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            using (var db = new ApplicationDbContext())
            {
                var languages = db.Languages
                    .OrderBy(l => l.Name)
                    .Select(l => new { l.Id, l.Name, l.Description, Count = l.Lessons.Count() })
                    .ToList()
                    .Select(l => new
                    {
                        l.Id,
                        l.Name,
                        l.Description,
                        LessonLabel = l.Count + (l.Count == 1 ? " lesson" : " lessons")
                    })
                    .ToList();

                EmptyState.Visible = languages.Count == 0;
                LanguageList.DataSource = languages;
                LanguageList.DataBind();
            }
        }
    }
}
