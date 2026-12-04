using Microsoft.AspNetCore.Mvc;
using RaceDay.Mvc.Controllers;
using RaceDay.Mvc.Filters;
using RaceDay.Mvc.Models.Api;
using RaceDay.Mvc.Services;

namespace RaceDay.Mvc.Areas.Organiser.Controllers
{
    // Every organiser page requires a logged-in session with the Organiser role
    [Area("Organiser")]
    [SessionAuthorize(RaceDayValues.Roles.Organiser)]
    public abstract class OrganiserControllerBase : RaceDayController
    {
        protected IRaceDayApiClient Api { get; }

        protected OrganiserControllerBase(IRaceDayApiClient api)
        {
            Api = api;
        }

        // Loads an event and makes sure it belongs to the logged-in organiser
        protected async Task<(EventModel? Event, IActionResult? Failure)> LoadOwnEventAsync(int eventId)
        {
            var result = await Api.GetEventAsync(eventId);

            if (!result.Success || result.Data == null)
            {
                ShowError(result.IsNotFound ? "That event could not be found." : result.ErrorMessage);
                return (null, RedirectToAction("Index", "Events"));
            }

            if (result.Data.OrganiserId != CurrentUserId)
            {
                return (null, RedirectToAction("AccessDenied", "Account", new { area = "" }));
            }

            return (result.Data, null);
        }
    }
}
