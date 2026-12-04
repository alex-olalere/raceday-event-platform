using System.Net;
using Microsoft.AspNetCore.Mvc;
using RaceDay.Mvc.Models.Api;
using RaceDay.Mvc.Services;
using RaceDay.Mvc.ViewModels;

namespace RaceDay.Mvc.Controllers
{
    // References
    // https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation
    // https://learn.microsoft.com/en-us/aspnet/core/security/preventing-open-redirects
    // https://learn.microsoft.com/en-us/aspnet/core/fundamentals/app-state#session-state

    // Register, log in and log out - all through the Part 2 API (/api/auth/...)
    public class AccountController : RaceDayController
    {
        private readonly IRaceDayApiClient _api;

        public AccountController(IRaceDayApiClient api)
        {
            _api = api;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (HttpContext.Session.IsLoggedIn())
            {
                return RedirectToRoleHome();
            }

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _api.LoginAsync(model.Email.Trim(), model.Password);

            if (!result.Success || result.Data == null)
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Your email or password is incorrect.");
                model.Password = string.Empty;
                return View(model);
            }

            await StartSessionAsync(result.Data);

            ShowSuccess($"Welcome back, {FirstName(result.Data.FullName)}!");

            if (!string.IsNullOrEmpty(model.ReturnUrl) &&
                Url.IsLocalUrl(model.ReturnUrl) &&
                ReturnUrlSuitsRole(model.ReturnUrl, result.Data.Role))
            {
                return LocalRedirect(model.ReturnUrl);
            }

            return RedirectToRoleHome();
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (HttpContext.Session.IsLoggedIn())
            {
                return RedirectToRoleHome();
            }

            return View(new RegisterViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _api.RegisterAsync(new RegisterRequest(
                model.FullName.Trim(),
                model.DateOfBirth,
                model.Role,
                model.Email.Trim(),
                model.Password,
                string.IsNullOrWhiteSpace(model.CellNumber) ? null : model.CellNumber.Trim(),
                model.ProfilePic));

            if (!result.Success)
            {
                if (result.StatusCode == HttpStatusCode.Conflict)
                {
                    ModelState.AddModelError(nameof(model.Email), result.ErrorMessage ?? "This email is already registered.");
                }
                else
                {
                    AddApiErrors<RegisterViewModel>(result);
                }

                return View(model);
            }

            var login = await _api.LoginAsync(model.Email.Trim(), model.Password);

            if (login.Success && login.Data != null)
            {
                await StartSessionAsync(login.Data);
                ShowSuccess($"Welcome to RaceDay, {FirstName(login.Data.FullName)}! Your account is ready.");
                return RedirectToRoleHome();
            }

            ShowSuccess("Your account has been created. Please log in.");
            return RedirectToAction(nameof(Login));
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.SignOut();
            Response.Cookies.Delete(".RaceDay.Session");

            ShowSuccess("You have been logged out. See you at the start line!");
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        
        private async Task StartSessionAsync(LoginResponse login)
        {
            HttpContext.Session.SignIn(login);

            var profile = await _api.GetUserAsync(login.UserId);

            if (profile.Success && profile.Data != null)
            {
                HttpContext.Session.UpdateProfile(profile.Data.FullName, profile.Data.ProfileImageUrl);
            }
        }

        
        private static bool ReturnUrlSuitsRole(string returnUrl, string role)
        {
            if (returnUrl.StartsWith("/Organiser", StringComparison.OrdinalIgnoreCase))
            {
                return role == RaceDayValues.Roles.Organiser;
            }

            if (returnUrl.StartsWith("/Participant", StringComparison.OrdinalIgnoreCase))
            {
                return role == RaceDayValues.Roles.Participant;
            }

            return true;
        }

        private static string FirstName(string fullName) =>
            fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? fullName;
    }
}
