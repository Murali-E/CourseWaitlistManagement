# Design Specification

## Scope and service boundary
One in-memory `CourseEnrollmentService` owns one course offering. The HTTP layer is intentionally thin and delegates all state changes to the service. No frontend, catalog, identity provider, payment flow, or database is included.

## API documentation and testing
Swagger is provided through Swashbuckle. Endpoint metadata is exposed through `AddEndpointsApiExplorer` and `AddSwaggerGen`; the interactive UI is available at `/swagger` for local assessment testing. Swagger should be restricted or disabled in production according to deployment policy.

## Data and API
- Learner: `Guid LearnerId` and current prerequisite eligibility.
- Course state: fixed positive capacity, enrolled learner IDs, and ordered waitlist IDs.
- `POST /learners`: create learner and set prerequisite status.
- `PUT /learners/{id}/prerequisite`: update eligibility (used to model eligibility changing while waiting).
- `POST /enrollments/{id}`: enroll or waitlist.
- `DELETE /enrollments/{id}`: drop and promote.
- `GET /course`: inspect current state.

## Invariants
1. Enrolled count never exceeds capacity.
2. A learner cannot be both enrolled and waitlisted.
3. Enrolled and waitlist collections contain no duplicate learner IDs.
4. Only eligible learners can enroll or be promoted.
5. The waitlist preserves arrival order.
6. Invalid, duplicate, or unsuccessful operations do not mutate enrollment state.

## Prerequisite and waitlist policy
Eligibility is checked when a learner requests enrollment and checked again at promotion time. If a queued learner becomes ineligible, that learner is removed and skipped; the service continues to the next queued learner. This avoids blocking an available seat. The eligibility update endpoint exists only to make this state transition explicit and testable.

## Concurrency and persistence
All reads and state transitions are protected by one private lock. This makes enrollment, drop, and promotion atomic within this single process. It is appropriate for the in-memory fallback and the bounded exercise. It does not coordinate multiple API instances or survive process restarts. A production database implementation should use a transaction and appropriate row/queue locking or optimistic concurrency, with a durable ordering key for FIFO.

## Tradeoffs and limitations
- One offering only; capacity is fixed for the service lifetime.
- In-memory state resets on restart.
- The sample API returns operation result objects with HTTP 200 for business outcomes; production APIs may map validation/not-found/conflict outcomes to 400/404/409.
- The lock serializes all operations for this offering. This favors correctness and clarity over throughput.
