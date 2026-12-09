namespace ScienceQuest.Contracts.StudySessions;

public sealed record CreateStudySessionRequest(
    Guid StudentId,
    string Subject,
    string Topic,
    string Goal
);

public sealed record StudySessionResponse(
    Guid Id,
    Guid StudentId,
    string Subject,
    string Topic,
    string Goal,
    string Status,
    DateTimeOffset CreatedAt
);