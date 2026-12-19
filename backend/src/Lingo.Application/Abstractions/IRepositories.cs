using Lingo.Domain.Knowledge;
using Lingo.Domain.Learner;
using Lingo.Domain.Learning;
using Lingo.Domain.Notifications;

namespace Lingo.Application.Abstractions;

public interface IClock
{
    DateOnly Today { get; }
    DateOnly TodayIn(string? timeZoneId) => Today;
    int CurrentHourIn(string? timeZoneId) => 12;
}

public enum PushDeliveryResult
{
    Sent,
    Expired,
    Failed
}

public interface IPushNotificationService
{
    bool IsConfigured { get; }
    string? PublicKey { get; }
    Task<PushDeliveryResult> SendAsync(PushSubscription subscription, string title, string body, string url, CancellationToken ct = default);
}

public interface ILearnerRepository
{
    Task<LearnerProfile?> GetProfileAsync(Guid userId, CancellationToken ct = default);
    Task UpsertProfileAsync(LearnerProfile profile, CancellationToken ct = default);

    Task<LearnerProgress> GetOrCreateProgressAsync(Guid userId, CancellationToken ct = default);
    Task<KnowledgeReadingProgress> GetOrCreateKnowledgeProgressAsync(Guid userId, CancellationToken ct = default);

    Task<List<ActiveSession>> GetActiveSessionsAsync(Guid userId, CancellationToken ct = default);
    Task<ActiveSession?> GetActiveSessionAsync(Guid userId, string lessonId, CancellationToken ct = default);
    Task UpsertActiveSessionAsync(ActiveSession session, CancellationToken ct = default);
    Task DeleteActiveSessionAsync(Guid userId, string lessonId, CancellationToken ct = default);
    Task DeleteAllActiveSessionsAsync(Guid userId, CancellationToken ct = default);

    Task SaveChangesAsync(CancellationToken ct = default);
}
