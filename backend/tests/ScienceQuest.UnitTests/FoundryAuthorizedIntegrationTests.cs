using ScienceQuest.Application.LearningPlanning;
using ScienceQuest.Domain.Study;
using ScienceQuest.Infrastructure.AI;
using ScienceQuest.Infrastructure.Persistence;
namespace ScienceQuest.UnitTests;
public sealed class FoundryAuthorizedIntegrationTests
{
    [Fact]
    [Trait("Category", "AuthorizedFoundryIntegration")]
    public async Task RealFoundryProducesValidPlan()
    {
        if (Environment.GetEnvironmentVariable("SCIENCEQUEST_FOUNDRY_TEST") != "authorized") return;
        var endpoint = Environment.GetEnvironmentVariable("AI_ENDPOINT")
            ?? throw new InvalidOperationException("AI_ENDPOINT required");
        var deployment = Environment.GetEnvironmentVariable("AI_DEPLOYMENT")
            ?? throw new InvalidOperationException("AI_DEPLOYMENT required");
        var sessions = new InMemoryStudySessionRepository();
        var session = StudySession.Create(Guid.NewGuid(), Subject.Mathematics,
            "Equazioni di primo grado", StudyGoal.UnderstandLesson);
        await sessions.AddAsync(session);
        var service = new LearningPlannerService(sessions, new AzureOpenAiClient(endpoint, deployment),
            new InMemoryLearningPlanRepository(), new LearningPlanValidator());
        var result = await service.GenerateAsync(session.Id, CancellationToken.None);
        Assert.Equal(PlannerOutcome.Created, result.Outcome);
        Assert.NotNull(result.Plan);
        Assert.NotEmpty(result.Plan.Prerequisites);
    }
}
