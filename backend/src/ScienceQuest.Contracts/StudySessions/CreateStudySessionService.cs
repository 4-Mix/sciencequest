using ScienceQuest.Application.Abstractions;
using ScienceQuest.Domain.Study;

namespace ScienceQuest.Application.StudySessions;

public sealed class CreateStudySessionService
{
    private readonly IStudySessionRepository _repository;

    public CreateStudySessionService(
        IStudySessionRepository repository)
    {
        _repository = repository;
    }

    public async Task<StudySession> ExecuteAsync(
        Guid studentId,
        Subject subject,
        string topic,
        StudyGoal goal,
        CancellationToken cancellationToken = default)
    {
        var session = StudySession.Create(
            studentId,
            subject,
            topic,
            goal);

        await _repository.AddAsync(
            session,
            cancellationToken);

        return session;
    }
}