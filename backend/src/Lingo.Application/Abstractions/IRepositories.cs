using Lingo.Domain.Learner;
using Lingo.Domain.Learning;

namespace Lingo.Application.Abstractions;

public interface IClock
{
    DateOnly Today { get; }
}

public interface ILearnerRepository
{
    Task<LearnerProfile?> GetProfileAsync(Guid userId, CancellationToken ct = default);
    Task UpsertProfileAsync(LearnerProfile profile, CancellationToken ct = default);

    Task<LearnerProgress> GetOrCreateProgressAsync(Guid userId, CancellationToken ct = default);

    Task<List<ActiveSession>> GetActiveSessionsAsync(Guid userId, CancellationToken ct = default);
    Task<ActiveSession?> GetActiveSessionAsync(Guid userId, string lessonId, CancellationToken ct = default);
    Task UpsertActiveSessionAsync(ActiveSession session, CancellationToken ct = default);
    Task DeleteActiveSessionAsync(Guid userId, string lessonId, CancellationToken ct = default);
    Task DeleteAllActiveSessionsAsync(Guid userId, CancellationToken ct = default);

    Task SaveChangesAsync(CancellationToken ct = default);
}
