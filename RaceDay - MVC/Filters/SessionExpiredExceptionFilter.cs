using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using RaceDay.Mvc.Services;

namespace RaceDay.Mvc.Filters
{
    // References
    // https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/filters#exception-filters

    // If the API says the JWT is no longer valid, end the session and send the user to log in again
    public class SessionExpiredExceptionFilter : IExceptionFilter
    {
        private readonly ITempDataDictionaryFactory _tempDataFactory;

        public SessionExpiredExceptionFilter(ITempDataDictionaryFactory tempDataFactory)
        {
            _tempDataFactory = tempDataFactory;
        }

        public void OnException(ExceptionContext context)
        {
            if (context.Exception is not SessionExpiredException expired)
            {
                return;
            }

            var httpContext = context.HttpContext;
            httpContext.Session.SignOut();

            var tempData = _tempDataFactory.GetTempData(httpContext);
            tempData["Error"] = expired.Message;

            var returnUrl = HttpMethods.IsGet(httpContext.Request.Method)
                ? httpContext.Request.Path + httpContext.Request.QueryString
                : null;

            context.Result = new RedirectToActionResult("Login", "Account", new { area = "", returnUrl });
            context.ExceptionHandled = true;
        }
    }
}
