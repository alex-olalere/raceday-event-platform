using System.Security.Claims;

namespace RaceDay___MS.Services
{
    public static  class UserDetail
    {
        //Gets the details of the logged in user
        public static int GetUserId(this ClaimsPrincipal user) =>
            int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public static string GetRole(this ClaimsPrincipal user) =>
            user.FindFirstValue(ClaimTypes.Role)!;

    }
}
