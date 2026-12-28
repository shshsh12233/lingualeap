using System;
using System.Web.UI;

namespace LinguaLeapWebForms
{
    // Friendly 404 page (set up in Web.config). Keeps the 404 status.
    public partial class NotFound : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.StatusCode = 404;
            Response.TrySkipIisCustomErrors = true;
        }
    }
}
