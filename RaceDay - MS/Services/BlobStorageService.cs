using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace RaceDay___MS.Services
{
    // https://learn.microsoft.com/en-us/azure/storage/blobs/storage-quickstart-blobs-dotnet
    // https://learn.microsoft.com/en-us/azure/storage/common/storage-use-azurite
    public class BlobStorageService:IBlobStorage
    {
        private readonly BlobServiceClient _blobServiceClient;

        public BlobStorageService(BlobServiceClient blobServiceClient)
        {
            _blobServiceClient = blobServiceClient;
        }

        public async Task<string> UploadImageAsync(
            IFormFile file,
            string containerName,
            string fileNamePrefix)
        {
            var container = await GetContainerAsync(containerName);

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var blobName = $"{fileNamePrefix}-{Guid.NewGuid():N}{extension}";
            var blob = container.GetBlobClient(blobName);

            await using var stream = file.OpenReadStream();

            await blob.UploadAsync(stream, new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders { ContentType = file.ContentType }
            });

            return blob.Uri.ToString();
        }

        public async Task DeleteImageAsync(
            string? imageUrl,
            string containerName)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
            {
                return;
            }

            var blobName = Path.GetFileName(new Uri(imageUrl).LocalPath);

            await _blobServiceClient
                .GetBlobContainerClient(containerName)
                .GetBlobClient(blobName)
                .DeleteIfExistsAsync();
        }

        // Part 3: streams an image out of Blob Storage so the API can serve it to the MVC app.
        
        public async Task<BlobImage?> DownloadImageAsync(
            string containerName,
            string blobName)
        {
            var blob = _blobServiceClient
                .GetBlobContainerClient(containerName)
                .GetBlobClient(blobName);

            try
            {
                var response = await blob.DownloadStreamingAsync();

                var contentType = response.Value.Details.ContentType;

                return new BlobImage(
                    response.Value.Content,
                    string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType);
            }
            catch (RequestFailedException ex) when (ex.Status == StatusCodes.Status404NotFound)
            {
                return null;
            }
        }
        private async Task<BlobContainerClient> GetContainerAsync(string containerName)
        {
            var container = _blobServiceClient.GetBlobContainerClient(containerName);

            try
            {
                
                await container.CreateIfNotExistsAsync(PublicAccessType.Blob);
            }
            catch (RequestFailedException)
            {
                
                await container.CreateIfNotExistsAsync(PublicAccessType.None);
            }

            return container;
        }

    }
}

// https://www.c-sharpcorner.com/blogs/integrating-azure-blob-storage-with-a-net-10-web-api?srsltid=AU7gw4XQ1Q8BjcraERRmGWPbdDrzDsssaF_sOiPcLwK_7p4TmYrlSP_T