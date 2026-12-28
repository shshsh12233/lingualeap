using System;
using System.Web;
using System.Web.UI;
using LinguaLeapWebForms.Data;

namespace LinguaLeapWebForms
{
    // App events: seed the database on startup, update the daily streak on each request,
    // and show a friendly page when someone types unsafe input.
    public class Global : HttpApplication
    {
        // Runs once when the app starts.
        protected void Application_Start(object sender, EventArgs e)
        {
            // Client-side validation needs jQuery registered for the validators' unobtrusive mode.
            ScriptManager.ScriptResourceMapping.AddDefinition(
                "jquery",
                new ScriptResourceDefinition
                {
                    Path = "~/Scripts/jquery.min.js",
                    DebugPath = "~/Scripts/jquery.min.js",
                    CdnPath = "https://code.jquery.com/jquery-3.7.1.min.js",
                    CdnDebugPath = "https://code.jquery.com/jquery-3.7.1.js"
                });

            // Create/update the database and add the starter courses.
            SeedContent.Initialize();

            // Roles must exist before any account can be put in one.
            SeedAccounts.Initialize();
        }

        // Runs once the signed-in user is known: update the daily streak.
        protected void Application_PostAuthenticateRequest(object sender, EventArgs e)
        {
            DailyStreak.Update(Context);
        }

        // HTML typed where it isn't allowed: show a friendly page instead of the error page.
        protected void Application_Error(object sender, EventArgs e)
        {
            if (Server.GetLastError() is HttpRequestValidationException)
            {
                Server.ClearError();
                Response.Redirect("~/Account/InputRejected.aspx", endResponse: false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }
    }
}
