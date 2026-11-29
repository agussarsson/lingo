namespace Lingo.Domain.Learning;

/// <summary>
/// Persisted in-progress lesson or review session so a learner can pause or recover if their device dies.
/// </summary>
public sealed class ActiveSession
{
    public Guid UserId { get; private set; }
    public string LessonId { get; private set; } = string.Empty;
    public string Mode { get; private set; } = "lesson";
    public string Title { get; private set; } = string.Empty;
    public bool IsIntroSummary { get; private set; }
    public int CurrentIndex { get; private set; }
    public int TotalSteps { get; private set; }
    public string QueueJson { get; private set; } = "[]";
    public string ResultsJson { get; private set; } = "[]";
    public DateTimeOffset UpdatedAt { get; private set; }

    private ActiveSession() { }

    public static ActiveSession Create(
        Guid userId,
        string lessonId,
        string mode,
        string title,
        bool isIntroSummary,
        int currentIndex,
        int totalSteps,
        string queueJson,
        string resultsJson)
    {
        var s = new ActiveSession
        {
            UserId = userId,
            LessonId = lessonId,
            Mode = mode,
            Title = title,
            IsIntroSummary = isIntroSummary,
        };
        s.Update(currentIndex, totalSteps, queueJson, resultsJson);
        return s;
    }

    public void Update(int currentIndex, int totalSteps, string queueJson, string resultsJson)
    {
        CurrentIndex = Math.Max(0, currentIndex);
        TotalSteps = Math.Max(0, totalSteps);
        QueueJson = string.IsNullOrWhiteSpace(queueJson) ? "[]" : queueJson;
        ResultsJson = string.IsNullOrWhiteSpace(resultsJson) ? "[]" : resultsJson;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
