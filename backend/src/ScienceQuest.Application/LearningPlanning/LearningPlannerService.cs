using System.Collections.Concurrent;
using System.Text.Json;
using ScienceQuest.Domain.Learning;
using ScienceQuest.Application.Abstractions;
namespace ScienceQuest.Application.LearningPlanning;

public interface ILearningPlanRepository
{
    Task<LearningPlan?> GetBySessionAsync(Guid sessionId, CancellationToken ct);
    Task<LearningPlan> GetOrAddAsync(LearningPlan plan, CancellationToken ct);
}
public enum PlannerOutcome { Created, AlreadyExists, SessionNotFound }
public sealed record PlannerResult(PlannerOutcome Outcome, LearningPlan? Plan);
public sealed class LearningPlannerService(
    IStudySessionRepository sessions, ILlmClient llm,
    ILearningPlanRepository plans, LearningPlanValidator validator)
{
    // Single-flight per service instance. Across replicas use a distributed lock and durable store.
    private readonly ConcurrentDictionary<Guid, SemaphoreSlim> _locks = new();
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    public async Task<PlannerResult> GenerateAsync(Guid sessionId, CancellationToken ct)
    {
        var gate = _locks.GetOrAdd(sessionId, _ => new SemaphoreSlim(1, 1));
        await gate.WaitAsync(ct);
        try
        {
            var session = await sessions.GetByIdAsync(sessionId, ct);
            if (session is null) return new(PlannerOutcome.SessionNotFound, null);
            var existing = await plans.GetBySessionAsync(sessionId, ct);
            if (existing is not null) return new(PlannerOutcome.AlreadyExists, existing);
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeout.CancelAfter(TimeSpan.FromSeconds(45));
            var raw = await llm.CompleteAsync(LearningPlannerPrompt.System,
                LearningPlannerPrompt.User(session), timeout.Token);
            PlanPayload payload;
            try { payload = JsonSerializer.Deserialize<PlanPayload>(raw, JsonOptions) ?? throw new JsonException("Null payload"); }
            catch (JsonException) { throw new InvalidLearningPlanException("Malformed model JSON"); }
            var plan = new LearningPlan(Guid.NewGuid(), sessionId, DateTimeOffset.UtcNow,
                payload.Objectives ?? [], payload.Prerequisites ?? [], payload.Dependencies ?? [],
                payload.Diagnosis!);
            validator.Validate(plan);
            var stored = await plans.GetOrAddAsync(plan, ct);
            return new(ReferenceEquals(stored, plan) ? PlannerOutcome.Created : PlannerOutcome.AlreadyExists, stored);
        }
        finally { gate.Release(); }
    }
    private sealed record PlanPayload(
        List<LearningObjective>? Objectives, List<LearningPrerequisite>? Prerequisites,
        List<PrerequisiteDependency>? Dependencies, InitialDiagnosis? Diagnosis);
}
