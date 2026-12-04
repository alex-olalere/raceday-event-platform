using Microsoft.AspNetCore.Mvc;
using RaceDay.Mvc.Models.Api;
using RaceDay.Mvc.Services;
using RaceDay.Mvc.ViewModels;

namespace RaceDay.Mvc.Areas.Organiser.Controllers
{
    // Everyone who entered an event, with their category and colour-coded enrolment status
    public class EnrolmentsController : OrganiserControllerBase
    {
        private static readonly string[] AllowedStatuses =
        {
            RaceDayValues.EnrolmentStatuses.Registered,
            RaceDayValues.EnrolmentStatuses.Cancelled
        };

        public EnrolmentsController(IRaceDayApiClient api) : base(api)
        {
        }

        // id = event id
        [HttpGet]
        public async Task<IActionResult> Index(int id, string? category = null)
        {
            var (ev, failure) = await LoadOwnEventAsync(id);

            if (failure != null)
            {
                return failure;
            }

            var enrolments = await Api.GetEventEnrolmentsAsync(id);

            if (!enrolments.Success)
            {
                ShowError(enrolments.ErrorMessage);
            }

            return View(new EnrolmentsPageViewModel
            {
                Event = ev!,
                Enrolments = ListOrEmpty(enrolments),
                CategoryFilter = category
            });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int enrolmentId, int eventId, string status)
        {
            if (!AllowedStatuses.Contains(status))
            {
                ShowError("Choose Registered or Cancelled. Completed is set automatically when a result is captured.");
                return RedirectToAction(nameof(Index), new { id = eventId });
            }

            var result = await Api.UpdateEnrolmentStatusAsync(enrolmentId, status);

            if (result.Success && result.Data != null)
            {
                ShowSuccess($"{result.Data.ParticipantName}'s entry is now {status}.");
            }
            else
            {
                ShowError(ErrorText(result));
            }

            return RedirectToAction(nameof(Index), new { id = eventId });
        }
    }
}
