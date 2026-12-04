using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using RaceDay.Mvc.Services;

namespace RaceDay.Mvc.Filters
{
    // References
    // https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/filters#authorization-filters
    // https://learn.microsoft.com/en-us/aspnet/core/fundamentals/app-state#session-state

    // Protects pages using the session:
    // - not logged in (or token expired)  -> redirect to the login page (returns here afterwards)
    // - logged in with the wrong role      -> redirect to the access denied page
    
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class SessionAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        
        public string? Role { get; }

        public SessionAuthorizeAttribute(string? role = null)
        {
            Role = role;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var httpContext = context.HttpContext;
            var session = httpContext.Session;

            httpContext.Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
            httpContext.Response.Headers.Pragma = "no-cache";

            if (!session.IsLoggedIn())
            {
                session.SignOut();

                var returnUrl = httpContext.Request.Path + httpContext.Request.QueryString;

                context.Result = new RedirectToActionResult(
                    "Login", "Account", new { area = "", returnUrl });
                return;
            }

            if (Role != null && session.GetRole() != Role)
            {
                context.Result = new RedirectToActionResult(
                    "AccessDenied", "Account", new { area = "" });
            }
        }
    }
}
