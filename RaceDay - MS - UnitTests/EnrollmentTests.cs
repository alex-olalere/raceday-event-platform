using RaceDay___MS.DTOs;
using RaceDay___MS___UnitTests.TestHelpers;
using System.Net;
using System.Net.Http.Json;

namespace RaceDay___MS___UnitTests
{
    // Participants can enrol and the Participant-Event-Category link is recorded correctly
    public class EnrollmentTests : TestBase
    {
        [Fact]
        public async Task Enrol_AsParticipant_Returns201_AndRecordsParticipantEventAndCategory()
        {
            var organizer = await CreateOrganiserAsync();
            var participant = await CreateParticipantAsync();
            var ev = await CreateEventAsync(organizer);
            var category = await CreateCategoryAsync(organizer, ev.EventId, "Distance", "10km");

            var response = await participant.PostAsJsonAsync(
                $"/api/events/{ev.EventId}/enrollments", new { categoryId = category.CategoryId });

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            var enrollment = (await response.Content.ReadFromJsonAsync<EnrollmentResponseDto>())!;

            var stored = QueryDb(db => db.Enrollments.Single(e => e.EnrollmentId == enrollment.EnrollmentId));
            Assert.Equal(UserIdOf(participant), stored.UserId);
            Assert.Equal(ev.EventId, stored.EventId);
            Assert.Equal(category.CategoryId, stored.CategoryId);
            Assert.Equal("Registered", stored.Status);
        }

        [Fact]
        public async Task Enrol_Twice_Returns409()
        {
            var organizer = await CreateOrganiserAsync();
            var participant = await CreateParticipantAsync();
            var ev = await CreateEventAsync(organizer);
            var category = await CreateCategoryAsync(organizer, ev.EventId);
            await EnrolAsync(participant, ev.EventId, category.CategoryId);

            var response = await participant.PostAsJsonAsync(
                $"/api/events/{ev.EventId}/enrollments", new { categoryId = category.CategoryId });

            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }

        [Fact]
        public async Task Enrol_WithCategoryFromAnotherEvent_Returns404()
        {
            var organizer = await CreateOrganiserAsync();
            var participant = await CreateParticipantAsync();
            var eventA = await CreateEventAsync(organizer, "Event A");
            var eventB = await CreateEventAsync(organizer, "Event B");
            var categoryOfB = await CreateCategoryAsync(organizer, eventB.EventId);

            var response = await participant.PostAsJsonAsync(
                $"/api/events/{eventA.EventId}/enrollments", new { categoryId = categoryOfB.CategoryId });

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task Enrol_InMissingEvent_Returns404()
        {
            var participant = await CreateParticipantAsync();

            var response = await participant.PostAsJsonAsync("/api/events/9999/enrollments", new { categoryId = 1 });

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task Participant_ViewsOwnEnrollments()
        {
            var organizer = await CreateOrganiserAsync();
            var participant = await CreateParticipantAsync();
            var ev = await CreateEventAsync(organizer);
            var category = await CreateCategoryAsync(organizer, ev.EventId);
            await EnrolAsync(participant, ev.EventId, category.CategoryId);

            var enrollments = (await participant.GetFromJsonAsync<List<EnrollmentResponseDto>>(
                $"/api/users/{UserIdOf(participant)}/enrollments"))!;

            var single = Assert.Single(enrollments);
            Assert.Equal(ev.EventId, single.EventId);
            Assert.Equal(category.CategoryName, single.CategoryName);
        }

        [Fact]
        public async Task Participant_CannotViewSomeoneElsesEnrollments_Returns403()
        {
            var me = await CreateParticipantAsync();
            var other = await CreateParticipantAsync();

            var response = await me.GetAsync($"/api/users/{UserIdOf(other)}/enrollments");

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task Organizer_ViewsAllEnrollmentsForOwnEvent()
        {
            var organizer = await CreateOrganiserAsync();
            var p1 = await CreateParticipantAsync();
            var p2 = await CreateParticipantAsync();
            var ev = await CreateEventAsync(organizer);
            var category = await CreateCategoryAsync(organizer, ev.EventId);
            await EnrolAsync(p1, ev.EventId, category.CategoryId);
            await EnrolAsync(p2, ev.EventId, category.CategoryId);

            var response = await organizer.GetAsync($"/api/events/{ev.EventId}/enrollments");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(2, (await response.Content.ReadFromJsonAsync<List<EnrollmentResponseDto>>())!.Count);
        }

        [Fact]
        public async Task Organizer_UpdatesEnrollmentStatus_Returns200()
        {
            var organizer = await CreateOrganiserAsync();
            var participant = await CreateParticipantAsync();
            var ev = await CreateEventAsync(organizer);
            var category = await CreateCategoryAsync(organizer, ev.EventId);
            var enrollment = await EnrolAsync(participant, ev.EventId, category.CategoryId);

            var response = await organizer.PutAsJsonAsync(
                $"/api/enrollments/{enrollment.EnrollmentId}/status", new { status = "Cancelled" });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("Cancelled", (await response.Content.ReadFromJsonAsync<EnrollmentResponseDto>())!.Status);
        }

        [Fact]
        public async Task Organizer_CapturesResult_AndParticipantSeesIt()
        {
            var organizer = await CreateOrganiserAsync();
            var participant = await CreateParticipantAsync();
            var ev = await CreateEventAsync(organizer);
            var category = await CreateCategoryAsync(organizer, ev.EventId);
            var enrollment = await EnrolAsync(participant, ev.EventId, category.CategoryId);
            MoveEventIntoPast(ev.EventId);

            var capture = await organizer.PostAsJsonAsync(
                $"/api/enrollments/{enrollment.EnrollmentId}/results", new { finishingTime = "00:45:30", position = 1 });
            var results = (await participant.GetFromJsonAsync<List<ResultResponseDto>>(
                $"/api/users/{UserIdOf(participant)}/results"))!;

            Assert.Equal(HttpStatusCode.Created, capture.StatusCode);
            var result = Assert.Single(results);
            Assert.Equal("00:45:30", result.FinishingTime);
            Assert.Equal(1, result.Position);
        }
    }
}