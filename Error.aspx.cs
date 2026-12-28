using System;
using System.Web.UI;
using LinguaLeapWebForms.Data;

namespace LinguaLeapWebForms
{
    // Friendly 500 page. No details of the error are shown to the visitor.
    public partial class ErrorPage : Page
    {
        protected string ColourTheme
        {
            get { return Themes.CurrentFor(Context); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.StatusCode = 500;
            Response.TrySkipIisCustomErrors = true;
        }
    }
}
