using RaceDay___MS.Model;

namespace RaceDay___MS.DTOs
{
    public class UserResponseDto
    {
        public int UserId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? CellNumber { get; set; }

        public DateTime? DateOfBirth { get; set; }

        /// <summary>Blob Storage URL of the profile picture (null if none uploaded).</summary>
        public string? ProfileImageUrl { get; set; }

        public static UserResponseDto FromEntity(User user) => new()
        {
            UserId = user.UserId,
            FullName = user.FullName,
            Role = user.Role,
            Email = user.Email,
            CellNumber = user.CellNumber,
            DateOfBirth = user.DateOfBirth,
            ProfileImageUrl = user.Profile_Pic
        };
    }

}

