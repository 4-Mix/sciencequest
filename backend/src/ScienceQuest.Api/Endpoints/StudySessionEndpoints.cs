using ScienceQuest.Application.Abstractions;
using ScienceQuest.Application.StudySessions;
using ScienceQuest.Contracts.StudySessions;
using ScienceQuest.Domain.Study;

namespace ScienceQuest.Api.Endpoints;

public static class StudySessionEndpoints
{
    public static IEndpointRouteBuilder MapStudySessionEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/study-sessions");

        group.MapPost("/", CreateSession);

        group.MapGet("/{id:guid}", GetSession);

        return app;
    }

    private static async Task<IResult> CreateSession(
        CreateStudySessionRequest request,
        CreateStudySessionService service,
        CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<Subject>(
                request.Subject,
                ignoreCase: true,
                out var subject))
        {
            return Results.BadRequest(
                new { error = "Invalid subject." });
        }

        if (!Enum.TryParse<StudyGoal>(
                request.Goal,
                ignoreCase: true,
                out var goal))
        {
            return Results.BadRequest(
                new { error = "Invalid study goal." });
        }

        if (request.StudentId == Guid.Empty ||
            string.IsNullOrWhiteSpace(request.Topic))
        {
            return Results.BadRequest(
                new { error = "StudentId and Topic are required." });
        }

        var session = await service.ExecuteAsync(
            request.StudentId,
            subject,
            request.Topic,
            goal,
            cancellationToken);

        return Results.Created(
            $"/api/v1/study-sessions/{session.Id}",
            ToResponse(session));
    }

    private static async Task<IResult> GetSession(
        Guid id,
        IStudySessionRepository repository,
        CancellationToken cancellationToken)
    {
        var session = await repository.GetByIdAsync(
            id,
            cancellationToken);

        if (session is null)
            return Results.NotFound();

        return Results.Ok(ToResponse(session));
    }

    private static StudySessionResponse ToResponse(
        StudySession session)
    {
        return new StudySessionResponse(
            session.Id,
            session.StudentId,
            session.Subject.ToString(),
            session.Topic,
            session.Goal.ToString(),
            session.Status.ToString(),
            session.CreatedAt);
    }
}
