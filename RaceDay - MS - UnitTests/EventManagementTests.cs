using RaceDay___MS.DTOs;
using RaceDay___MS___UnitTests.TestHelpers;
using System.Net;
using System.Net.Http.Json;

namespace RaceDay___MS___UnitTests
{
    // Organizers can manage events and categories
    public class EventManagementTests : TestBase
    {
        [Fact]
        public async Task CreateEvent_AsOrganizer_Returns201()
        {
            var organizer = await CreateOrganiserAsync();
            var locationId = await CreateLocationAsync(organizer);

            var response = await organizer.PostAsync("/api/events", EventForm(locationId, "Durban Beachfront 10km"));

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            var ev = (await response.Content.ReadFromJsonAsync<EventResponseDto>())!;
            Assert.Equal("Durban Beachfront 10km", ev.Name);
            Assert.Equal("Run", ev.EventType);
        }

        [Fact]
        public async Task CreateEvent_WithoutToken_Returns401()
        {
            var response = await CreateClient().PostAsync("/api/events", EventForm(1));

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task CreateEvent_PastDate_Returns400()
        {
            var organizer = await CreateOrganiserAsync();
            var locationId = await CreateLocationAsync(organizer);

            var response = await organizer.PostAsync("/api/events", EventForm(locationId, daysFromNow: -1));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task CreateEvent_InvalidEventType_Returns400()
        {
            var organizer = await CreateOrganiserAsync();
            var locationId = await CreateLocationAsync(organizer);

            var response = await organizer.PostAsync("/api/events", EventForm(locationId, eventType: "Swim"));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task GetEvents_AsParticipant_Returns200()
        {
            var organizer = await CreateOrganiserAsync();
            var participant = await CreateParticipantAsync();
            var ev = await CreateEventAsync(organizer, "Listing Run");

            var response = await participant.GetAsync("/api/events");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var events = (await response.Content.ReadFromJsonAsync<List<EventResponseDto>>())!;
            Assert.Contains(events, e => e.EventId == ev.EventId);
        }

        [Fact]
        public async Task GetEvent_ById_Returns200()
        {
            var organizer = await CreateOrganiserAsync();
            var ev = await CreateEventAsync(organizer, "Detail Run");

            var response = await organizer.GetAsync($"/api/events/{ev.EventId}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("Detail Run", (await response.Content.ReadFromJsonAsync<EventResponseDto>())!.Name);
        }

        [Fact]
        public async Task UpdateEvent_AsOwner_Returns200()
        {
            var organizer = await CreateOrganiserAsync();
            var ev = await CreateEventAsync(organizer);

            var response = await organizer.PutAsync($"/api/events/{ev.EventId}", EventForm(ev.LocationId, "Renamed Event"));

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("Renamed Event", (await response.Content.ReadFromJsonAsync<EventResponseDto>())!.Name);
        }

        [Fact]
        public async Task UpdateEvent_AsDifferentOrganizer_Returns403()
        {
            var owner = await CreateOrganiserAsync();
            var other = await CreateOrganiserAsync();
            var ev = await CreateEventAsync(owner);

            var response = await other.PutAsync($"/api/events/{ev.EventId}", EventForm(ev.LocationId, "Hijacked"));

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task DeleteEvent_AsOwner_Returns204_AndEventIsGone()
        {
            var organizer = await CreateOrganiserAsync();
            var ev = await CreateEventAsync(organizer);

            var delete = await organizer.DeleteAsync($"/api/events/{ev.EventId}");
            var get = await organizer.GetAsync($"/api/events/{ev.EventId}");

            Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
        }

        [Fact]
        public async Task AddCategory_AsOwner_Returns201()
        {
            var organizer = await CreateOrganiserAsync();
            var ev = await CreateEventAsync(organizer);

            var response = await organizer.PostAsJsonAsync(
                $"/api/events/{ev.EventId}/categories", new { categoryType = "Age", categoryName = "Under 20" });

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task AddCategory_MixingAgeAndDistance_Returns400()
        {
            var organizer = await CreateOrganiserAsync();
            var ev = await CreateEventAsync(organizer);
            await CreateCategoryAsync(organizer, ev.EventId, "Distance", "10km");

            var response = await organizer.PostAsJsonAsync(
                $"/api/events/{ev.EventId}/categories", new { categoryType = "Age", categoryName = "Senior" });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task UpdateCategory_AsOwner_Returns200()
        {
            var organizer = await CreateOrganiserAsync();
            var ev = await CreateEventAsync(organizer);
            var category = await CreateCategoryAsync(organizer, ev.EventId, "Distance", "10km");

            var response = await organizer.PutAsJsonAsync(
                $"/api/categories/{category.CategoryId}", new { categoryType = "Distance", categoryName = "21km" });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("21km", (await response.Content.ReadFromJsonAsync<CategoryResponseDto>())!.CategoryName);
        }

        [Fact]
        public async Task DeleteCategory_AsOwner_Returns204()
        {
            var organizer = await CreateOrganiserAsync();
            var ev = await CreateEventAsync(organizer);
            var category = await CreateCategoryAsync(organizer, ev.EventId);

            var response = await organizer.DeleteAsync($"/api/categories/{category.CategoryId}");

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }
    }
}