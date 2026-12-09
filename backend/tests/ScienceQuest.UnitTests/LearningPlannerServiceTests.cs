using ScienceQuest.Application.LearningPlanning;
using ScienceQuest.Application.Abstractions;
using ScienceQuest.Domain.Study;
using ScienceQuest.Domain.Learning;
using ScienceQuest.Infrastructure.Persistence;
using Xunit;
namespace ScienceQuest.UnitTests;
public sealed class LearningPlannerServiceTests
{
    private static readonly Guid Id = Guid.NewGuid();
    private const string Valid = """
    {"objectives":[{"id":"o1","description":"Solve linear equations"},{"id":"o2","description":"Verify solutions"}],
     "prerequisites":[{"id":"p1","description":"Integer operations","essential":true},{"id":"p2","description":"Equivalent expressions","essential":false}],
     "dependencies":[{"fromId":"p1","toId":"p2"}],
     "diagnosis":{"questionCount":4,"strategy":"Adaptive questions","prerequisiteIds":["p1","p2"]}}
    """;
    private sealed class FakeSession(bool exists = true) : IStudySessionRepository
    {
        public Task AddAsync(StudySession session, CancellationToken ct = default) => Task.CompletedTask;
        public Task<StudySession?> GetByIdAsync(Guid id, CancellationToken ct = default) => Task.FromResult<StudySession?>(
            exists ? StudySession.Create(Guid.NewGuid(), Subject.Mathematics, "Equazioni di primo grado", StudyGoal.UnderstandLesson) : null);
    }
    private sealed class FakeLlmClient(string json = Valid, Exception? error = null) : ILlmClient
    {
        public int Calls;
        public Task<string> CompleteAsync(string system, string user, CancellationToken ct = default)
        {
            Interlocked.Increment(ref Calls);
            return error is null ? Task.FromResult(json) : Task.FromException<string>(error);
        }
    }
    private static LearningPlannerService Create(FakeLlmClient llm, bool exists = true, ILearningPlanRepository? repo = null) =>
        new(new FakeSession(exists), llm, repo ?? new InMemoryLearningPlanRepository(), new LearningPlanValidator());
    [Fact] public async Task ValidGeneration()
    {
        var llm = new FakeLlmClient(); var result = await Create(llm).GenerateAsync(Id, default);
        Assert.Equal(PlannerOutcome.Created, result.Outcome); Assert.Equal(Id, result.Plan!.StudySessionId);
        Assert.Equal(1, llm.Calls);
    }
    [Fact] public async Task MalformedJson() =>
        await Assert.ThrowsAsync<InvalidLearningPlanException>(() => Create(new FakeLlmClient("{" )).GenerateAsync(Id, default));
    [Fact] public async Task DuplicatePrerequisites() =>
        await Assert.ThrowsAsync<InvalidLearningPlanException>(() => Create(new FakeLlmClient(Valid.Replace("\"id\":\"p2\"", "\"id\":\"p1\""))).GenerateAsync(Id, default));
    [Fact] public async Task CircularDependencies() =>
        await Assert.ThrowsAsync<InvalidLearningPlanException>(() => Create(new FakeLlmClient(Valid.Replace("{\"fromId\":\"p1\",\"toId\":\"p2\"}", "{\"fromId\":\"p1\",\"toId\":\"p2\"},{\"fromId\":\"p2\",\"toId\":\"p1\"}"))).GenerateAsync(Id, default));
    [Fact] public async Task MissingSession()
    {
        var llm = new FakeLlmClient(); var result = await Create(llm, false).GenerateAsync(Id, default);
        Assert.Equal(PlannerOutcome.SessionNotFound, result.Outcome); Assert.Equal(0, llm.Calls);
    }
    [Fact] public async Task ExistingPlanSkipsModel()
    {
        var llm = new FakeLlmClient(); var service = Create(llm);
        await service.GenerateAsync(Id, default);
        var again = await service.GenerateAsync(Id, default);
        Assert.Equal(PlannerOutcome.AlreadyExists, again.Outcome); Assert.Equal(1, llm.Calls);
    }
    [Fact] public async Task ModelError() =>
        await Assert.ThrowsAsync<HttpRequestException>(() => Create(new FakeLlmClient(error: new HttpRequestException("unavailable"))).GenerateAsync(Id, default));
    [Fact] public async Task ConcurrentRequestsSingleFlight()
    {
        var llm = new FakeLlmClient(); var service = Create(llm);
        await Task.WhenAll(Enumerable.Range(0,10).Select(_ => service.GenerateAsync(Id, default)));
        Assert.Equal(1, llm.Calls);
    }
}
