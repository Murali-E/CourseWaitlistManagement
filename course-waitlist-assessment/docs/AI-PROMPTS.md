# AI-Assisted Development – Prompt History

**Project:** Course Waitlist Management  
**Target:** .NET 10 Minimal API  
**Planned effort:** 7–8 hours

## Purpose and accuracy note

This file records representative developer-to-ChatGPT prompts that describe the intended
AI-assisted workflow for this assessment. They are reconstructed examples based on the
development discussion, not a verbatim export of every message. Edit them if necessary
to match the prompts actually used.

The focus is the scoped workflow, its tests, the design specification, and a clear record
of AI use and verification.

## 1. Scope and time planning

**Developer prompt**

"I have a Course Waitlist Management assessment and approximately 7–8 hours to complete it.
Help me identify the minimum complete scope and create a time-boxed plan. Prioritize the
registration and waitlist workflow, meaningful automated tests, a design specification,
and transparent AI-use and verification records. Do not add features that the assessment
does not ask for."

**Use:** Establish a bounded implementation plan and avoid scope creep.

## 2. Convert requirements into acceptance criteria

**Developer prompt**

"Read the assessment requirements and convert them into observable acceptance criteria.
Cover learner creation, course capacity, prerequisite eligibility, duplicate prevention,
enrollment, waitlisting, cancellation, and FIFO promotion. Include negative and boundary
cases. Separate explicit requirements from assumptions."

**Use:** Make the expected behavior testable before implementation.

## 3. Choose a proportionate .NET design

**Developer prompt**

"Propose a small .NET 10 ASP.NET Core Minimal API design for this one-course assessment.
Keep endpoint handlers thin and put workflow rules in a focused service. Explain the
responsibility of each component and avoid unnecessary abstractions. The assessment does
not specify database persistence, so do not add EF Core or SQL Server. State the trade-offs
of in-memory state."

**Use:** Align architecture with the stated scope and document limitations.

## 4. Review the core registration workflow

**Developer prompt**

"Review the registration implementation against the acceptance criteria. Check course
capacity, unknown learner IDs, prerequisite eligibility, duplicate enrollment, and
duplicate waitlisting. For each issue, explain the failing scenario and suggest the smallest
correct change."

**Use:** Review business correctness rather than merely generating code.

## 5. Challenge FIFO promotion

**Developer prompt**

"Walk through a concrete example with one enrolled learner and several waitlisted learners.
When the enrolled learner drops, prove that the earliest eligible learner is promoted.
Also consider a learner whose prerequisite status changes while waiting. Does the
implementation skip that learner and continue to the next eligible learner? Identify
any queue-order or state-consistency defect."

**Use:** Validate the defining waitlist rule and eligibility behavior.

## 6. Design tests from behavior

**Developer prompt**

"Create an xUnit test matrix from the acceptance criteria. Include successful enrollment,
waitlisting at capacity, duplicate attempts, missing learners, unmet prerequisites,
cancellation, FIFO promotion, promotion-time eligibility recheck, invalid drops, and
concurrent enrollment attempts. Explain what invariant each test protects."

**Use:** Prioritize tests that prove business behavior and invariants.

## 7. Review concurrency and limitations

**Developer prompt**

"Review the in-memory implementation for race conditions. Consider two requests competing
for the final seat and a drop happening while promotion is being processed. Explain what
the current synchronization guarantees inside one process and what it cannot guarantee
across multiple application instances or restarts. Do not describe in-memory locking as
distributed concurrency control."

**Use:** Identify the actual boundary of the concurrency approach.

## 8. Review code quality within scope

**Developer prompt**

"Review this implementation as a senior .NET engineer. Focus on correctness, readability,
separation of HTTP and business logic, null and invalid input handling, collection choices,
and maintainability. Check async/await usage honestly: do not add artificial asynchronous
methods to synchronous in-memory operations. Prioritize only changes that materially
improve this assessment."

**Use:** Improve quality without unnecessary complexity.

## 9. Add interactive API testing documentation

**Developer prompt**

"Add Swagger/OpenAPI support to the .NET 10 Minimal API so I can test each endpoint from a browser. Use a compatible Swashbuckle package, expose endpoint metadata, group endpoints with useful tags and summaries, and document how to use the Swagger UI. Keep this limited to API exploration; do not change the business rules."

**Use:** Make local endpoint testing and demonstration easier.

## 10. Prepare the design specification from the code

**Developer prompt**

"Write the design specification based on the implementation that actually exists. Explain
the API surface, state model, workflow, FIFO rule, synchronization, assumptions, trade-offs,
and limitations. Do not document planned or hypothetical components as implemented."

**Use:** Keep design documentation consistent with the source code.

## 11. Create an honest AI-use and verification record

**Developer prompt**

"Help me document how ChatGPT assisted with requirement analysis, design discussion,
implementation review, test planning, and documentation. Separate AI suggestions from
developer decisions. Add a verification checklist for SDK version, restore, build, tests,
and manual API checks. Do not claim commands passed unless I provide their actual output."

**Use:** Make AI use and independent verification transparent.

## 12. Evaluate against the AI-assisted scorecard

**Developer prompt**

"Evaluate this project using the developer-prepared AI-Assisted scorecard in
Course-Registration-Rubric-Score.md. Rate each criterion only when there is supporting
evidence in the code, tests, design document, AI-use record, or command output. Keep
unsupported ratings as Pending. Do not invent an official rubric or claim that this
scorecard was supplied by the assessment provider."

**Use:** Produce an evidence-based self-assessment.

## 13. Final submission review

**Developer prompt**

"Perform a final review against the acceptance criteria. Identify incomplete behavior,
missing tests, documentation inconsistencies, and verification still required. Give me
a prioritized GitHub submission checklist. Distinguish confirmed results from assumptions
and work that I still need to run locally."

**Use:** Check readiness without overstating completion.

## Human review responsibility

ChatGPT suggestions are inputs to engineering judgment, not proof of correctness. The
developer must understand the code, decide which suggestions to accept, run the tests,
exercise the API, and update the verification record with actual results.
