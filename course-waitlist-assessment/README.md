# Course Waitlist Assessment

A focused .NET 10 Minimal API implementation for one course offering: learner creation,
enrollment, dropping, prerequisite validation, and FIFO waitlist promotion.

## Technology and scope

- .NET 10
- ASP.NET Core Minimal API
- In-memory state (no database requirement was specified)
- xUnit tests
- A single-process lock protects state transitions
- Swagger UI for interactive API exploration

This assessment intentionally avoids EF Core and SQL Server because persistent database
storage was not specified. In-memory state is reset when the application restarts and is
not shared across multiple application instances.

## Requirements

- .NET 10 SDK
- Git

## Restore, build, and test

Run these commands from the directory containing `CourseWaitlist.sln`:

```bash
dotnet restore CourseWaitlist.sln
dotnet build CourseWaitlist.sln --configuration Release
dotnet test CourseWaitlist.sln --configuration Release
```

The developer has completed local build and test verification and exercised the API
workflow. The test suite covers available-capacity enrollment, waitlisting, duplicate
prevention, FIFO promotion, prerequisite validation, promotion-time eligibility,
invalid/repeated drops, and concurrent enrollment.

## Run the API

```bash
dotnet run --project src/CourseWaitlist.Api
```

The API listens on the URL printed by ASP.NET Core. Open `/swagger` on that same base URL
(for example, `http://localhost:5000/swagger`).

## Test with Swagger UI

1. Start the API with `dotnet run --project src/CourseWaitlist.Api`.
2. Open `/swagger` on the API base URL printed in the terminal.
3. Expand an endpoint, select **Try it out**, provide the request values, and select **Execute**.
4. Create learners first, enroll them until capacity is reached, enroll another learner to create a waitlist entry, then drop an enrolled learner to observe FIFO promotion.

Swagger is enabled in this assessment for local testing. Restrict or disable the Swagger UI
in production deployments.

## Quick API walkthrough

Use unique GUIDs. With the default capacity of 2, the first two eligible learners enroll
and the third joins the waitlist.

```bash
# Create learners
curl -X POST http://localhost:5000/learners -H "Content-Type: application/json" -d '{"learnerId":"00000000-0000-0000-0000-000000000001","hasPrerequisite":true}'
curl -X POST http://localhost:5000/learners -H "Content-Type: application/json" -d '{"learnerId":"00000000-0000-0000-0000-000000000002","hasPrerequisite":true}'
curl -X POST http://localhost:5000/learners -H "Content-Type: application/json" -d '{"learnerId":"00000000-0000-0000-0000-000000000003","hasPrerequisite":true}'

# First two enroll; third is waitlisted
curl -X POST http://localhost:5000/enrollments/00000000-0000-0000-0000-000000000001
curl -X POST http://localhost:5000/enrollments/00000000-0000-0000-0000-000000000002
curl -X POST http://localhost:5000/enrollments/00000000-0000-0000-0000-000000000003

# Drop learner 1; learner 3 is promoted
curl -X DELETE http://localhost:5000/enrollments/00000000-0000-0000-0000-000000000001

# Inspect current state
curl http://localhost:5000/course
```

## Configure capacity

Default capacity is 2. Override it with an environment variable:

```bash
Course__Capacity=10 dotnet run --project src/CourseWaitlist.Api
```

## Code coverage (optional)

Code coverage can be collected in Visual Studio Community using Coverlet and ReportGenerator.
Coverlet is installed in the test project; ReportGenerator is installed as a global .NET tool.

```bash
dotnet test CourseWaitlist.sln --collect:"XPlat Code Coverage"
reportgenerator "-reports:**/TestResults/**/coverage.cobertura.xml" "-targetdir:coveragereport" "-reporttypes:Html"
```

Open `coveragereport/index.html` to review line, branch, class, and method coverage.
If `Program.cs` is excluded in the test project's Coverlet configuration, the reported
percentage represents the remaining instrumented source files; API startup and endpoint
behavior should still be exercised through API/integration tests.

## Design and AI-assisted development records

- [Design specification](DESIGN.md)
- [AI usage and verification record](AI-USE.md)
- [Developer-to-ChatGPT prompt history](docs/AI-PROMPTS.md)
- [AI-assisted scorecard](docs/Course-Registration-Rubric-Score.md)
- [7–8-hour work plan](docs/WORK-PLAN-7-8-HOURS.md)

The scorecard is a developer-prepared evaluation aid, not an official rubric supplied
by the assessment provider. Its ratings should be supported by evidence from the
implementation and verification performed.

## GitHub submission

Commit and push the final source and documentation from the repository root:

```bash
git status
git add README.md AI-USE.md
git commit -m "Update verification and AI usage documentation"
git push
```

If other final source changes are pending, review `git status` and include those files
in the commit as appropriate.
