namespace RaceDay___MS.Services
{
    // https://learn.microsoft.com/en-us/azure/storage/blobs/storage-quickstart-blobs-dotnet
    // https://learn.microsoft.com/en-us/azure/storage/common/storage-use-azurite

    //Stores images in blob storage both profile picuture and event banner in different containers
    //Returns only the URL of the images saved
    public interface IBlobStorage
    {
        Task<string> UploadImageAsync(
        IFormFile file,
        string containerName,
        string fileNamePrefix);

        Task DeleteImageAsync(
            string? imageUrl,
            string containerName);

        // Part 3: reads an image back out of a container (returns null when it does not exist)
        Task<BlobImage?> DownloadImageAsync(
            string containerName,
             string blobName);
    }
}
