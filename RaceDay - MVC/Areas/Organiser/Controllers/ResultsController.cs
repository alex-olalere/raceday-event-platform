using Microsoft.AspNetCore.Mvc;
using RaceDay.Mvc.Helpers;
using RaceDay.Mvc.Models.Api;
using RaceDay.Mvc.Services;
using RaceDay.Mvc.ViewModels;

namespace RaceDay.Mvc.Areas.Organiser.Controllers
{
    // Capture and publish finish times and positions once an event has concluded
    public class ResultsController : OrganiserControllerBase
    {
        public ResultsController(IRaceDayApiClient api) : base(api)
        {
        }

        // id = event id
        [HttpGet]
        public async Task<IActionResult> Index(int id)
        {
            var (ev, failure) = await LoadOwnEventAsync(id);

            if (failure != null)
            {
                return failure;
            }

            return View(await BuildModelAsync(ev!));
        }

        [HttpPost]
        public async Task<IActionResult> Save(ResultsEntryViewModel model)
        {
            var (ev, failure) = await LoadOwnEventAsync(model.EventId);

            if (failure != null)
            {
                return failure;
            }

            if (!ev!.HasConcluded)
            {
                ShowError($"Results can be captured after the event on {UiHelpers.LongDate(ev.EventDate)}.");
                return RedirectToAction(nameof(Index), new { id = model.EventId });
            }

            // A row needs both a time and a position (or neither, to skip it)
            for (var i = 0; i < model.Rows.Count; i++)
            {
                var row = model.Rows[i];
                var hasTime = !string.IsNullOrWhiteSpace(row.FinishingTime);
                var hasPosition = row.Position.HasValue;

                if (hasTime && !hasPosition)
                {
                    ModelState.AddModelError($"Rows[{i}].Position", "Enter a position");
                }
                else if (!hasTime && hasPosition)
                {
                    ModelState.AddModelError($"Rows[{i}].FinishingTime", "Enter a finish time");
                }
            }

            if (!ModelState.IsValid)
            {
                var redisplay = await BuildModelAsync(ev);
                redisplay.Rows = model.Rows;
                ModelState.AddModelError(string.Empty, "Some rows need attention - nothing was published yet.");
                return View(nameof(Index), redisplay);
            }

            var saved = 0;
            var problems = new List<string>();

            foreach (var row in model.Rows)
            {
                if (string.IsNullOrWhiteSpace(row.FinishingTime) || !row.Position.HasValue)
                {
                    continue;
                }

                var time = row.FinishingTime.Trim();

                // Skip rows that have not changed since they were published
                if (time == row.SavedFinishingTime && row.Position == row.SavedPosition)
                {
                    continue;
                }

                var result = await Api.CaptureResultAsync(row.EnrollmentId, new ResultRequest(time, row.Position.Value));

                if (result.Success)
                {
                    saved++;
                }
                else
                {
                    problems.Add($"{row.ParticipantName}: {ErrorText(result)}");
                }
            }

            if (saved > 0)
            {
                ShowSuccess(saved == 1 ? "1 result published." : $"{saved} results published.");
            }

            if (problems.Count > 0)
            {
                ShowError(string.Join(" | ", problems));
            }
            else if (saved == 0)
            {
                TempData["Info"] = "There were no new or changed results to publish.";
            }

            return RedirectToAction(nameof(Index), new { id = model.EventId });
        }

        private async Task<ResultsEntryViewModel> BuildModelAsync(EventModel ev)
        {
            var enrolments = ListOrEmpty(await Api.GetEventEnrolmentsAsync(ev.EventId));
            var results = ListOrEmpty(await Api.GetEventResultsAsync(ev.EventId));
            var resultsByEnrolment = results.ToDictionary(r => r.EnrollmentId);

            var rows = enrolments
                .Where(e => e.Status != RaceDayValues.EnrolmentStatuses.Cancelled)
                .OrderBy(e => resultsByEnrolment.TryGetValue(e.EnrollmentId, out var r) ? r.Position : int.MaxValue)
                .ThenBy(e => e.CategoryName)
                .ThenBy(e => e.ParticipantName)
                .Select(e =>
                {
                    resultsByEnrolment.TryGetValue(e.EnrollmentId, out var existing);

                    return new ResultRowViewModel
                    {
                        EnrollmentId = e.EnrollmentId,
                        ParticipantName = e.ParticipantName,
                        CategoryName = e.CategoryName,
                        Status = e.Status,
                        FinishingTime = existing?.FinishingTime,
                        Position = existing?.Position,
                        SavedFinishingTime = existing?.FinishingTime,
                        SavedPosition = existing?.Position
                    };
                })
                .ToList();

            return new ResultsEntryViewModel
            {
                EventId = ev.EventId,
                Event = ev,
                Rows = rows,
                PublishedResults = results.OrderBy(r => r.Position).ToList()
            };
        }
    }
}
