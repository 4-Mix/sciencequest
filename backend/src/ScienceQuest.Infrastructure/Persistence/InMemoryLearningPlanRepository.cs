using System.Collections.Concurrent;
using ScienceQuest.Application.LearningPlanning;
using ScienceQuest.Domain.Learning;
namespace ScienceQuest.Infrastructure.Persistence;
public sealed class InMemoryLearningPlanRepository : ILearningPlanRepository
{
    private readonly ConcurrentDictionary<Guid, LearningPlan> _plans = new();
    public Task<LearningPlan?> GetBySessionAsync(Guid sessionId, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult(_plans.TryGetValue(sessionId, out var p) ? p : null);
    }
    public Task<LearningPlan> GetOrAddAsync(LearningPlan plan, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult(_plans.GetOrAdd(plan.StudySessionId, plan));
    }
}
