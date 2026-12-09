using ScienceQuest.Application.LearningPlanning;
namespace ScienceQuest.Api.Endpoints;
public static class LearningPlanEndpoints
{
    public static IEndpointRouteBuilder MapLearningPlanEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/study-sessions/{id:guid}/learning-plan", async (
            Guid id, LearningPlannerService planner, ILogger<LearningPlannerService> logger, CancellationToken ct) =>
        {
            try
            {
                var result = await planner.GenerateAsync(id, ct);
                return result.Outcome switch
                {
                    PlannerOutcome.SessionNotFound => Results.NotFound(new { code = "session_not_found" }),
                    PlannerOutcome.AlreadyExists => Results.Ok(result.Plan),
                    _ => Results.Created($"/api/v1/study-sessions/{id}/learning-plan", result.Plan)
                };
            }
            catch (InvalidLearningPlanException)
            {
                logger.LogWarning("Learning planner rejected model output for session {SessionId}", id);
                return Results.Problem(statusCode: 502, title: "Invalid model response");
            }
            catch (OperationCanceledException) when (!ct.IsCancellationRequested)
            {
                return Results.Problem(statusCode: 504, title: "Model timeout");
            }
            catch (HttpRequestException)
            {
                return Results.Problem(statusCode: 503, title: "Model unavailable");
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError("Learning planner failed for session {SessionId}; error type {ErrorType}", id, ex.GetType().Name);
                return Results.Problem(statusCode: 503, title: "Planner unavailable");
            }
        }).RequireAuthorization();
        return app;
    }
}
