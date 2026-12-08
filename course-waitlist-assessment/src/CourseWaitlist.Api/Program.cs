using CourseWaitlist.Api;

var builder = WebApplication.CreateBuilder(args);

var capacity = builder.Configuration.GetValue<int?>("Course:Capacity") ?? 2;
builder.Services.AddSingleton(new CourseEnrollmentService(capacity));

// Swagger services for Minimal API endpoint discovery and interactive API testing.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "Course Waitlist API",
        Version = "v1",
        Description = "API for learner registration, course enrollment, and FIFO waitlist promotion."
    });
});

var app = builder.Build();

// Swagger is enabled for this assessment so the API can be tested locally through the UI.
// For a production deployment, restrict or disable Swagger according to the security policy.
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Course Waitlist API v1");
    options.RoutePrefix = "swagger";
});

app.MapPost("/learners",
    (CreateLearnerRequest request, CourseEnrollmentService service) =>
        Results.Ok(service.AddLearner(request.LearnerId, request.HasPrerequisite)))
    .WithName("CreateLearner")
    .WithTags("Learners")
    .WithSummary("Create a learner and record prerequisite eligibility.");

app.MapPut("/learners/{learnerId:guid}/prerequisite",
    (Guid learnerId, UpdatePrerequisiteRequest request, CourseEnrollmentService service) =>
        Results.Ok(service.SetPrerequisite(learnerId, request.HasPrerequisite)))
    .WithName("UpdateLearnerPrerequisite")
    .WithTags("Learners")
    .WithSummary("Update a learner's prerequisite eligibility.");

app.MapPost("/enrollments/{learnerId:guid}",
    (Guid learnerId, CourseEnrollmentService service) =>
        Results.Ok(service.Enroll(learnerId)))
    .WithName("EnrollLearner")
    .WithTags("Enrollments")
    .WithSummary("Enroll an eligible learner or add them to the FIFO waitlist.");

app.MapDelete("/enrollments/{learnerId:guid}",
    (Guid learnerId, CourseEnrollmentService service) =>
        Results.Ok(service.Drop(learnerId)))
    .WithName("DropEnrollment")
    .WithTags("Enrollments")
    .WithSummary("Drop an enrollment and promote the next eligible waitlisted learner.");

app.MapGet("/course",
    (CourseEnrollmentService service) => Results.Ok(service.GetState()))
    .WithName("GetCourseState")
    .WithTags("Course")
    .WithSummary("Get current course capacity, enrolled learners, and waitlist.");

app.Run();

public partial class Program { }

public sealed record CreateLearnerRequest(Guid LearnerId, bool HasPrerequisite);
public sealed record UpdatePrerequisiteRequest(bool HasPrerequisite);
