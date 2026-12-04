using Microsoft.AspNetCore.Mvc;
using RaceDay.Mvc.Models.Api;
using RaceDay.Mvc.Services;
using RaceDay.Mvc.ViewModels;

namespace RaceDay.Mvc.Areas.Participant.Controllers
{
    // Participant home: browse/filter upcoming events, view an event and enrol in a category
    public class EventsController : ParticipantControllerBase
    {
        public EventsController(IRaceDayApiClient api) : base(api)
        {
        }

        [HttpGet]
        public async Task<IActionResult> Index(EventFilterViewModel filter)
        {
            if (filter.From.HasValue && filter.To.HasValue && filter.From > filter.To)
            {
                ModelState.AddModelError(nameof(filter.To), "The 'To' date must be on or after the 'From' date.");
            }

            if (!string.IsNullOrEmpty(filter.Type) && !RaceDayValues.EventTypes.Contains(filter.Type))
            {
                filter.Type = null;
            }

            var model = new ParticipantEventsViewModel { Filter = filter };

            var locations = await Api.GetLocationsAsync();
            model.Locations = ListOrEmpty(locations);

            if (ModelState.IsValid)
            {
                var events = await Api.GetUpcomingEventsAsync(new EventFilter(
                    filter.Search, filter.Type, filter.LocationId, filter.From, filter.To));

                if (!events.Success)
                {
                    ShowError(events.ErrorMessage);
                }

                model.Events = ListOrEmpty(events);
            }

            var mine = await Api.GetMyEnrolmentsAsync(CurrentUserId);
            model.MyStatuses = ListOrEmpty(mine)
                .GroupBy(e => e.EventId)
                .ToDictionary(g => g.Key, g => g.First().Status);

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var model = await BuildDetailsAsync(id);

            if (model == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Enrol(int id, int? categoryId)
        {
            if (categoryId is null or <= 0)
            {
                var redisplay = await BuildDetailsAsync(id);

                if (redisplay == null)
                {
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(nameof(EventDetailsViewModel.CategoryId), "Choose a category to enter.");
                return View(nameof(Details), redisplay);
            }

            var result = await Api.EnrolAsync(id, categoryId.Value);

            if (!result.Success || result.Data == null)
            {
                ShowError(ErrorText(result));
                return RedirectToAction(nameof(Details), new { id });
            }

            ShowSuccess($"You're in! Your entry for {result.Data.EventName} ({result.Data.CategoryName}) is confirmed.");
            return RedirectToAction("Index", "Enrolments");
        }

        private async Task<EventDetailsViewModel?> BuildDetailsAsync(int eventId)
        {
            var ev = await Api.GetEventAsync(eventId);

            if (!ev.Success || ev.Data == null)
            {
                ShowError(ev.IsNotFound ? "That event could not be found." : ev.ErrorMessage);
                return null;
            }

            var categories = await Api.GetCategoriesAsync(eventId);
            var mine = await Api.GetMyEnrolmentsAsync(CurrentUserId);

            return new EventDetailsViewModel
            {
                Event = ev.Data,
                Categories = ListOrEmpty(categories),
                MyEnrolment = ListOrEmpty(mine).FirstOrDefault(e => e.EventId == eventId)
            };
        }
    }
}
