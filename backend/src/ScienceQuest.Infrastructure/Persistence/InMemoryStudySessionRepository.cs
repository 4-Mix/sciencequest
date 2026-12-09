using System.Collections.Concurrent;
using ScienceQuest.Application.Abstractions;
using ScienceQuest.Domain.Study;

namespace ScienceQuest.Infrastructure.Persistence;

public sealed class InMemoryStudySessionRepository
    : IStudySessionRepository
{
    private readonly ConcurrentDictionary<Guid, StudySession>
        _sessions = new();

    public Task AddAsync(
        StudySession session,
        CancellationToken cancellationToken = default)
    {
        if (!_sessions.TryAdd(session.Id, session))
            throw new InvalidOperationException(
                "Session already exists.");

        return Task.CompletedTask;
    }

    public Task<StudySession?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        _sessions.TryGetValue(id, out var session);

        return Task.FromResult(session);
    }
}