using Microsoft.AspNetCore.Mvc;
using RaceDay.Mvc.Services;
using RaceDay.Mvc.ViewModels;

namespace RaceDay.Mvc.Areas.Participant.Controllers
{
    // "My results": personal race history - event, date, category, finish time and position out of all finishers
    public class ResultsController : ParticipantControllerBase
    {
        public ResultsController(IRaceDayApiClient api) : base(api)
        {
        }

        public async Task<IActionResult> Index()
        {
            var result = await Api.GetMyResultsAsync(CurrentUserId);

            if (!result.Success)
            {
                ShowError(result.ErrorMessage);
            }

            return View(new MyResultsViewModel
            {
                Results = ListOrEmpty(result).OrderByDescending(r => r.EventDate).ToList()
            });
        }
    }
}
