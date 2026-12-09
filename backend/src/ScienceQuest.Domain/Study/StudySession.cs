namespace ScienceQuest.Domain.Study;

public enum StudySessionStatus
{
    Created,
    Diagnostic,
    Remediation,
    FundamentalTraining,
    Learning,
    Practice,
    Assessment,
    Suspended,
    Completed
}

public enum StudyGoal
{
    UnderstandLesson,
    Homework,
    PrepareExam
}

public enum Subject
{
    Mathematics,
    Physics,
    Chemistry
}

public sealed class StudySession
{
    public Guid Id { get; private set; }

    public Guid StudentId { get; private set; }

    public Subject Subject { get; private set; }

    public string Topic { get; private set; }

    public StudyGoal Goal { get; private set; }

    public StudySessionStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    private StudySession()
    {
        Topic = string.Empty;
    }

    public static StudySession Create(
        Guid studentId,
        Subject subject,
        string topic,
        StudyGoal goal)
    {
        if (studentId == Guid.Empty)
            throw new ArgumentException(
                "StudentId is required.");

        if (string.IsNullOrWhiteSpace(topic))
            throw new ArgumentException(
                "Topic is required.");

        return new StudySession
        {
            Id = Guid.NewGuid(),
            StudentId = studentId,
            Subject = subject,
            Topic = topic.Trim(),
            Goal = goal,
            Status = StudySessionStatus.Created,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

    public void StartDiagnostic()
    {
        if (Status != StudySessionStatus.Created)
            throw new InvalidOperationException(
                "Diagnostic can only start from Created.");

        Status = StudySessionStatus.Diagnostic;
    }
}
