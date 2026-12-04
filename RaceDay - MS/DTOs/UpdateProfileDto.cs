using RaceDay___MS.Validation;
using System.ComponentModel.DataAnnotations;

namespace RaceDay___MS.DTOs
{
    public class UpdateProfileDto
    {

        [Required, StringLength(100, MinimumLength = 2)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public DateTime? DateOfBirth { get; set; }

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; } = string.Empty;

        // Part 3: optional - leave empty to keep the current password
        [StringLength(100, MinimumLength = 8)]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).+$",
            ErrorMessage = "Password must contain at least one letter and one number.")]
        public string? Password { get; set; }

        [Required, Phone, StringLength(20)]
        public string CellNumber { get; set; } = string.Empty;

        [ImageFile]
        public IFormFile? ProfilePic { get; set; }
    }
}
