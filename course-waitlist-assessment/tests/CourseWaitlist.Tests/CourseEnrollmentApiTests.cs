using System.Net;
using System.Net.Http.Json;
using CourseWaitlist.Api;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace CourseWaitlist.Tests;

public sealed class CourseEnrollmentApiTests
{
    [Fact]
    public async Task ApiEndpoints_ExposeSwaggerAndCoverLearnerEnrollmentFlows()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var swaggerResponse = await client.GetAsync("/swagger/v1/swagger.json");
        Assert.Equal(HttpStatusCode.OK, swaggerResponse.StatusCode);

        var emptyId = Guid.Empty;
        var a = Guid.Parse("00000000-0000-0000-0000-000000000001");
        var b = Guid.Parse("00000000-0000-0000-0000-000000000002");
        var c = Guid.Parse("00000000-0000-0000-0000-000000000003");
        var d = Guid.Parse("00000000-0000-0000-0000-000000000004");
        var missing = Guid.Parse("00000000-0000-0000-0000-000000000099");

        Assert.Equal("InvalidLearnerId", (await AddLearner(client, emptyId, true)).Code);
        Assert.Equal("LearnerCreated", (await AddLearner(client, a, true)).Code);
        Assert.Equal("LearnerAlreadyExists", (await AddLearner(client, a, true)).Code);
        Assert.Equal("LearnerCreated", (await AddLearner(client, b, true)).Code);
        Assert.Equal("LearnerCreated", (await AddLearner(client, c, true)).Code);
        Assert.Equal("LearnerCreated", (await AddLearner(client, d, true)).Code);

        Assert.Equal("InvalidLearnerId", (await SetPrerequisite(client, emptyId, false)).Code);
        Assert.Equal("LearnerNotFound", (await SetPrerequisite(client, missing, false)).Code);
        Assert.Equal("PrerequisiteUpdated", (await SetPrerequisite(client, b, false)).Code);
        Assert.Equal("PrerequisiteNotMet", (await Enroll(client, b)).Code);
        Assert.Equal("PrerequisiteUpdated", (await SetPrerequisite(client, b, true)).Code);
        Assert.Equal("LearnerNotFound", (await Enroll(client, missing)).Code);
        Assert.Equal("InvalidLearnerId", (await Enroll(client, emptyId)).Code);

        Assert.Equal("Enrolled", (await Enroll(client, a)).Code);
        Assert.Equal("AlreadyEnrolled", (await Enroll(client, a)).Code);
        Assert.Equal("Enrolled", (await Enroll(client, b)).Code);
        Assert.Equal("Waitlisted", (await Enroll(client, c)).Code);
        Assert.Equal("AlreadyWaitlisted", (await Enroll(client, c)).Code);
        Assert.Equal("Waitlisted", (await Enroll(client, d)).Code);
        Assert.Equal("LearnerAlreadyEnrolled", (await SetPrerequisite(client, a, false)).Code);
        Assert.Equal("PrerequisiteUpdated", (await SetPrerequisite(client, c, false)).Code);

        var stateResponse = await client.GetAsync("/course");
        Assert.Equal(HttpStatusCode.OK, stateResponse.StatusCode);
        var state = await stateResponse.Content.ReadFromJsonAsync<CourseState>();
        Assert.NotNull(state);
        Assert.Equal(2, state.Capacity);
        Assert.Equal(new[] { a, b }, state.EnrolledLearners.OrderBy(id => id));
        Assert.Equal(new[] { c, d }, state.WaitlistedLearners);

        Assert.Equal("InvalidLearnerId", (await Drop(client, emptyId)).Code);
        Assert.Equal("NotEnrolled", (await Drop(client, missing)).Code);
        var promoted = await Drop(client, a);
        Assert.Equal("DroppedAndPromoted", promoted.Code);
        Assert.Equal(d, promoted.PromotedLearnerId);
        Assert.Equal("Dropped", (await Drop(client, b)).Code);
        Assert.Equal("NotEnrolled", (await Drop(client, b)).Code);

        stateResponse = await client.GetAsync("/course");
        state = await stateResponse.Content.ReadFromJsonAsync<CourseState>();
        Assert.NotNull(state);
        Assert.Equal(new[] { d }, state.EnrolledLearners);
        Assert.Empty(state.WaitlistedLearners);
    }

    [Fact]
    public void Constructor_RejectsNonPositiveCapacity()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new CourseEnrollmentService(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CourseEnrollmentService(-1));
    }

    private static async Task<OperationResult> AddLearner(HttpClient client, Guid id, bool hasPrerequisite) =>
        await ReadResult(await client.PostAsJsonAsync("/learners", new CreateLearnerRequest(id, hasPrerequisite)));

    private static async Task<OperationResult> SetPrerequisite(HttpClient client, Guid id, bool hasPrerequisite) =>
        await ReadResult(await client.PutAsJsonAsync($"/learners/{id:D}/prerequisite", new UpdatePrerequisiteRequest(hasPrerequisite)));

    private static async Task<OperationResult> Enroll(HttpClient client, Guid id) =>
        await ReadResult(await client.PostAsync($"/enrollments/{id:D}", content: null));

    private static async Task<OperationResult> Drop(HttpClient client, Guid id) =>
        await ReadResult(await client.DeleteAsync($"/enrollments/{id:D}"));

    private static async Task<OperationResult> ReadResult(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<OperationResult>();
        Assert.NotNull(result);
        return result;
    }
}
