# Course Waitlist – AI-Assisted Assessment Evidence Scorecard

**Project:** Course Waitlist Management  
**Target framework:** .NET 10  
**Implementation:** ASP.NET Core Minimal API with an in-memory service  
**Assessment basis:** `ELURU MURALI_AI_Assessment(2).pdf` – *Focused AI-Assisted Engineering Assessment: Course Waitlist*

## Purpose and scoring note

This scorecard maps the submitted implementation and supporting documents to the requirements in the
provided assessment brief. The brief asks the candidate to use the AI-Assisted scorecard and rate evidence
relevant to the task's scope, but it does not provide numeric weights, a points total, or an official rating
scale. Therefore, this document uses qualitative evidence statuses rather than inventing an employer
score out of 40.

This is a candidate-prepared evidence review, not an official employer evaluation or a prediction of the
hiring decision. The assessment brief is the source of the requirements; the implementation and tests
are the evidence being reviewed.

## Status definitions

| Status | Meaning |
|---|---|
| Demonstrated | Direct evidence is present in the implementation, tests, or documentation. |
| Partially demonstrated | Some evidence exists, but a stated deliverable or evidence detail is incomplete. |
| Needs candidate evidence | The candidate reports completing the activity, but supporting output is not included in this repository. |
| Not applicable | The assessment brief does not require this item for the bounded task. |

## A. Acceptance criteria

### 1. Enrollment succeeds when capacity remains and prerequisite is satisfied

**Status: Demonstrated**

Evidence:
- `src/CourseWaitlist.Api/CourseEnrollmentService.cs` checks learner existence and prerequisite eligibility before enrolling.
- Available capacity is checked before adding the learner to `_enrolled`.
- `tests/CourseWaitlist.Tests/CourseEnrollmentServiceTests.cs`, `Enroll_UsesAvailableCapacity`, verifies successful enrollment and membership in the enrolled collection.

### 2. Eligible learners join the waitlist once when the course is full; duplicates are prevented

**Status: Demonstrated**

Evidence:
- `Enroll` adds an eligible learner to `_waitlist` only when `_enrolled.Count` has reached capacity.
- The service checks both `_enrolled` and `_waitlist` before accepting another enrollment request.
- `Enroll_AddsEligibleLearnerToWaitlistWhenFull` and `DuplicateEnrollment_DoesNotCreateDuplicateRecords` cover these cases.

### 3. Dropping an enrolled learner promotes the earliest eligible waitlisted learner

**Status: Demonstrated**

Evidence:
- `Drop` removes the enrolled learner and calls `PromoteNextEligible` while holding the same lock.
- `LinkedList<Guid>` and `RemoveFirst` preserve FIFO order.
- `Drop_PromotesEarliestEligibleWaitlistedLearner` verifies promotion order and the resulting state.

### 4. Ineligible learners are not enrolled or promoted; the stated skip policy is consistent

**Status: Demonstrated**

Documented policy:
- Eligibility is checked at initial enrollment and checked again when promotion is attempted.
- A waitlisted learner who has become ineligible is removed from the queue and skipped; the service continues to the next learner.

Evidence:
- Policy is documented in `DESIGN.md`.
- `IneligibleLearner_IsNotEnrolled` verifies initial prerequisite rejection.
- `Promotion_SkipsLearnerWhoBecameIneligible` verifies skip-and-continue behavior.

### 5. Invalid requests and duplicate drops return clear results without corrupting state

**Status: Demonstrated, with an API-level improvement noted**

Evidence:
- The service returns explicit result codes such as `InvalidLearnerId`, `LearnerNotFound`, `AlreadyEnrolled`, `AlreadyWaitlisted`, and `NotEnrolled`.
- `InvalidAndRepeatedDrops_DoNotChangeState` checks invalid and repeated drop behavior and resulting collections.
- The API currently wraps operation results in `Results.Ok`, so business failures are represented in the response body with HTTP 200. The design document correctly records this as a limitation. Mapping failures to HTTP 400/404/409 would improve REST semantics, but the service-level result and state-protection behavior are implemented.

### 6. Focused tests cover required scenarios and concurrency where practical

**Status: Demonstrated**

Evidence in `tests/CourseWaitlist.Tests/CourseEnrollmentServiceTests.cs`:
- Available-capacity enrollment.
- Full-capacity waitlisting.
- Duplicate enrollment and duplicate waitlist prevention.
- FIFO promotion.
- Prerequisite failure.
- Promotion-time eligibility change and skipping.
- Invalid and repeated drops without state corruption.
- Concurrent enrollment test that asserts capacity is not exceeded and learner IDs are not duplicated across enrolled and waitlisted collections.

The concurrency test is appropriate to the in-memory, single-process locking design. It does not prove coordination across multiple API instances; that is outside the current in-memory scope and is documented as a limitation.

### 7. AI is used for an engineering activity and its contribution is recorded and independently verified

**Status: Partially demonstrated – documentation needs one final evidence pass**

Evidence present:
- `docs/AI-PROMPTS.md` records engineering prompts covering scope, acceptance criteria, design, FIFO behavior, test planning, concurrency, code review, Swagger, and final review.
- `AI-USE.md` describes the areas where ChatGPT assisted and records implementation decisions and developer-reported verification.
- The developer reports reviewing the suggestions, running the build and tests, and exercising the API.

Gap against the assessment brief:
- `AI-PROMPTS.md` explicitly describes the prompts as representative/reconstructed examples, not a verbatim record.
- The AI-use record does not yet provide a prompt-by-prompt entry with a relevant AI response excerpt or summary, whether the suggestion was accepted/edited/rejected, the files or decisions affected, and the verification evidence for that change.

Before submission, add a concise, truthful table to the AI-use record with those fields for the material AI-assisted activities. Do not claim verbatim prompts if they were reconstructed, and do not invent AI response excerpts or verification output.

## B. Required deliverables

| Assessment deliverable | Evidence in project | Status |
|---|---|---|
| Runnable implementation for the scoped feature | `src/CourseWaitlist.Api/`, solution file, Minimal API endpoints and service | Demonstrated in source; candidate reports local run completed |
| Focused automated tests | `tests/CourseWaitlist.Tests/` with eight focused test methods, including concurrency | Demonstrated in source; candidate reports tests executed |
| Design specification | `DESIGN.md` describes service boundary, API/data model, invariants, eligibility policy, concurrency, persistence and trade-offs | Demonstrated |
| AI prompt and use record, including response summaries, decisions and verification evidence | `AI-USE.md` and `docs/AI-PROMPTS.md` | Partially demonstrated; see criterion 7 |
| Setup and run instructions, including test commands | `README.md` includes restore, build, test, run and Swagger instructions | Demonstrated |
| Limitations and follow-up risks | `DESIGN.md`, `README.md`, and `AI-USE.md` document in-memory lifetime, single-process locking and API response semantics | Demonstrated |

## C. Scope and candidate expectations

| Expectation from the assessment brief | Project evidence | Status |
|---|---|---|
| Implement only one course offering's enrollment, drop and waitlist-promotion slice | One `CourseEnrollmentService`; no catalog, frontend, payments or identity integration | Demonstrated |
| Use an in-memory fallback when no required starter persistence is specified | In-memory dictionaries, hash set and linked list; no database added | Demonstrated |
| State prerequisite and waitlist assumptions | `DESIGN.md` explains initial and promotion-time eligibility and skip policy | Demonstrated |
| Avoid a configurable policy engine and unrelated platform features | A single fixed eligibility/skip policy is implemented | Demonstrated |
| Understand and independently review AI suggestions | Developer reports review and verification; prompt-by-prompt decision evidence still needs completion | Partially demonstrated |
| Submit implementation and listed deliverables together | Source, tests and documents are present in the project archive | Partially demonstrated until AI-use evidence is completed and final repository contents are checked |

## D. Verification record

The developer reports that local restore, Release build, automated tests, and API/Swagger workflow checks have been completed.

Commands documented for repeatable verification:

```bash
dotnet restore CourseWaitlist.sln
dotnet build CourseWaitlist.sln --configuration Release
dotnet test CourseWaitlist.sln --configuration Release
dotnet run --project src/CourseWaitlist.Api
```

**Candidate-reported outcome:** Restore/build/tests and API workflow were tested successfully.

**Evidence not embedded in this scorecard:** Exact .NET SDK version, terminal output, test count/pass count, and the final line/branch coverage percentages. Add the actual values or attach the CI run/test output if the reviewer requests reproducible evidence. Do not estimate or invent them.

## E. Known limitations and proportionate follow-up

1. **In-memory state:** State is lost on application restart and is not shared across instances. This is consistent with the assessment's permitted fallback when no persistence is required.
2. **Single-process synchronization:** A private lock protects operations in this process. It is not distributed locking or database transaction isolation.
3. **HTTP status mapping:** The Minimal API currently returns HTTP 200 for operation-result failures. Explicit 400/404/409 mappings would improve API semantics.
4. **AI-use evidence:** Complete the prompt-by-prompt accepted/edited/rejected and verification record before submission.
5. **Repository Pattern:** The implementation deliberately uses a service-owned in-memory state model; it does not contain a separate repository abstraction. The supplied assessment does not require Repository Pattern.

## Overall evidence assessment

The core functional acceptance criteria (1–6) have direct implementation and test evidence. The design, setup instructions, and limitations are documented. The principal submission gap against the supplied assessment is criterion 7: the AI prompt/use record needs clearer per-activity response summaries, accept/edit/reject decisions, affected files or decisions, and verification evidence.

**Recommended action before submission:** Complete that AI-use evidence table, then ensure the final GitHub repository contains the same tested source, tests, and updated documents. This scorecard does not assign an official numeric score or guarantee an assessment outcome.
