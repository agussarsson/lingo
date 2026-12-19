using Lingo.Application.Abstractions;
using Lingo.Domain.Knowledge;
using Lingo.Domain.Learner;
using Lingo.Domain.Learning;
using Microsoft.EntityFrameworkCore;

namespace Lingo.Infrastructure.Persistence;

public sealed class LearnerRepository(LingoDbContext db) : ILearnerRepository
{
    public Task<LearnerProfile?> GetProfileAsync(Guid userId, CancellationToken ct = default) =>
        db.LearnerProfiles.FirstOrDefaultAsync(p => p.UserId == userId, ct);

    public async Task UpsertProfileAsync(LearnerProfile profile, CancellationToken ct = default)
    {
        var exists = await db.LearnerProfiles.AnyAsync(p => p.UserId == profile.UserId, ct);
        if (!exists)
            await db.LearnerProfiles.AddAsync(profile, ct);
    }

    public async Task<LearnerProgress> GetOrCreateProgressAsync(Guid userId, CancellationToken ct = default)
    {
        var progress = await db.LearnerProgresses
            .Include(p => p.Completions)
            .Include(p => p.ReviewItems)
            .FirstOrDefaultAsync(p => p.UserId == userId, ct);

        if (progress is not null)
            return progress;

        progress = LearnerProgress.Create(userId);
        await db.LearnerProgresses.AddAsync(progress, ct);
        return progress;
    }

    public async Task<KnowledgeReadingProgress> GetOrCreateKnowledgeProgressAsync(Guid userId, CancellationToken ct = default)
    {
        var existing = await db.KnowledgeReadingProgresses.FirstOrDefaultAsync(x => x.UserId == userId, ct);
        if (existing is not null)
            return existing;

        var created = KnowledgeReadingProgress.Create(userId);
        await db.KnowledgeReadingProgresses.AddAsync(created, ct);
        return created;
    }

    public Task<List<ActiveSession>> GetActiveSessionsAsync(Guid userId, CancellationToken ct = default) =>
        db.ActiveSessions.Where(s => s.UserId == userId).ToListAsync(ct);

    public Task<ActiveSession?> GetActiveSessionAsync(Guid userId, string lessonId, CancellationToken ct = default) =>
        db.ActiveSessions.FirstOrDefaultAsync(s => s.UserId == userId && s.LessonId == lessonId, ct);

    public async Task UpsertActiveSessionAsync(ActiveSession session, CancellationToken ct = default)
    {
        var exists = await db.ActiveSessions.AnyAsync(s => s.UserId == session.UserId && s.LessonId == session.LessonId, ct);
        if (!exists)
            await db.ActiveSessions.AddAsync(session, ct);
    }

    public async Task DeleteActiveSessionAsync(Guid userId, string lessonId, CancellationToken ct = default)
    {
        var existing = await db.ActiveSessions.FirstOrDefaultAsync(s => s.UserId == userId && s.LessonId == lessonId, ct);
        if (existing is not null)
            db.ActiveSessions.Remove(existing);
    }

    public async Task DeleteAllActiveSessionsAsync(Guid userId, CancellationToken ct = default)
    {
        var all = await db.ActiveSessions.Where(s => s.UserId == userId).ToListAsync(ct);
        if (all.Count > 0)
            db.ActiveSessions.RemoveRange(all);
    }

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        db.SaveChangesAsync(ct);
}
