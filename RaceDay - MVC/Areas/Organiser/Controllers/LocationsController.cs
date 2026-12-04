using Microsoft.AspNetCore.Mvc;
using RaceDay.Mvc.Models.Api;
using RaceDay.Mvc.Services;
using RaceDay.Mvc.ViewModels;

namespace RaceDay.Mvc.Areas.Organiser.Controllers
{
    // Venues that events are hosted at (needed before an event can be created)
    public class LocationsController : OrganiserControllerBase
    {
        public LocationsController(IRaceDayApiClient api) : base(api)
        {
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? returnUrl = null)
        {
            var result = await Api.GetLocationsAsync();

            if (!result.Success)
            {
                ShowError(result.ErrorMessage);
            }

            return View(new LocationsPageViewModel
            {
                Locations = ListOrEmpty(result),
                ReturnUrl = returnUrl
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [Bind(Prefix = "NewLocation")] LocationFormViewModel model,
            string? returnUrl = null)
        {
            if (ModelState.IsValid)
            {
                var result = await Api.CreateLocationAsync(new LocationRequest(
                    model.LocationName.Trim(),
                    model.Address?.Trim(),
                    model.Province,
                    model.Coordinates?.Trim()));

                if (result.Success && result.Data != null)
                {
                    ShowSuccess($"{result.Data.LocationName} has been added.");

                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return LocalRedirect(returnUrl);
                    }

                    return RedirectToAction(nameof(Index));
                }

                AddApiErrors<LocationFormViewModel>(result);
                MoveErrorsToPrefix("NewLocation");
            }

            var locations = await Api.GetLocationsAsync();

            return View(nameof(Index), new LocationsPageViewModel
            {
                Locations = ListOrEmpty(locations),
                NewLocation = model,
                ReturnUrl = returnUrl
            });
        }

        // API field errors are keyed "LocationName" - the form fields are "NewLocation.LocationName"
        private void MoveErrorsToPrefix(string prefix)
        {
            foreach (var key in ModelState.Keys.Where(k => k.Length > 0 && !k.StartsWith(prefix + ".")).ToList())
            {
                foreach (var error in ModelState[key]!.Errors)
                {
                    ModelState.AddModelError($"{prefix}.{key}", error.ErrorMessage);
                }

                ModelState.Remove(key);
            }
        }
    }
}
