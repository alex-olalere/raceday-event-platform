using Azure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RaceDay___MS.Services;
using static RaceDay___MS.Model.RaceDayConstant;

namespace RaceDay___MS.Controllers
{
    // References
    // https://learn.microsoft.com/en-us/aspnet/core/mvc/models/file-uploads
    // https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase.file
    // https://learn.microsoft.com/en-us/azure/storage/blobs/storage-blob-download

    // Part 3: serves images stored in Azure Blob Storage (event banners + profile pictures).
    // The MVC app requests images from here, so it never needs Azure credentials or direct access.
    [ApiController]
    [Route("api/files")]
    [Authorize(Roles = Roles.All)]
    public class FilesController : ControllerBase
    {
        private readonly IBlobStorage _blobStorage;
        private readonly ILogger<FilesController> _logger;
        private readonly string[] _allowedContainers;

        public FilesController(
            IBlobStorage blobStorage,
            IConfiguration configuration,
            ILogger<FilesController> logger)
        {
            _blobStorage = blobStorage;
            _logger = logger;
            _allowedContainers = new[]
            {
                configuration["BlobStorage:ProfilePicturesContainer"] ?? "profile-pictures",
                configuration["BlobStorage:EventBannersContainer"] ?? "event-banners"
            };
        }

        [HttpGet("{container}/{blobName}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> GetImage(string container, string blobName)
        {
            // Only the RaceDay image containers can be read, and only single file names (no paths)
            if (!_allowedContainers.Contains(container) ||
                blobName.Contains('/') ||
                blobName.Contains('\\') ||
                blobName.Contains(".."))
            {
                return NotFound();
            }

            try
            {
                var image = await _blobStorage.DownloadImageAsync(container, blobName);

                if (image == null)
                {
                    return NotFound();
                }

                Response.Headers.CacheControl = "private, max-age=3600";

                return File(image.Content, image.ContentType);
            }
            catch (RequestFailedException ex)
            {
                _logger.LogError(ex, "Could not read {Blob} from container {Container}", blobName, container);
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "Image storage is currently unavailable.");
            }
        }
    }
}
