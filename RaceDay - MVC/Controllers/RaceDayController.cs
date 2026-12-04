using Microsoft.AspNetCore.Mvc;
using RaceDay.Mvc.Models.Api;
using RaceDay.Mvc.Services;

namespace RaceDay.Mvc.Controllers
{
    // Base class for every RaceDay controller: shared helpers for the session,
    // role-based redirects, toast messages and showing API errors on forms.
    public abstract class RaceDayController : Controller
    {
        protected int CurrentUserId => HttpContext.Session.GetUserId() ?? 0;

        // Sends the user to the home page for their role
        protected IActionResult RedirectToRoleHome()
        {
            var session = HttpContext.Session;

            if (session.IsOrganiser())
            {
                return RedirectToAction("Index", "Dashboard", new { area = "Organiser" });
            }

            if (session.IsParticipant())
            {
                return RedirectToAction("Index", "Events", new { area = "Participant" });
            }

            return RedirectToAction("Index", "Home", new { area = "" });
        }

        protected void ShowSuccess(string message) => TempData["Success"] = message;

        protected void ShowError(string? message) =>
            TempData["Error"] = message ?? "Something went wrong. Please try again.";

        protected void AddApiErrors<TModel>(ApiResult result, IDictionary<string, string>? fieldMap = null)
        {
            var properties = typeof(TModel).GetProperties().Select(p => p.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var addedFieldError = false;

            foreach (var (field, messages) in result.ValidationErrors)
            {
                var key = fieldMap != null && fieldMap.TryGetValue(field, out var mapped) ? mapped : field;
                var target = properties.Contains(key) ? key : string.Empty;

                foreach (var message in messages)
                {
                    ModelState.AddModelError(target, message);
                    addedFieldError = true;
                }
            }

            if (!addedFieldError || result.ValidationErrors.Count == 0)
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Something went wrong. Please try again.");
            }
        }

        protected IActionResult ApiFailure(ApiResult result, string fallbackAction = "Index")
        {
            ShowError(result.ErrorMessage);

            return result.IsForbidden
                ? RedirectToAction("AccessDenied", "Account", new { area = "" })
                : RedirectToAction(fallbackAction);
        }

        protected static string ErrorText(ApiResult result)
        {
            var fieldMessages = result.ValidationErrors.SelectMany(e => e.Value).Where(m => m.Length > 0).ToList();

            return fieldMessages.Count > 0
                ? string.Join(" ", fieldMessages)
                : result.ErrorMessage ?? "Something went wrong. Please try again.";
        }
   
        protected string ModelStateErrorText() =>
            string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Distinct());

        protected static List<T> ListOrEmpty<T>(ApiResult<List<T>> result) =>
            result.Success && result.Data != null ? result.Data : new List<T>();

        protected bool IsOrganiser => HttpContext.Session.GetRole() == RaceDayValues.Roles.Organiser;
    }
}
