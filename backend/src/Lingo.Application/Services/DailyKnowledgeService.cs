using Lingo.Application.Abstractions;
using Lingo.Application.Contracts;
using Lingo.Domain.Common;
using Lingo.Domain.Knowledge;

namespace Lingo.Application.Services;

public sealed class DailyKnowledgeService(ILearnerRepository repo, IClock clock)
{
    public async Task<DailyKnowledgeResponse> GetDailyAsync(
        Guid userId,
        int wordOffset = 0,
        int factOffset = 0,
        int? conceptIndex = null,
        CancellationToken ct = default)
    {
        var profile = await repo.GetProfileAsync(userId, ct);
        var today = clock.TodayIn(profile?.TimeZoneId);
        var reading = await repo.GetOrCreateKnowledgeProgressAsync(userId, ct);
        await repo.SaveChangesAsync(ct);

        return BuildResponse(today, reading, wordOffset, factOffset, conceptIndex);
    }

    public async Task<DailyKnowledgeResponse> UpdateConceptStateAsync(
        Guid userId,
        UpdateConceptStateRequest req,
        int wordOffset = 0,
        int factOffset = 0,
        CancellationToken ct = default)
    {
        var profile = await repo.GetProfileAsync(userId, ct);
        var today = clock.TodayIn(profile?.TimeZoneId);
        var reading = await repo.GetOrCreateKnowledgeProgressAsync(userId, ct);
        var total = MlConceptsCatalog.All.Count;

        if (!string.IsNullOrWhiteSpace(req.ConceptId))
        {
            if (MlConceptsCatalog.FindIndex(req.ConceptId) < 0)
                throw new DomainException("concept_not_found", $"Concept '{req.ConceptId}' does not exist.");

            if (req.MarkRead.HasValue)
                reading.ToggleRead(req.ConceptId, req.MarkRead.Value, total);
        }

        if (req.SetCurrentIndex.HasValue)
            reading.SetCurrentIndex(req.SetCurrentIndex.Value, total);

        await repo.SaveChangesAsync(ct);
        return BuildResponse(today, reading, wordOffset, factOffset, null);
    }

    private static DailyKnowledgeResponse BuildResponse(
        DateOnly today,
        KnowledgeReadingProgress reading,
        int wordOffset,
        int factOffset,
        int? conceptIndexOverride)
    {
        var words = SwedishWordsCatalog.All;
        var wordIdx = PositiveMod(today.DayNumber + wordOffset, words.Count);
        var w = words[wordIdx];
        var wordDto = new SwedishWordDto(w.Id, w.Word, w.PartOfSpeech, w.Meaning, w.Example, w.Nuance, wordIdx, words.Count);

        var facts = GeneralFactsCatalog.All;
        var factIdx = PositiveMod(today.DayNumber + factOffset, facts.Count);
        var f = facts[factIdx];
        var factDto = new GeneralFactDto(f.Id, f.Category, f.Title, f.Body, f.Takeaway, factIdx, facts.Count);

        var concepts = MlConceptsCatalog.All;
        var readSet = reading.ParsedReadIds();
        var activeIdx = Math.Clamp(conceptIndexOverride ?? reading.CurrentConceptIndex, 0, concepts.Count - 1);
        var c = concepts[activeIdx];

        var buildsOn = c.BuildsOnIds
            .Select(id => (Idx: MlConceptsCatalog.FindIndex(id), Item: MlConceptsCatalog.FindById(id)))
            .Where(x => x.Item is not null && x.Idx >= 0)
            .Select(x => new MlConceptRefDto(x.Item!.Id, x.Item.Order, x.Item.Title, x.Idx))
            .ToList();

        var activeConceptDto = new MlConceptDto(
            c.Order, c.Id, c.Arc, c.Title, buildsOn, c.Intuition, c.MathModel, c.InPractice,
            readSet.Contains(c.Id), activeIdx);

        var summaries = concepts
            .Select((item, idx) => new MlConceptSummaryDto(item.Order, item.Id, item.Arc, item.Title, readSet.Contains(item.Id), idx))
            .ToList();

        return new DailyKnowledgeResponse(
            today,
            wordDto,
            factDto,
            activeConceptDto,
            reading.CurrentConceptIndex,
            readSet.Count(id => MlConceptsCatalog.FindIndex(id) >= 0),
            concepts.Count,
            summaries);
    }

    private static int PositiveMod(int value, int modulus)
    {
        var r = value % modulus;
        return r < 0 ? r + modulus : r;
    }
}
