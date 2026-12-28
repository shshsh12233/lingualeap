using System;
using System.Threading.Tasks;
using LinguaLeapWebForms.Data;
using LinguaLeapWebForms.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin;
using Microsoft.Owin.Host.SystemWeb;
using Microsoft.Owin.Security.Cookies;
using Owin;

[assembly: OwinStartup(typeof(LinguaLeapWebForms.Startup))]

namespace LinguaLeapWebForms
{
    // OWIN startup: sets up ASP.NET Identity and the sign-in cookie.
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // One DbContext and Identity managers per request (via GetOwinContext()).
            app.CreatePerOwinContext(ApplicationDbContext.Create);
            app.CreatePerOwinContext<ApplicationUserManager>(ApplicationUserManager.Create);
            app.CreatePerOwinContext<ApplicationRoleManager>(ApplicationRoleManager.Create);
            app.CreatePerOwinContext<ApplicationSignInManager>(ApplicationSignInManager.Create);

            app.UseCookieAuthentication(new CookieAuthenticationOptions
            {
                AuthenticationType = DefaultAuthenticationTypes.ApplicationCookie,
                LoginPath = new PathString("/Account/Login.aspx"),

                // Not signed in: redirect to the login page, keeping ReturnUrl.
                CookieName = "LinguaLeap.Auth",

                // Write the auth cookie through System.Web, otherwise System.Web can overwrite it
                // and the sign-in doesn't stick (this is Microsoft's fix for that).
                CookieManager = new SystemWebCookieManager(),

                // Hidden from page script. SameSite=Lax comes from <httpCookies> in Web.config.
                CookieHttpOnly = true,

                // Check the security stamp on every request so a role change, password reset or
                // deleted account takes effect straight away.
                Provider = new CookieAuthenticationProvider
                {
                    OnValidateIdentity = ValidateAndRefreshIdentity
                }
            });
        }

        private static readonly Func<CookieValidateIdentityContext, Task> StampValidator =
            SecurityStampValidator.OnValidateIdentity<ApplicationUserManager, ApplicationUser>(
                validateInterval: TimeSpan.Zero,
                regenerateIdentity: (manager, user) => user.GenerateUserIdentityAsync(manager));

        // Also use the rebuilt identity for this request, so a role change shows on the very next page.
        private static async Task ValidateAndRefreshIdentity(CookieValidateIdentityContext context)
        {
            await StampValidator(context);

            var grant = context.OwinContext.Authentication.AuthenticationResponseGrant;
            if (context.Identity != null && grant != null && grant.Identity != null)
            {
                context.ReplaceIdentity(grant.Identity);
            }
        }
    }
}
