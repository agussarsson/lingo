namespace Lingo.Domain.Knowledge;

public sealed record SwedishWordEntry(
    string Id,
    string Word,
    string PartOfSpeech,
    string Meaning,
    string Example,
    string Nuance);

public sealed record GeneralFactEntry(
    string Id,
    string Category,
    string Title,
    string Body,
    string Takeaway);

public sealed record MlConceptEntry(
    int Order,
    string Id,
    string Arc,
    string Title,
    IReadOnlyList<string> BuildsOnIds,
    string Intuition,
    string MathModel,
    string InPractice);

/// <summary>
/// Zero-pressure bookmark tracking a user's reading place across the sequenced AI & Statistics notes.
/// </summary>
public sealed class KnowledgeReadingProgress
{
    public Guid UserId { get; private set; }
    public int CurrentConceptIndex { get; private set; }
    public string ReadConceptIds { get; private set; } = string.Empty;
    public DateTimeOffset UpdatedAt { get; private set; }

    private KnowledgeReadingProgress() { }

    public static KnowledgeReadingProgress Create(Guid userId) => new()
    {
        UserId = userId,
        CurrentConceptIndex = 0,
        ReadConceptIds = string.Empty,
        UpdatedAt = DateTimeOffset.UtcNow,
    };

    public HashSet<string> ParsedReadIds() =>
        string.IsNullOrWhiteSpace(ReadConceptIds)
            ? []
            : ReadConceptIds.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToHashSet(StringComparer.Ordinal);

    public bool ToggleRead(string conceptId, bool markRead, int totalConcepts)
    {
        var set = ParsedReadIds();
        if (markRead) set.Add(conceptId);
        else set.Remove(conceptId);

        ReadConceptIds = string.Join(',', set.OrderBy(x => x, StringComparer.Ordinal));

        // Gently advance bookmark to the next unread concept if the user just finished their current one
        var conceptIdx = MlConceptsCatalog.FindIndex(conceptId);
        if (markRead && conceptIdx >= 0 && conceptIdx == CurrentConceptIndex && totalConcepts > 0)
        {
            var next = FindNextUnread(conceptIdx, set, totalConcepts);
            CurrentConceptIndex = next;
        }

        UpdatedAt = DateTimeOffset.UtcNow;
        return set.Contains(conceptId);
    }

    public void SetCurrentIndex(int index, int totalConcepts)
    {
        if (totalConcepts <= 0) return;
        CurrentConceptIndex = Math.Clamp(index, 0, totalConcepts - 1);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    private static int FindNextUnread(int fromIndex, HashSet<string> readSet, int total)
    {
        for (var offset = 1; offset <= total; offset++)
        {
            var candidate = (fromIndex + offset) % total;
            if (!readSet.Contains(MlConceptsCatalog.All[candidate].Id))
                return candidate;
        }
        return Math.Min(fromIndex + 1, total - 1);
    }
}
