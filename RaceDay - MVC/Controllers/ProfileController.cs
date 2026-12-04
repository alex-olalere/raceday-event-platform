using Microsoft.AspNetCore.Mvc;
using RaceDay.Mvc.Filters;
using RaceDay.Mvc.Models.Api;
using RaceDay.Mvc.Services;
using RaceDay.Mvc.ViewModels;

namespace RaceDay.Mvc.Controllers
{
    // View and update personal details + upload a profile picture
    
    [SessionAuthorize]
    public class ProfileController : RaceDayController
    {
        private readonly IRaceDayApiClient _api;

        public ProfileController(IRaceDayApiClient api)
        {
            _api = api;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var result = await _api.GetUserAsync(CurrentUserId);

            if (!result.Success || result.Data == null)
            {
                ShowError(result.ErrorMessage ?? "We couldn't load your profile.");
                return RedirectToRoleHome();
            }

            var user = result.Data;

            return View(new ProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email,
                DateOfBirth = user.DateOfBirth,
                CellNumber = user.CellNumber ?? string.Empty,
                CurrentImageUrl = user.ProfileImageUrl,
                Role = user.Role
            });
        }

        [HttpPost]
        public async Task<IActionResult> Index(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _api.UpdateProfileAsync(CurrentUserId, new UpdateProfileRequest(
                model.FullName.Trim(),
                model.DateOfBirth,
                model.Email.Trim(),
                string.IsNullOrWhiteSpace(model.NewPassword) ? null : model.NewPassword,
                model.CellNumber.Trim(),
                model.ProfilePic));

            if (!result.Success || result.Data == null)
            {
                AddApiErrors<ProfileViewModel>(result, new Dictionary<string, string>
                {
                    ["Password"] = nameof(ProfileViewModel.NewPassword)
                });

                return View(model);
            }

            HttpContext.Session.UpdateProfile(result.Data.FullName, result.Data.ProfileImageUrl);

            ShowSuccess("Your profile has been updated.");
            return RedirectToAction(nameof(Index));
        }
    }
}
