using RaceDay___MS.DTOs;
using RaceDay___MS___UnitTests.TestHelpers;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace RaceDay___MS___UnitTests
{
    public class AuthTests : TestBase
    {
        // ---------- Registration ----------

        [Fact]
        public async Task Register_ValidParticipant_Returns201_AndStoresHashedPassword()
        {
            var email = UniqueEmail("participant");

            var response = await RegisterAsync(CreateClient(), "Participant", email);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var body = await response.Content.ReadAsStringAsync();
            Assert.DoesNotContain("password", body, StringComparison.OrdinalIgnoreCase);

            var stored = QueryDb(db => db.Users.Single(u => u.Email == email));
            Assert.Equal("Participant", stored.Role);
            Assert.NotEqual(Password, stored.PasswordHash);
            Assert.StartsWith("PBKDF2-SHA256$", stored.PasswordHash);
        }

        [Fact]
        public async Task Register_ValidOrganizer_Returns201_WithOrganizerRole()
        {
            var response = await RegisterAsync(CreateClient(), "Organizer", UniqueEmail("organizer"));

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            Assert.Equal("Organizer", (await response.Content.ReadFromJsonAsync<UserResponseDto>())!.Role);
        }

        [Fact]
        public async Task Register_DuplicateEmail_Returns409()
        {
            var client = CreateClient();
            var email = UniqueEmail("dup");
            await RegisterAsync(client, "Participant", email);

            var response = await RegisterAsync(client, "Organizer", email);

            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }

        [Fact]
        public async Task Register_InvalidRole_Returns400()
        {
            var response = await RegisterAsync(CreateClient(), "Admin", UniqueEmail("admin"));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Register_MissingRole_Returns400()
        {
            var response = await CreateClient().PostAsync("/api/auth/register", Form(new()
            {
                ["FullName"] = "No Role",
                ["DateOfBirth"] = "1995-05-20",
                ["Email"] = UniqueEmail("norole"),
                ["Password"] = Password,
                ["CellNumber"] = "0821234567"
            }));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Register_WeakPassword_Returns400()
        {
            var response = await RegisterAsync(CreateClient(), "Participant", UniqueEmail("weak"), "short");

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        // ---------- Login ----------

        [Fact]
        public async Task Login_ValidCredentials_Returns200_WithTokenAndRole()
        {
            var client = CreateClient();
            var email = UniqueEmail("login");
            await RegisterAsync(client, "Participant", email);

            var response = await LoginAsync(client, email);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var login = (await response.Content.ReadFromJsonAsync<LoginResponseDto>())!;
            Assert.False(string.IsNullOrWhiteSpace(login.Token));
            Assert.Equal("Participant", login.Role);
        }

        [Fact]
        public async Task Login_WrongPassword_Returns401()
        {
            var client = CreateClient();
            var email = UniqueEmail("wrongpw");
            await RegisterAsync(client, "Participant", email);

            var response = await LoginAsync(client, email, "WrongPassw0rd");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Login_UnknownEmail_Returns401()
        {
            var response = await LoginAsync(CreateClient(), UniqueEmail("ghost"));

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        // ---------- Profile: authenticated vs unauthenticated ----------

        [Fact]
        public async Task GetProfile_WithoutToken_Returns401()
        {
            var response = await CreateClient().GetAsync("/api/users/1");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task GetProfile_WithInvalidToken_Returns401()
        {
            var client = CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "not.a.real.token");

            var response = await client.GetAsync("/api/users/1");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task GetProfile_OwnId_Returns200()
        {
            var client = await CreateParticipantAsync();

            var response = await client.GetAsync($"/api/users/{UserIdOf(client)}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("Participant", (await response.Content.ReadFromJsonAsync<UserResponseDto>())!.Role);
        }

        [Fact]
        public async Task GetProfile_SomeoneElsesId_Returns403()
        {
            var me = await CreateParticipantAsync();
            var other = await CreateParticipantAsync();

            var response = await me.GetAsync($"/api/users/{UserIdOf(other)}");

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task UpdateProfile_OwnId_UpdatesDetails()
        {
            var client = await CreateOrganiserAsync();
            var newEmail = UniqueEmail("updated");

            var response = await client.PutAsync($"/api/users/{UserIdOf(client)}", Form(new()
            {
                ["FullName"] = "Updated Name",
                ["DateOfBirth"] = "1990-01-01",
                ["Email"] = newEmail,
                ["Password"] = "NewPassw0rd",
                ["CellNumber"] = "0839999999"
            }));

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var profile = (await response.Content.ReadFromJsonAsync<UserResponseDto>())!;
            Assert.Equal("Updated Name", profile.FullName);
            Assert.Equal(newEmail, profile.Email);
            Assert.Equal("Organizer", profile.Role);
        }
    }
}