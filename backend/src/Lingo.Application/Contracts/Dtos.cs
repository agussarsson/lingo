using Lingo.Domain.Curriculum;
using Lingo.Domain.Learning;

namespace Lingo.Application.Contracts;

public sealed record AuthRequest(string Username, string Password, string? InviteCode = null);
public sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword);
public sealed record AuthConfigResponse(bool InviteRequired);
public sealed record MeResponse(Guid UserId, string Username, bool HasProfile, ProfileDto? Profile);

public sealed record ProfileDto(
    string FirstName,
    DateOnly Birthday,
    string Gender,
    string CountryCode,
    string? City,
    string OccupationCode,
    IReadOnlyList<string> HobbyCodes,
    int DailyGoal,
    string? TimeZoneId = null);

public sealed record UpdateTimeZoneRequest(string TimeZoneId);
public sealed record PushStatusResponse(bool Configured, string? PublicKey, bool Subscribed, IReadOnlyList<int> ReminderHours);
public sealed record PushSubscribeRequest(string Endpoint, string P256dh, string Auth, IReadOnlyList<int>? ReminderHours = null);
public sealed record PushPreferencesRequest(IReadOnlyList<int> ReminderHours);
public sealed record ReminderRunResponse(int Checked, int Sent, int RemovedExpired);

public sealed record CatalogOptionDto(string Code, string Label, string? Emoji = null);
public sealed record ProfileOptionsResponse(
    IReadOnlyList<CatalogOptionDto> Countries,
    IReadOnlyList<CatalogOptionDto> Occupations,
    IReadOnlyList<CatalogOptionDto> Hobbies);

public sealed record LessonNodeDto(
    string Id,
    string Title,
    string Kind,
    string Status, // "done" | "current" | "locked"
    double? BestScore,
    bool HasPausedSession = false,
    int? PausedStep = null,
    int? PausedTotal = null,
    int PartsCompleted = 0,
    int TotalParts = 1);

public sealed record BlockDto(
    string Id,
    string Title,
    string Emoji,
    string Description,
    bool ComingSoon,
    int CompletedCount,
    int TotalCount,
    IReadOnlyList<LessonNodeDto> Lessons);

public sealed record PathResponse(
    string FirstName,
    int Streak,
    int Xp,
    int DailyGoal,
    int LessonsToday,
    int DueReviewCount,
    bool ReviewRequired,
    bool ReviewedToday,
    bool Block1Complete,
    int WeakWordCount,
    bool HasPausedReview,
    string? NextLessonId,
    string? NextLessonTitle,
    string? NextLessonKind,
    IReadOnlyList<BlockDto> Blocks,
    string CourseId = "zh",
    string AudioLang = "zh-CN");

public sealed record SessionResponse(
    string Title,
    string Mode, // "lesson" | "review"
    string? LessonId,
    bool IsIntroSummary,
    IReadOnlyList<SessionStep> Steps,
    int Part = 1,
    int TotalParts = 1,
    string CourseId = "zh",
    string AudioLang = "zh-CN");

public sealed record SaveSessionRequest(
    string Mode,
    string Title,
    bool IsIntroSummary,
    int CurrentIndex,
    int TotalSteps,
    string QueueJson,
    string ResultsJson);

public sealed record SavedSessionDto(
    string LessonId,
    string Mode,
    string Title,
    bool IsIntroSummary,
    int CurrentIndex,
    int TotalSteps,
    string QueueJson,
    string ResultsJson);

public sealed record CompleteLessonRequest(
    double Score,
    IReadOnlyList<string>? MeaningMissedKeys = null,
    IReadOnlyList<string>? MeaningSucceededKeys = null);

public sealed record CompleteLessonResponse(
    bool Passed,
    double Score,
    int XpEarned,
    bool FirstTime,
    bool IsIntroSummary,
    IReadOnlyList<ResolvedItem> NewWords,
    int PartsCompleted = 1,
    int TotalParts = 1);

public sealed record ReviewAnswerDto(string SrsKey, bool Correct, bool IsToneOnly = false);
public sealed record CompleteReviewRequest(
    IReadOnlyList<ReviewAnswerDto> Answers,
    IReadOnlyList<string>? ExtraMeaningMissedKeys = null);
public sealed record CompleteReviewResponse(int CorrectCount, int TotalCount, int XpEarned);

public sealed record IntroductionResponse(IReadOnlyList<ResolvedSentence> Lines);

public sealed record CheatSheetResponse(
    string LessonId,
    string Title,
    string Kind,
    bool IsCompleted,
    IReadOnlyList<ResolvedItem> Words,
    IReadOnlyList<ResolvedSentence> Sentences,
    IReadOnlyList<LessonTip> Tips,
    string CourseId = "zh",
    string AudioLang = "zh-CN");

public sealed record LearnedWordDto(
    string Id,
    string Pinyin,
    string Hanzi,
    string English,
    bool Personal,
    string? Note,
    string? Emoji,
    int LeitnerBox,
    bool IsWeak,
    int CorrectCount,
    int WrongCount);

public sealed record WordsResponse(
    IReadOnlyList<LearnedWordDto> Words,
    string CourseId = "zh",
    string AudioLang = "zh-CN");

public sealed record StatsResponse(
    int LessonsCompleted,
    int TotalLessons,
    int WordsLearned,
    int WordsMastered,
    int WeakWords,
    int CurrentStreak,
    int Xp,
    string CourseId = "zh");

// ---------------- Daily Knowledge Portal ----------------
public sealed record SwedishWordDto(
    string Id,
    string Word,
    string PartOfSpeech,
    string Meaning,
    string Example,
    string Nuance,
    int Index,
    int Total);

public sealed record GeneralFactDto(
    string Id,
    string Category,
    string Title,
    string Body,
    string Takeaway,
    int Index,
    int Total);

public sealed record MlConceptRefDto(string Id, int Order, string Title, int Index);

public sealed record MlConceptDto(
    int Order,
    string Id,
    string Arc,
    string Title,
    IReadOnlyList<MlConceptRefDto> BuildsOn,
    string Intuition,
    string MathModel,
    string InPractice,
    bool IsRead,
    int Index);

public sealed record MlConceptSummaryDto(
    int Order,
    string Id,
    string Arc,
    string Title,
    bool IsRead,
    int Index);

public sealed record DailyKnowledgeResponse(
    DateOnly Date,
    SwedishWordDto WordOfTheDay,
    GeneralFactDto FactOfTheDay,
    MlConceptDto ActiveConcept,
    int CurrentConceptIndex,
    int ReadConceptCount,
    int TotalConcepts,
    IReadOnlyList<MlConceptSummaryDto> AllConcepts);

public sealed record UpdateConceptStateRequest(
    string? ConceptId = null,
    bool? MarkRead = null,
    int? SetCurrentIndex = null);
