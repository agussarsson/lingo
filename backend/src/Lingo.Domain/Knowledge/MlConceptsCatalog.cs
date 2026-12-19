namespace Lingo.Domain.Knowledge;

/// <summary>
/// Ground-up, bite-sized AI & Statistics refresher notes organized into 7 progressive arcs (60 notes).
/// Designed for low-pressure reading (no tests, no locks) where later notes reinforce earlier foundations.
/// </summary>
public static class MlConceptsCatalog
{
    public static readonly IReadOnlyList<MlConceptEntry> All =
        MlConceptsArcs1To4.Notes.Concat(MlConceptsArcs5To7.Notes).ToList();

    private static readonly Dictionary<string, int> IndexById =
        All.Select((c, i) => (c.Id, i)).ToDictionary(x => x.Id, x => x.i, StringComparer.Ordinal);

    public static int FindIndex(string id) =>
        IndexById.TryGetValue(id, out var idx) ? idx : -1;

    public static MlConceptEntry? FindById(string id) =>
        FindIndex(id) is >= 0 and var idx ? All[idx] : null;
}
