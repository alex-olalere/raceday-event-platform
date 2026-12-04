using Microsoft.AspNetCore.Mvc;
using RaceDay.Mvc.Controllers;
using RaceDay.Mvc.Filters;
using RaceDay.Mvc.Models.Api;
using RaceDay.Mvc.Services;

namespace RaceDay.Mvc.Areas.Participant.Controllers
{
    // Every participant page requires a logged-in session with the Participant role
    [Area("Participant")]
    [SessionAuthorize(RaceDayValues.Roles.Participant)]
    public abstract class ParticipantControllerBase : RaceDayController
    {
        protected IRaceDayApiClient Api { get; }

        protected ParticipantControllerBase(IRaceDayApiClient api)
        {
            Api = api;
        }
    }
}
