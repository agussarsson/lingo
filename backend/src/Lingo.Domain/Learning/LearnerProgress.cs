using Lingo.Domain.Common;
using Lingo.Domain.Curriculum;

namespace Lingo.Domain.Learning;

public sealed class LessonCompletion
{
    public Guid UserId { get; private set; }
    public string LessonId { get; private set; } = string.Empty;
    public double BestScore { get; private set; }
    public int PartsCompleted { get; private set; }
    public DateOnly FirstCompletedOn { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private LessonCompletion() { }

    public LessonCompletion(Guid userId, string lessonId, double score, DateOnly today, int partsCompleted = 1)
    {
        UserId = userId;
        LessonId = lessonId;
        BestScore = score;
        PartsCompleted = Math.Max(1, partsCompleted);
        FirstCompletedOn = today;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void RecordPartCompleted(double score, int totalParts)
    {
        if (score > BestScore) BestScore = score;
        if (PartsCompleted < totalParts) PartsCompleted++;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}

public sealed class ReviewItem
{
    public static readonly int[] Intervals = [0, 1, 2, 4, 8, 16, 32];
    // Exponential dropoff for meaning-missed weak words:
    // level 1 -> +1 day -> level 2 -> +3 days -> level 3 -> +7 days -> level 4 (graduated -> 0)
    public static readonly int[] WeakDropoffDays = [0, 1, 3, 7];

    public Guid UserId { get; private set; }
    public string ItemKey { get; private set; } = string.Empty;
    public int LeitnerBox { get; private set; }
    public DateOnly DueOn { get; private set; }
    public int CorrectCount { get; private set; }
    public int WrongCount { get; private set; }
    public int MeaningWrongCount { get; private set; }
    public int WeakLevel { get; private set; }
    public DateOnly? WeakDueOn { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private ReviewItem() { }

    public ReviewItem(Guid userId, string itemKey, DateOnly today)
    {
        UserId = userId;
        ItemKey = itemKey;
        LeitnerBox = 1;
        DueOn = today.AddDays(1);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public bool IsWeakDue(DateOnly today) =>
        WeakLevel > 0 && WeakDueOn is not null && WeakDueOn.Value <= today;

    public void RecordMeaningMiss(DateOnly today)
    {
        MeaningWrongCount++;
        WeakLevel = 1;
        WeakDueOn = today;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void RecordMeaningSuccess(DateOnly today)
    {
        if (WeakLevel <= 0) return;
        if (WeakLevel >= WeakDropoffDays.Length)
        {
            WeakLevel = 0;
            WeakDueOn = null;
        }
        else
        {
            var days = WeakDropoffDays[WeakLevel];
            WeakLevel++;
            WeakDueOn = today.AddDays(days);
        }
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Grade(bool correct, DateOnly today, bool isToneOnly = false)
    {
        if (correct)
        {
            LeitnerBox = Math.Min(LeitnerBox + 1, Intervals.Length - 1);
            CorrectCount++;
            if (!isToneOnly)
                RecordMeaningSuccess(today);
        }
        else
        {
            LeitnerBox = 1;
            WrongCount++;
            if (!isToneOnly)
                RecordMeaningMiss(today);
        }

        DueOn = today.AddDays(Intervals[LeitnerBox]);
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}

public sealed record LessonAttemptOutcome(
    bool Passed,
    double Score,
    int XpEarned,
    bool FirstTime,
    int PartsCompleted = 1,
    int TotalParts = 1);
public sealed record ReviewAttemptOutcome(int CorrectCount, int TotalCount, int XpEarned);

/// <summary>
/// Aggregate root governing a learner's progression, daily review gate, Leitner SRS schedule, streaks, and XP.
/// </summary>
public sealed class LearnerProgress
{
    public const double PassThreshold = 0.8;

    public Guid UserId { get; private set; }
    public int Xp { get; private set; }
    public int StreakCount { get; private set; }
    public DateOnly? StreakLastDate { get; private set; }
    public DateOnly? LastReviewDate { get; private set; }
    public DateOnly? LastFrenchReviewDate { get; private set; }
    public DateOnly? DailyLessonsDate { get; private set; }
    public int DailyLessonsCount { get; private set; }

    private readonly List<LessonCompletion> _completions = [];
    public IReadOnlyCollection<LessonCompletion> Completions => _completions.AsReadOnly();

    private readonly List<ReviewItem> _reviewItems = [];
    public IReadOnlyCollection<ReviewItem> ReviewItems => _reviewItems.AsReadOnly();

    private LearnerProgress() { }

    public static LearnerProgress Create(Guid userId) => new() { UserId = userId };

    public int PartsCompletedFor(string lessonId)
    {
        var totalParts = CurriculumCatalog.FindLesson(lessonId)?.TotalParts ?? 1;
        var comp = _completions.FirstOrDefault(c => c.LessonId == lessonId);
        return comp is null ? 0 : Math.Min(comp.PartsCompleted, totalParts);
    }

    public bool IsLessonCompleted(string lessonId)
    {
        var totalParts = CurriculumCatalog.FindLesson(lessonId)?.TotalParts ?? 1;
        return _completions.Any(c => c.LessonId == lessonId && c.PartsCompleted >= totalParts);
    }

    public bool IsLessonUnlocked(string lessonId)
    {
        var idx = CurriculumCatalog.FindCourseLessonIndex(lessonId, out var courseId);
        if (idx < 0) return false;
        if (idx == 0) return true;
        // Never re-lock a pod that already has at least Part 1 completed
        if (PartsCompletedFor(lessonId) > 0) return true;
        var courseLessons = CurriculumCatalog.LessonsFor(courseId);
        return IsLessonCompleted(courseLessons[idx - 1].Id);
    }

    public DateOnly? LastReviewDateFor(string course = CourseIds.Mandarin) =>
        CourseIds.Normalize(course) == CourseIds.French ? LastFrenchReviewDate : LastReviewDate;

    public List<ReviewItem> DueReviewItems(DateOnly today, string course = CourseIds.Mandarin) =>
        _reviewItems
            .Where(r => CourseIds.IsKeyForCourse(r.ItemKey, course) && r.DueOn <= today)
            .OrderBy(r => r.DueOn)
            .ThenBy(r => r.LeitnerBox)
            .ToList();

    public List<ReviewItem> DueWeakWordItems(DateOnly today, string course = CourseIds.Mandarin) =>
        _reviewItems
            .Where(r => CourseIds.IsWordKeyForCourse(r.ItemKey, course) && r.IsWeakDue(today))
            .OrderBy(r => r.WeakLevel)
            .ThenByDescending(r => r.MeaningWrongCount)
            .ThenBy(r => r.WeakDueOn)
            .ToList();

    /// <summary>
    /// Least-recently-updated learned words (excluding active weak words) to blend as occasional memory refreshers.
    /// </summary>
    public List<ReviewItem> OlderRefreshWordItems(int max = 6, string course = CourseIds.Mandarin) =>
        _reviewItems
            .Where(r => CourseIds.IsWordKeyForCourse(r.ItemKey, course) && r.WeakLevel == 0)
            .OrderBy(r => r.UpdatedAt)
            .ThenBy(r => r.CorrectCount)
            .Take(max)
            .ToList();

    public void RecordMeaningSignals(
        IEnumerable<string> missedKeys,
        IEnumerable<string> succeededKeys,
        DateOnly today)
    {
        var missedSet = missedKeys
            .Where(CourseIds.IsValidSrsKey)
            .Distinct(StringComparer.Ordinal)
            .Take(100)
            .ToHashSet(StringComparer.Ordinal);
        foreach (var key in missedSet)
        {
            var item = _reviewItems.FirstOrDefault(r => r.ItemKey == key);
            if (item is null)
            {
                item = new ReviewItem(UserId, key, today);
                _reviewItems.Add(item);
            }
            item.RecordMeaningMiss(today);
        }

        foreach (var key in succeededKeys
            .Where(k => CourseIds.IsValidSrsKey(k) && !missedSet.Contains(k))
            .Distinct(StringComparer.Ordinal)
            .Take(100))
        {
            var item = _reviewItems.FirstOrDefault(r => r.ItemKey == key);
            item?.RecordMeaningSuccess(today);
        }
    }

    public bool IsReviewRequired(DateOnly today, string course = CourseIds.Mandarin) =>
        LastReviewDateFor(course) != today && _reviewItems.Any(r => CourseIds.IsKeyForCourse(r.ItemKey, course) && r.DueOn <= today);

    public int CurrentStreak(DateOnly today) =>
        StreakLastDate == today || StreakLastDate == today.AddDays(-1) ? StreakCount : 0;

    public int LessonsCompletedToday(DateOnly today) =>
        DailyLessonsDate == today ? DailyLessonsCount : 0;

    public void EnsureCanStartLesson(string lessonId, DateOnly today)
    {
        if (!IsLessonUnlocked(lessonId))
            throw new DomainException("lesson_locked", "Finish the previous lesson first.");

        var course = CourseIds.CourseForLesson(lessonId);
        if (!IsLessonCompleted(lessonId) && IsReviewRequired(today, course))
            throw new DomainException("review_required", "Complete your daily review before starting a new lesson.");
    }

    public LessonAttemptOutcome CompleteLesson(
        string lessonId,
        double score,
        IEnumerable<string> introducedSrsKeys,
        DateOnly today)
    {
        EnsureCanStartLesson(lessonId, today);
        score = Math.Clamp(score, 0.0, 1.0);
        var totalParts = CurriculumCatalog.FindLesson(lessonId)?.TotalParts ?? 1;

        if (score < PassThreshold)
            return new LessonAttemptOutcome(false, score, 0, false, PartsCompletedFor(lessonId), totalParts);

        var existing = _completions.FirstOrDefault(c => c.LessonId == lessonId);
        bool advancedPart;
        int partsNow;
        if (existing is null)
        {
            var created = new LessonCompletion(UserId, lessonId, score, today, partsCompleted: 1);
            _completions.Add(created);
            advancedPart = true;
            partsNow = 1;
        }
        else
        {
            var before = existing.PartsCompleted;
            existing.RecordPartCompleted(score, totalParts);
            advancedPart = existing.PartsCompleted > before;
            partsNow = Math.Min(existing.PartsCompleted, totalParts);
        }

        foreach (var key in introducedSrsKeys)
        {
            if (_reviewItems.All(r => r.ItemKey != key))
                _reviewItems.Add(new ReviewItem(UserId, key, today));
        }

        if (advancedPart)
        {
            if (DailyLessonsDate != today)
            {
                DailyLessonsDate = today;
                DailyLessonsCount = 0;
            }
            DailyLessonsCount++;
        }

        BumpStreak(today);
        var xp = 10 + (int)Math.Round(score * 10);
        Xp += xp;

        return new LessonAttemptOutcome(true, score, xp, advancedPart, partsNow, totalParts);
    }

    public ReviewAttemptOutcome CompleteDailyReview(
        IReadOnlyList<(string SrsKey, bool Correct, bool IsToneOnly)> answers,
        DateOnly today,
        string course = CourseIds.Mandarin)
    {
        var validAnswers = answers
            .Where(a => CourseIds.IsValidSrsKey(a.SrsKey))
            .DistinctBy(a => a.SrsKey, StringComparer.Ordinal)
            .Take(50)
            .ToList();

        foreach (var (key, correct, isToneOnly) in validAnswers)
        {
            var item = _reviewItems.FirstOrDefault(r => r.ItemKey == key);
            if (item is null)
            {
                item = new ReviewItem(UserId, key, today);
                _reviewItems.Add(item);
            }
            item.Grade(correct, today, isToneOnly);
        }

        if (CourseIds.Normalize(course) == CourseIds.French)
            LastFrenchReviewDate = today;
        else
            LastReviewDate = today;
        BumpStreak(today);
        var correctCount = validAnswers.Count(a => a.Correct);
        var xp = correctCount * 2;
        Xp += xp;

        return new ReviewAttemptOutcome(correctCount, validAnswers.Count, xp);
    }

    public void Reset()
    {
        Xp = 0;
        StreakCount = 0;
        StreakLastDate = null;
        LastReviewDate = null;
        LastFrenchReviewDate = null;
        DailyLessonsDate = null;
        DailyLessonsCount = 0;
        _completions.Clear();
        _reviewItems.Clear();
    }

    private void BumpStreak(DateOnly today)
    {
        if (StreakLastDate == today) return;
        StreakCount = StreakLastDate == today.AddDays(-1) ? StreakCount + 1 : 1;
        StreakLastDate = today;
    }
}
