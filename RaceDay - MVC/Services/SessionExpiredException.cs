namespace RaceDay.Mvc.Services
{
    // Thrown when the API rejects the stored JWT (401). A global filter catches it,
    // clears the session and sends the user back to the login page.
    public class SessionExpiredException : Exception
    {
        public SessionExpiredException()
            : base("Your session has expired. Please log in again.")
        {
        }
    }
}
