using ScienceQuest.Domain.Study;

namespace ScienceQuest.Application.Abstractions;

public interface IStudySessionRepository
{
    Task AddAsync(
        StudySession session,
        CancellationToken cancellationToken = default);

    Task<StudySession?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}