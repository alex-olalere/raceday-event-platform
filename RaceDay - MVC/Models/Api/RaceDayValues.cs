namespace RaceDay.Mvc.Models.Api
{
    // The fixed values the API accepts (matching RaceDayConstant in the API)
    public static class RaceDayValues
    {
        public static class Roles
        {
            // The API stores the organiser role as "Organizer"; the UI shows "Organiser"
            public const string Organiser = "Organizer";
            public const string Participant = "Participant";
        }

        public static readonly string[] EventTypes = { "Run", "Walk", "Cycle" };

        public static readonly string[] CategoryTypes = { "Age", "Distance" };

        public static class EnrolmentStatuses
        {
            public const string Registered = "Registered";
            public const string Completed = "Completed";
            public const string Cancelled = "Cancelled";
        }

        public static readonly string[] Provinces =
        {
            "Eastern Cape", "Free State", "Gauteng", "KwaZulu-Natal", "Limpopo",
            "Mpumalanga", "North West", "Northern Cape", "Western Cape"
        };
    }
}
