using Microsoft.AspNetCore.Mvc;
using RaceDay.Mvc.Services;
using RaceDay.Mvc.ViewModels;

namespace RaceDay.Mvc.Areas.Organiser.Controllers
{
    // Organiser home: summary of all their events, enrolments per event and upcoming dates
    public class DashboardController : OrganiserControllerBase
    {
        public DashboardController(IRaceDayApiClient api) : base(api)
        {
        }

        public async Task<IActionResult> Index()
        {
            var result = await Api.GetMyEventsAsync();

            if (!result.Success)
            {
                ShowError(result.ErrorMessage);
            }

            return View(new OrganiserDashboardViewModel
            {
                OrganiserName = HttpContext.Session.GetFullName(),
                Events = ListOrEmpty(result)
            });
        }
    }
}
