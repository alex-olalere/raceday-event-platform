using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RaceDay.Mvc.Services;
using RaceDay.Mvc.ViewModels;

namespace RaceDay.Mvc.Controllers
{
    // References
    // https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling

    // Public landing page + friendly error pages
    public class HomeController : RaceDayController
    {
        public IActionResult Index()
        {
            // Logged-in users go straight to their own role's home page
            if (HttpContext.Session.IsLoggedIn())
            {
                return RedirectToRoleHome();
            }

            return View();
        }

        // Used by UseExceptionHandler - re-executed with the original HTTP method, so no verb or antiforgery checks
        [IgnoreAntiforgeryToken]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
                StatusCode = 500
            });
        }

        // Used by UseStatusCodePagesWithReExecute (404 etc.)
        [IgnoreAntiforgeryToken]
        [Route("Home/Status/{code:int}")]
        public IActionResult Status(int code)
        {
            Response.StatusCode = code;

            return View(new ErrorViewModel
            {
                RequestId = HttpContext.TraceIdentifier,
                StatusCode = code
            });
        }
    }
}
