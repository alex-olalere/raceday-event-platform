namespace RaceDay.Mvc.Models.Api
{
    // These classes mirror the JSON returned by the RaceDay Part 2 API.
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAtUtc { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
