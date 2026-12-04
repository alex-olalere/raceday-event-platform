using System.ComponentModel.DataAnnotations;

namespace RaceDay___MS.Validation
{
    // References
    // https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation#custom-attributes
    // https://learn.microsoft.com/en-us/aspnet/core/mvc/models/file-uploads#validation
    // https://cheatsheetseries.owasp.org/cheatsheets/File_Upload_Cheat_Sheet.html

    // Validates images before they are sent to Azure Blob Storage.
    // Only common web image formats are accepted and the file must be 5 MB or smaller.
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
    public class ImageFileAttribute : ValidationAttribute
    {
        public const long MaxBytes = 5 * 1024 * 1024;

        public static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };

        public static readonly string[] AllowedContentTypes =
            { "image/jpeg", "image/png", "image/webp", "image/gif" };

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not IFormFile file)
            {
                return ValidationResult.Success;
            }

            if (file.Length == 0)
            {
                return new ValidationResult("The uploaded image is empty.");
            }

            if (file.Length > MaxBytes)
            {
                return new ValidationResult("The image must be 5 MB or smaller.");
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!AllowedExtensions.Contains(extension) ||
                !AllowedContentTypes.Contains(file.ContentType.ToLowerInvariant()))
            {
                return new ValidationResult("Only JPG, PNG, WEBP or GIF images can be uploaded.");
            }

            return ValidationResult.Success;
        }
    }
}
