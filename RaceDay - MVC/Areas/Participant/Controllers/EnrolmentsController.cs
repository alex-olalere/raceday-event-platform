using Microsoft.AspNetCore.Mvc;
using RaceDay.Mvc.Services;
using RaceDay.Mvc.ViewModels;

namespace RaceDay.Mvc.Areas.Participant.Controllers
{
    // "My entries": every event the participant enrolled for and the enrolment status
    public class EnrolmentsController : ParticipantControllerBase
    {
        public EnrolmentsController(IRaceDayApiClient api) : base(api)
        {
        }

        public async Task<IActionResult> Index()
        {
            var result = await Api.GetMyEnrolmentsAsync(CurrentUserId);

            if (!result.Success)
            {
                ShowError(result.ErrorMessage);
            }

            var enrolments = ListOrEmpty(result);
            var now = DateTime.Now;

            return View(new MyEnrolmentsViewModel
            {
                Upcoming = enrolments.Where(e => e.EventDate >= now).OrderBy(e => e.EventDate).ToList(),
                Past = enrolments.Where(e => e.EventDate < now).OrderByDescending(e => e.EventDate).ToList()
            });
        }
    }
}
