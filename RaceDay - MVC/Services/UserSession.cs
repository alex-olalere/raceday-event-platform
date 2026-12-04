using RaceDay.Mvc.Models.Api;

namespace RaceDay.Mvc.Services
{
    // References
    // https://learn.microsoft.com/en-us/aspnet/core/fundamentals/app-state#session-state
    // https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.sessionextensions

    // Keeps the logged-in user's details (JWT, id, name, role) in the ASP.NET Core session.
    // Every page reads the user's authenticated state and role from here.
    public static class UserSession
    {
        private const string TokenKey = "RaceDay.Token";
        private const string ExpiresKey = "RaceDay.TokenExpiresUtcTicks";
        private const string UserIdKey = "RaceDay.UserId";
        private const string NameKey = "RaceDay.FullName";
        private const string RoleKey = "RaceDay.Role";
        private const string ProfileImageKey = "RaceDay.ProfileImage";

        // Called after a successful login through the API
        public static void SignIn(this ISession session, LoginResponse login)
        {
            session.SetString(TokenKey, login.Token);
            session.SetString(ExpiresKey, login.ExpiresAtUtc.ToUniversalTime().Ticks.ToString());
            session.SetInt32(UserIdKey, login.UserId);
            session.SetString(NameKey, login.FullName);
            session.SetString(RoleKey, login.Role);
        }

        // Keeps the navigation bar in sync after the profile page is saved
        public static void UpdateProfile(this ISession session, string fullName, string? profileImageUrl)
        {
            session.SetString(NameKey, fullName);

            if (string.IsNullOrWhiteSpace(profileImageUrl))
            {
                session.Remove(ProfileImageKey);
            }
            else
            {
                session.SetString(ProfileImageKey, profileImageUrl);
            }
        }

        public static void SignOut(this ISession session) => session.Clear();

        public static string? GetToken(this ISession session) => session.GetString(TokenKey);

        public static int? GetUserId(this ISession session) => session.GetInt32(UserIdKey);

        public static string GetFullName(this ISession session) => session.GetString(NameKey) ?? string.Empty;

        public static string? GetRole(this ISession session) => session.GetString(RoleKey);

        public static string? GetProfileImageUrl(this ISession session) => session.GetString(ProfileImageKey);

        public static bool IsOrganiser(this ISession session) =>
            session.IsLoggedIn() && session.GetRole() == RaceDayValues.Roles.Organiser;

        public static bool IsParticipant(this ISession session) =>
            session.IsLoggedIn() && session.GetRole() == RaceDayValues.Roles.Participant;

        // Logged in = a token is stored and it has not expired yet
        public static bool IsLoggedIn(this ISession session)
        {
            if (string.IsNullOrEmpty(session.GetToken()))
            {
                return false;
            }

            return long.TryParse(session.GetString(ExpiresKey), out var ticks) &&
                   new DateTime(ticks, DateTimeKind.Utc) > DateTime.UtcNow;
        }

        public static string GetInitials(this ISession session)
        {
            var parts = session.GetFullName()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            return parts.Length switch
            {
                0 => "?",
                1 => parts[0][..1].ToUpperInvariant(),
                _ => (parts[0][..1] + parts[^1][..1]).ToUpperInvariant()
            };
        }
    }
}
