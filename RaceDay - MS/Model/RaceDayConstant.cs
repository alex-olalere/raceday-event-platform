namespace RaceDay___MS.Model
{
    // References
    // Own Part 1 ERD (RaceDay)
    // https://learn.microsoft.com/en-us/ef/core/modeling/
    public class RaceDayConstant
    {
        //The 2 roles are stored as text
        public static class Roles
        {
            public const string Organizer = "Organizer";
            public const string All = Organizer + "," + Participant;
            public const string Participant = "Participant";
        }
        //All eventTypes values
        public static class EventTypes
        {
            public const string Run = "Run";
            public const string Walk = "Walk";
            public const string Cycle = "Cycle";
        }
        //All categories an Event can be defined by
        public static class CategoryTypes
        {
            public const string Age = "Age";
            public const string Distance = "Distance";
        }
        //Enrollment status values
        public static class EnrollmentStatuses
        {
            public const string Registered = "Registered";
            public const string Cancelled = "Cancelled";
            public const string Completed = "Completed";
        }


    }
}
