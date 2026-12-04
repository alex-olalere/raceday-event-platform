namespace RaceDay___MS.Services
{
     // The MVC app never talks to Azure directly - all file handling goes through the API.
     public record BlobImage(Stream Content, string ContentType);
}
