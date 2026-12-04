using Microsoft.AspNetCore.Mvc;
using RaceDay.Mvc.Filters;
using RaceDay.Mvc.Services;

namespace RaceDay.Mvc.Controllers
{
    // References
    // https://learn.microsoft.com/en-us/aspnet/core/mvc/models/file-uploads
    // https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase.file

    // Shows images that the API stored in Azure Blob Storage.
   
   
    [SessionAuthorize]
    [Route("media")]
    public class MediaController : RaceDayController
    {
        private readonly IRaceDayApiClient _api;

        public MediaController(IRaceDayApiClient api)
        {
            _api = api;
        }

        [HttpGet("{container}/{blobName}")]
        public async Task<IActionResult> Image(string container, string blobName)
        {
            var result = await _api.GetImageAsync(container, blobName);

            if (!result.Success || result.Data == null)
            {
                // Missing/unavailable image -> branded placeholder instead of a broken image
                var placeholder = container.Contains("profile", StringComparison.OrdinalIgnoreCase)
                    ? "~/img/avatar-placeholder.svg"
                    : "~/img/banner-placeholder.svg";

                return File(placeholder, "image/svg+xml");
            }

            Response.Headers.CacheControl = "private, max-age=3600";

            return File(result.Data.Content, result.Data.ContentType);
        }
    }
}
