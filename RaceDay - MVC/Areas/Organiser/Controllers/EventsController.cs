using Microsoft.AspNetCore.Mvc;
using RaceDay.Mvc.Models.Api;
using RaceDay.Mvc.Services;
using RaceDay.Mvc.ViewModels;

namespace RaceDay.Mvc.Areas.Organiser.Controllers
{
    // Create, view, edit and delete events (with an optional banner image uploaded to Blob Storage via the API)
    public class EventsController : OrganiserControllerBase
    {
        public EventsController(IRaceDayApiClient api) : base(api)
        {
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var result = await Api.GetMyEventsAsync();

            if (!result.Success)
            {
                ShowError(result.ErrorMessage);
            }

            // Upcoming events first (soonest first), then past events (most recent first)
            var events = ListOrEmpty(result);
            var ordered = events.Where(e => e.IsUpcoming).OrderBy(e => e.EventDate)
                .Concat(events.Where(e => !e.IsUpcoming).OrderByDescending(e => e.EventDate))
                .ToList();

            return View(ordered);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var (ev, failure) = await LoadOwnEventAsync(id);

            if (failure != null)
            {
                return failure;
            }

            var categories = await Api.GetCategoriesAsync(id);
            ViewBag.Categories = ListOrEmpty(categories);

            return View(ev);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new EventFormViewModel
            {
                EventDate = DateTime.Today.AddDays(30).AddHours(7)
            };

            await LoadLocationsAsync(model);

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(EventFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadLocationsAsync(model);
                return View(model);
            }

            var result = await Api.CreateEventAsync(ToRequest(model));

            if (!result.Success || result.Data == null)
            {
                AddApiErrors<EventFormViewModel>(result, BannerFieldMap);
                await LoadLocationsAsync(model);
                return View(model);
            }

            ShowSuccess($"{result.Data.Name} has been created. Now add its categories so participants can enter.");
            return RedirectToAction("Index", "Categories", new { id = result.Data.EventId });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var (ev, failure) = await LoadOwnEventAsync(id);

            if (failure != null)
            {
                return failure;
            }

            var model = new EventFormViewModel
            {
                EventId = ev!.EventId,
                Name = ev.Name,
                Description = ev.Description,
                EventDate = ev.EventDate,
                Distance = ev.Distance,
                EventType = ev.EventType,
                LocationId = ev.LocationId,
                CurrentImageUrl = ev.ImageUrl
            };

            await LoadLocationsAsync(model);

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, EventFormViewModel model)
        {
            model.EventId = id;

            if (!ModelState.IsValid)
            {
                await LoadLocationsAsync(model);
                return View(model);
            }

            var result = await Api.UpdateEventAsync(id, ToRequest(model));

            if (!result.Success || result.Data == null)
            {
                if (result.IsForbidden || result.IsNotFound)
                {
                    return ApiFailure(result);
                }

                AddApiErrors<EventFormViewModel>(result, BannerFieldMap);
                await LoadLocationsAsync(model);
                return View(model);
            }

            ShowSuccess($"{result.Data.Name} has been updated.");
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await Api.DeleteEventAsync(id);

            if (!result.Success)
            {
                return ApiFailure(result);
            }

            ShowSuccess("The event has been deleted.");
            return RedirectToAction(nameof(Index));
        }

        // The API calls the banner field "ImageUrl"; on the form it is "Banner"
        private static readonly Dictionary<string, string> BannerFieldMap = new()
        {
            ["ImageUrl"] = nameof(EventFormViewModel.Banner)
        };

        private static EventRequest ToRequest(EventFormViewModel model) => new(
            model.LocationId ?? 0,
            model.Name.Trim(),
            string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
            model.EventDate!.Value,
            model.Distance!.Value,
            model.EventType,
            model.Banner);

        private async Task LoadLocationsAsync(EventFormViewModel model)
        {
            var locations = await Api.GetLocationsAsync();
            model.Locations = ListOrEmpty(locations);
        }
    }
}
