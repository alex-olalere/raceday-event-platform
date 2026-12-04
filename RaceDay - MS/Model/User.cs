using Microsoft.AspNetCore.Authorization.Infrastructure;
using static RaceDay___MS.Model.RaceDayConstant;

namespace RaceDay___MS.Model
{
    // References
    // Own Part 1 ERD (RaceDay)
    // https://learn.microsoft.com/en-us/ef/core/modeling/
    public class User
    {
        //User Attribute based on my ERD in part 1
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = Roles.Participant;
        public DateTime? DateOfBirth { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string? CellNumber { get; set; }
        public string? Profile_Pic { get; set; }

        //Create the relationships between all entities related to User entity
        public ICollection<Event> Events { get; set; } = new List<Event>();
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    }
}
