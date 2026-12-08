using CourseWaitlist.Api;
using Xunit;

namespace CourseWaitlist.Tests;

public sealed class CourseEnrollmentServiceTests
{
    private static readonly Guid A = Guid.Parse("00000000-0000-0000-0000-000000000001");
    private static readonly Guid B = Guid.Parse("00000000-0000-0000-0000-000000000002");
    private static readonly Guid C = Guid.Parse("00000000-0000-0000-0000-000000000003");
    private static readonly Guid D = Guid.Parse("00000000-0000-0000-0000-000000000004");

    private static CourseEnrollmentService Create(int capacity = 2)
    {
        var service = new CourseEnrollmentService(capacity);
        service.AddLearner(A, true);
        service.AddLearner(B, true);
        service.AddLearner(C, true);
        service.AddLearner(D, true);
        return service;
    }

    [Fact]
    public void Enroll_UsesAvailableCapacity()
    {
        var service = Create(2);

        var result = service.Enroll(A);

        Assert.Equal("Enrolled", result.Code);
        Assert.Contains(A, service.GetState().EnrolledLearners);
    }

    [Fact]
    public void Enroll_AddsEligibleLearnerToWaitlistWhenFull()
    {
        var service = Create(1);
        service.Enroll(A);

        var result = service.Enroll(B);

        Assert.Equal("Waitlisted", result.Code);
        Assert.Equal(new[] { B }, service.GetState().WaitlistedLearners);
    }

    [Fact]
    public void DuplicateEnrollment_DoesNotCreateDuplicateRecords()
    {
        var service = Create(1);
        service.Enroll(A);
        service.Enroll(B);

        Assert.Equal("AlreadyEnrolled", service.Enroll(A).Code);
        Assert.Equal("AlreadyWaitlisted", service.Enroll(B).Code);
        Assert.Single(service.GetState().EnrolledLearners);
        Assert.Single(service.GetState().WaitlistedLearners);
    }

    [Fact]
    public void Drop_PromotesEarliestEligibleWaitlistedLearner()
    {
        var service = Create(1);
        service.Enroll(A);
        service.Enroll(B);
        service.Enroll(C);

        var result = service.Drop(A);

        Assert.Equal("DroppedAndPromoted", result.Code);
        Assert.Equal(B, result.PromotedLearnerId);
        Assert.Equal(new[] { B }, service.GetState().EnrolledLearners);
        Assert.Equal(new[] { C }, service.GetState().WaitlistedLearners);
    }

    [Fact]
    public void IneligibleLearner_IsNotEnrolled()
    {
        var service = Create();
        service.SetPrerequisite(D, false);

        Assert.Equal("PrerequisiteNotMet", service.Enroll(D).Code);
        Assert.DoesNotContain(D, service.GetState().EnrolledLearners);
    }

    [Fact]
    public void Promotion_SkipsLearnerWhoBecameIneligible()
    {
        var service = Create(1);
        service.Enroll(A);
        service.Enroll(B);
        service.Enroll(C);
        service.SetPrerequisite(B, false);

        var result = service.Drop(A);

        Assert.Equal(C, result.PromotedLearnerId);
        Assert.Equal(new[] { C }, service.GetState().EnrolledLearners);
        Assert.Empty(service.GetState().WaitlistedLearners);
    }

    [Fact]
    public void InvalidAndRepeatedDrops_DoNotChangeState()
    {
        var service = Create();
        service.Enroll(A);
        var before = service.GetState();

        Assert.Equal("InvalidLearnerId", service.Drop(Guid.Empty).Code);
        Assert.Equal("NotEnrolled", service.Drop(B).Code);
        Assert.Equal("Dropped", service.Drop(A).Code);
        Assert.Equal("NotEnrolled", service.Drop(A).Code);

        var after = service.GetState();
        Assert.Equal(before.Capacity, after.Capacity);
        Assert.Equal(new[] { A }, before.EnrolledLearners);
        Assert.Empty(after.EnrolledLearners);
        Assert.Empty(after.WaitlistedLearners);
    }

    [Fact]
    public async Task ConcurrentEnrollments_NeverExceedCapacityOrDuplicateLearners()
    {
        const int capacity = 5;
        var service = new CourseEnrollmentService(capacity);
        var ids = Enumerable.Range(1, 30).Select(i => Guid.Parse(
            $"00000000-0000-0000-0000-{i.ToString().PadLeft(12, '0')}")).ToArray();

        foreach (var id in ids) service.AddLearner(id, true);

        await Task.WhenAll(ids.Select(id => Task.Run(() => service.Enroll(id))));

        var state = service.GetState();
        Assert.Equal(capacity, state.EnrolledLearners.Count);
        Assert.Equal(ids.Length - capacity, state.WaitlistedLearners.Count);
        Assert.Equal(ids.Length, state.EnrolledLearners.Concat(state.WaitlistedLearners).Distinct().Count());
    }
}
