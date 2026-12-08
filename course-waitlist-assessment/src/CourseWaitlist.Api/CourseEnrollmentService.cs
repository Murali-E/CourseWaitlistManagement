namespace CourseWaitlist.Api;

public sealed record OperationResult(
    bool Success,
    string Code,
    string Message,
    Guid? PromotedLearnerId = null);

public sealed record CourseState(
    int Capacity,
    IReadOnlyList<Guid> EnrolledLearners,
    IReadOnlyList<Guid> WaitlistedLearners);

public sealed class CourseEnrollmentService
{
    private readonly object _gate = new();
    private readonly int _capacity;
    private readonly Dictionary<Guid, bool> _learners = new();
    private readonly HashSet<Guid> _enrolled = new();
    private readonly LinkedList<Guid> _waitlist = new();

    public CourseEnrollmentService(int capacity)
    {
        if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
        _capacity = capacity;
    }

    public OperationResult AddLearner(Guid learnerId, bool hasPrerequisite)
    {
        if (learnerId == Guid.Empty)
            return Fail("InvalidLearnerId", "Learner ID is required.");

        lock (_gate)
        {
            if (!_learners.TryAdd(learnerId, hasPrerequisite))
                return Fail("LearnerAlreadyExists", "Learner already exists.");

            return Ok("LearnerCreated", "Learner created.");
        }
    }

    public OperationResult SetPrerequisite(Guid learnerId, bool hasPrerequisite)
    {
        if (learnerId == Guid.Empty)
            return Fail("InvalidLearnerId", "Learner ID is required.");

        lock (_gate)
        {
            if (!_learners.ContainsKey(learnerId))
                return Fail("LearnerNotFound", "Learner does not exist.");

            if (_enrolled.Contains(learnerId))
                return Fail("LearnerAlreadyEnrolled", "Cannot change prerequisite status while enrolled.");

            _learners[learnerId] = hasPrerequisite;
            return Ok("PrerequisiteUpdated", "Prerequisite status updated.");
        }
    }

    public OperationResult Enroll(Guid learnerId)
    {
        if (learnerId == Guid.Empty)
            return Fail("InvalidLearnerId", "Learner ID is required.");

        lock (_gate)
        {
            if (!_learners.TryGetValue(learnerId, out var eligible))
                return Fail("LearnerNotFound", "Learner does not exist.");

            if (_enrolled.Contains(learnerId))
                return Fail("AlreadyEnrolled", "Learner is already enrolled.");

            if (_waitlist.Contains(learnerId))
                return Fail("AlreadyWaitlisted", "Learner is already waitlisted.");

            if (!eligible)
                return Fail("PrerequisiteNotMet", "Learner does not meet the prerequisite.");

            if (_enrolled.Count < _capacity)
            {
                _enrolled.Add(learnerId);
                return Ok("Enrolled", "Enrollment successful.");
            }

            _waitlist.AddLast(learnerId);
            return Ok("Waitlisted", "Course is full; learner added to waitlist.");
        }
    }

    public OperationResult Drop(Guid learnerId)
    {
        if (learnerId == Guid.Empty)
            return Fail("InvalidLearnerId", "Learner ID is required.");

        lock (_gate)
        {
            if (!_enrolled.Remove(learnerId))
                return Fail("NotEnrolled", "Learner is not currently enrolled.");

            var promoted = PromoteNextEligible();
            return promoted is null
                ? Ok("Dropped", "Enrollment dropped; no eligible learner to promote.")
                : Ok("DroppedAndPromoted", "Enrollment dropped and next eligible learner promoted.", promoted);
        }
    }

    public CourseState GetState()
    {
        lock (_gate)
        {
            return new CourseState(
                _capacity,
                _enrolled.ToArray(),
                _waitlist.ToArray());
        }
    }

    private Guid? PromoteNextEligible()
    {
        while (_enrolled.Count < _capacity && _waitlist.First is not null)
        {
            var learnerId = _waitlist.First.Value;
            _waitlist.RemoveFirst();

            // Eligibility is checked again at promotion time.
            if (!_learners.TryGetValue(learnerId, out var eligible) || !eligible)
                continue;

            _enrolled.Add(learnerId);
            return learnerId;
        }

        return null;
    }

    private static OperationResult Ok(string code, string message, Guid? promoted = null) =>
        new(true, code, message, promoted);

    private static OperationResult Fail(string code, string message) =>
        new(false, code, message);
}
