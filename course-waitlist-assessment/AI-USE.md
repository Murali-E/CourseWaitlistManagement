# AI-Assisted Engineering Record

## Activity and disclosure

ChatGPT was used as a development assistant during this assessment. Its assistance
included clarifying the scope, discussing the Minimal API/service design, reviewing
the FIFO workflow, identifying test scenarios, explaining code coverage setup, and
preparing project documentation.

The developer reviewed the generated suggestions, adapted the implementation, and
performed local verification. AI-generated suggestions were treated as proposals,
not as proof that the implementation was correct.

## Development constraints and decisions

- Target framework: .NET 10.
- API style: ASP.NET Core Minimal API.
- State: in-memory, owned by the `CourseEnrollmentService`.
- Waitlist: `LinkedList<Guid>` preserves queue order.
- Enrolled learners: `HashSet<Guid>` prevents duplicate enrollment.
- Learner eligibility: checked during initial enrollment and again during promotion.
- Concurrency: one private lock protects state transitions within this process.
- Persistence: no EF Core or SQL Server dependency was added because database persistence
  was not specified in the assessment.
- API exploration: Swagger UI is enabled for local endpoint testing.

The current implementation uses a service-owned in-memory state model. It does not claim
to implement a separate repository layer. In-memory state is process-local and is lost
when the application restarts; it is not shared between multiple application instances.

## AI suggestions reviewed

The following design and implementation suggestions were considered in the context of
the assessment requirements:

- Keep the HTTP endpoint layer thin and delegate workflow operations to the service.
- Use a linked list for FIFO waitlist ordering.
- Use a hash set for enrolled learner membership checks.
- Recheck prerequisite eligibility at promotion time.
- Make drop and promotion atomic within the single process using a lock.
- Keep persistence in-memory for the stated assessment scope.
- Use automated tests for business rules and Swagger UI for interactive API exploration.

## Verification performed by the developer

The developer reports that local build, automated test, and API workflow verification
has been completed successfully.

The verification commands used are:

```bash
dotnet restore CourseWaitlist.sln
dotnet build CourseWaitlist.sln --configuration Release
dotnet test CourseWaitlist.sln --configuration Release
dotnet run --project src/CourseWaitlist.Api
```

The automated test suite includes coverage for:

- Enrollment when capacity is available.
- Waitlisting when the course is full.
- Duplicate enrollment and duplicate waitlist prevention.
- FIFO promotion after a learner drops.
- Rejection of a learner who does not meet the prerequisite.
- Skipping a waitlisted learner who becomes ineligible before promotion.
- Invalid and repeated drop requests.
- Concurrent enrollment without exceeding capacity or creating duplicate learner records.

The API workflow was also exercised using Swagger UI. The developer should retain the
actual local test output and generated coverage report as supporting evidence if requested
by the assessment reviewer. This document does not assert a specific coverage percentage
because that value depends on the final local coverage configuration and report.

## Code coverage

Coverlet can collect coverage from the test project, and ReportGenerator can produce
an HTML report:

```bash
dotnet test CourseWaitlist.sln --collect:"XPlat Code Coverage"
reportgenerator "-reports:**/TestResults/**/coverage.cobertura.xml" "-targetdir:coveragereport" "-reporttypes:Html"
```

Open `coveragereport/index.html` to inspect the report. If `Program.cs` is excluded from
coverage, record that exclusion when sharing the percentage. Excluding startup/endpoint
registration code from a unit-coverage metric does not remove the need to verify API
behavior through endpoint or integration testing.

## Limitations and production considerations

- State is in-memory and is not durable across restarts.
- State is local to one application process and is not coordinated across instances.
- Swagger UI is enabled for assessment/local testing and should be restricted or disabled
  according to the production environment's security requirements.
- The scorecard is a developer-prepared self-assessment aid, not an official assessment
  provider rubric.

## Related records

- `docs/AI-PROMPTS.md` — representative developer-to-ChatGPT prompts.
- `docs/Course-Registration-Rubric-Score.md` — developer-prepared evidence scorecard.
- `docs/WORK-PLAN-7-8-HOURS.md` — focused work allocation.
- `DESIGN.md` — implemented design and limitations.
