namespace ScienceQuest.Domain.Learning;

public sealed record LearningObjective(string Id, string Description);
public sealed record LearningPrerequisite(string Id, string Description, bool Essential);
// FromId must be mastered before ToId; both refer to prerequisite IDs.
public sealed record PrerequisiteDependency(string FromId, string ToId);
public sealed record InitialDiagnosis(int QuestionCount, string Strategy, IReadOnlyList<string> PrerequisiteIds);
public sealed record LearningPlan(
    Guid Id, Guid StudySessionId, DateTimeOffset CreatedAt,
    IReadOnlyList<LearningObjective> Objectives,
    IReadOnlyList<LearningPrerequisite> Prerequisites,
    IReadOnlyList<PrerequisiteDependency> Dependencies,
    InitialDiagnosis Diagnosis);
