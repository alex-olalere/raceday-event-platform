using Microsoft.AspNetCore.Mvc;
using RaceDay.Mvc.Models.Api;
using RaceDay.Mvc.Services;
using RaceDay.Mvc.ViewModels;

namespace RaceDay.Mvc.Areas.Organiser.Controllers
{
    // Add, rename and remove the age or distance categories of an event.
    // The API enforces the rule that one event cannot mix Age and Distance categories.
    public class CategoriesController : OrganiserControllerBase
    {
        public CategoriesController(IRaceDayApiClient api) : base(api)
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

            var categories = await Api.GetCategoriesAsync(id);

            var model = new CategoriesPageViewModel
            {
                Event = ev!,
                Categories = ListOrEmpty(categories)
            };

            model.NewCategory = new CategoryFormViewModel
            {
                EventId = id,
                CategoryType = model.CurrentType ?? "Distance"
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create([Bind(Prefix = "NewCategory")] CategoryFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ShowError(ModelStateErrorText());
                return RedirectToAction(nameof(Index), new { id = model.EventId });
            }

            var result = await Api.AddCategoryAsync(model.EventId,
                new CategoryRequest(model.CategoryType, model.CategoryName.Trim()));

            if (result.Success)
            {
                ShowSuccess($"Category '{model.CategoryName.Trim()}' added.");
            }
            else
            {
                ShowError(ErrorText(result));
            }

            return RedirectToAction(nameof(Index), new { id = model.EventId });
        }

        [HttpPost]
        public async Task<IActionResult> Update(CategoryFormViewModel model)
        {
            if (!ModelState.IsValid || model.CategoryId is null)
            {
                ShowError(ModelStateErrorText());
                return RedirectToAction(nameof(Index), new { id = model.EventId });
            }

            var result = await Api.UpdateCategoryAsync(model.CategoryId.Value,
                new CategoryRequest(model.CategoryType, model.CategoryName.Trim()));

            if (result.Success)
            {
                ShowSuccess($"Category updated to '{model.CategoryName.Trim()}'.");
            }
            else
            {
                ShowError(ErrorText(result));
            }

            return RedirectToAction(nameof(Index), new { id = model.EventId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, int eventId)
        {
            var result = await Api.DeleteCategoryAsync(id);

            if (result.Success)
            {
                ShowSuccess("Category removed.");
            }
            else
            {
                ShowError(ErrorText(result));
            }

            return RedirectToAction(nameof(Index), new { id = eventId });
        }
    }
}
