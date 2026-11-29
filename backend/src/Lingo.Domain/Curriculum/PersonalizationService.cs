using System.Text;
using System.Text.RegularExpressions;
using Lingo.Domain.Learner;

namespace Lingo.Domain.Curriculum;

public sealed record ResolvedItem(
    string Id,
    string Kind,
    string Pinyin,
    string Hanzi,
    string English,
    string EnglishInSentence,
    bool Personal,
    bool NoQuiz = false,
    string? Note = null,
    string? Emoji = null);

public sealed record ResolvedToken(
    string? Id,
    string Pinyin,
    string Hanzi,
    string? English,
    bool IsPunctuation,
    bool Personal);

public sealed record ResolvedSentence(
    string Id,
    IReadOnlyList<ResolvedToken> Tokens,
    IReadOnlyList<ResolvedToken> Words,
    string English,
    string? Literal,
    string Text,
    string Hanzi,
    bool Personal);

/// <summary>
/// Domain service that turns curriculum templates and personal slots into concrete pinyin items and sentences.
/// </summary>
public static partial class PersonalizationService
{
    private static readonly Dictionary<string, string> PunctHanzi = new()
    {
        [","] = "，",
        ["."] = "。",
        ["!"] = "！",
        ["?"] = "？",
    };

    private static readonly HashSet<string> PersonalKinds = ["country", "nat", "job", "hobby", "self"];

    public static ResolvedItem? GetItem(string id, LearnerProfile profile)
    {
        var sep = id.IndexOf(':');
        var kind = sep == -1 ? "core" : id[..sep];
        var key = sep == -1 ? id : id[(sep + 1)..];
        var personal = PersonalKinds.Contains(kind);

        return kind switch
        {
            "core" when VocabLibrary.Core.TryGetValue(key, out var v) =>
                new(id, kind, v.Pinyin, v.Hanzi, v.English, v.English, false, false, v.Note),
            "country" when VocabLibrary.Countries.TryGetValue(key, out var c) =>
                new(id, kind, c.Pinyin, c.Hanzi, c.English, c.English, personal),
            "nat" when VocabLibrary.Countries.TryGetValue(key, out var c) =>
                new(id, kind, $"{c.Pinyin}rén", $"{c.Hanzi}人", $"{c.Demonym} (person)", c.Demonym, personal,
                    Note: $"{c.Pinyin} ({c.English}) + rén (person) = {c.Demonym}."),
            "job" when VocabLibrary.Occupations.TryGetValue(key, out var j) =>
                new(id, kind, j.Pinyin, j.Hanzi, j.English, WithArticle(j.English), personal),
            "hobby" when VocabLibrary.Hobbies.TryGetValue(key, out var h) =>
                new(id, kind, h.Pinyin, h.Hanzi, h.English, h.English, personal, Emoji: h.Emoji),
            "self" when key == "name" && !string.IsNullOrWhiteSpace(profile.FirstName) =>
                new(id, kind, profile.FirstName, profile.FirstName, "your name", profile.FirstName, true, NoQuiz: true,
                    Note: "Names stay as they are — just say yours!"),
            "self" when key == "city" && !string.IsNullOrWhiteSpace(profile.City) =>
                new(id, kind, profile.City!, profile.City!, "your city", profile.City!, true, NoQuiz: true,
                    Note: "City names you use every day can stay as they are."),
            _ => null
        };
    }

    public static string? ResolveSlot(string slot, LearnerProfile profile)
    {
        var otherCountry = profile.CountryCode == "china" ? "usa" : "china";
        return slot switch
        {
            "name" => "self:name",
            "country" => $"country:{profile.CountryCode}",
            "nationality" => $"nat:{profile.CountryCode}",
            "otherCountry" => $"country:{otherCountry}",
            "otherNationality" => $"nat:{otherCountry}",
            "home" => !string.IsNullOrWhiteSpace(profile.City) ? "self:city" : $"country:{profile.CountryCode}",
            "occupation" => $"job:{profile.OccupationCode}",
            "hobby1" => profile.HobbyCodes.Count > 0 ? $"hobby:{profile.HobbyCodes[0]}" : null,
            "hobby2" => profile.HobbyCodes.Count > 1 ? $"hobby:{profile.HobbyCodes[1]}" : null,
            "hobby3" => profile.HobbyCodes.Count > 2 ? $"hobby:{profile.HobbyCodes[2]}" : null,
            "dislike" => PickDislike(profile),
            _ => null
        };
    }

    private static string PickDislike(LearnerProfile profile)
    {
        var pick = VocabLibrary.DislikeOrder.FirstOrDefault(h => !profile.HobbyCodes.Contains(h))
            ?? VocabLibrary.Hobbies.Keys.First(h => !profile.HobbyCodes.Contains(h));
        return $"hobby:{pick}";
    }

    public static string? ResolveRef(string reference, LearnerProfile profile)
    {
        var match = SlotRegex().Match(reference);
        return match.Success ? ResolveSlot(match.Groups[1].Value, profile) : reference;
    }

    public static string? FillTemplate(string? template, LearnerProfile profile)
    {
        if (string.IsNullOrEmpty(template)) return template;
        return InlineSlotRegex().Replace(template, m =>
        {
            var id = ResolveSlot(m.Groups[1].Value, profile);
            var item = id is not null ? GetItem(id, profile) : null;
            return item?.EnglishInSentence ?? m.Value;
        });
    }

    public static string FormatPinyin(IReadOnlyList<ResolvedToken> tokens)
    {
        var sb = new StringBuilder();
        var capitalise = true;
        foreach (var t in tokens)
        {
            if (t.IsPunctuation)
            {
                sb.Append(t.Pinyin);
                capitalise = t.Pinyin is "." or "!" or "?";
                continue;
            }
            var word = capitalise && t.Pinyin.Length > 0
                ? char.ToUpperInvariant(t.Pinyin[0]) + t.Pinyin[1..]
                : t.Pinyin;
            capitalise = false;
            if (sb.Length > 0) sb.Append(' ');
            sb.Append(word);
        }
        return sb.ToString();
    }

    public static ResolvedSentence? ResolveSentence(SentenceTemplate template, LearnerProfile profile)
    {
        var tokens = new List<ResolvedToken>(template.Tokens.Count);
        foreach (var t in template.Tokens)
        {
            if (PunctHanzi.TryGetValue(t.Ref, out var punctH))
            {
                tokens.Add(new(null, t.Ref, punctH, null, IsPunctuation: true, Personal: false));
                continue;
            }
            var id = ResolveRef(t.Ref, profile);
            var item = id is not null ? GetItem(id, profile) : null;
            if (item is null) return null;
            tokens.Add(new(item.Id, t.PinyinOverride ?? item.Pinyin, item.Hanzi, item.English, IsPunctuation: false, item.Personal));
        }

        var words = tokens.Where(t => !t.IsPunctuation).ToList();
        return new ResolvedSentence(
            template.Id,
            tokens,
            words,
            FillTemplate(template.EnglishTemplate, profile) ?? string.Empty,
            FillTemplate(template.LiteralTemplate, profile),
            FormatPinyin(tokens),
            string.Concat(tokens.Select(t => t.Hanzi)),
            tokens.Any(t => t.Personal));
    }

    public static List<ResolvedItem> AlternativesFor(ResolvedItem item, LearnerProfile profile, int count = 3, Random? rng = null)
    {
        rng ??= Random.Shared;
        IEnumerable<string> keys = item.Kind switch
        {
            "country" or "nat" => VocabLibrary.Countries.Keys,
            "job" => VocabLibrary.Occupations.Keys,
            "hobby" => VocabLibrary.Hobbies.Keys,
            _ => []
        };

        return keys
            .Select(k => $"{item.Kind}:{k}")
            .Where(id => id != item.Id)
            .OrderBy(_ => rng.Next())
            .Take(count)
            .Select(id => GetItem(id, profile))
            .Where(x => x is not null)
            .Cast<ResolvedItem>()
            .ToList();
    }

    public static List<ResolvedItem> AllCoreItems(LearnerProfile profile) =>
        VocabLibrary.Core.Keys.Select(k => GetItem(k, profile)!).ToList();

    public static List<ResolvedSentence> IntroductionLines(LearnerProfile profile)
    {
        var final = CurriculumCatalog.Lessons.FirstOrDefault(l => l.IsIntroSummary);
        if (final is null) return [];
        return final.Sentences.Take(5)
            .Select(s => ResolveSentence(s, profile))
            .Where(s => s is not null)
            .Cast<ResolvedSentence>()
            .ToList();
    }

    private static string WithArticle(string word) =>
        ("aeiouAEIOU".Contains(word[0]) ? "an " : "a ") + word;

    [GeneratedRegex(@"^\{(\w+)\}$")]
    private static partial Regex SlotRegex();

    [GeneratedRegex(@"\{(\w+)\}")]
    private static partial Regex InlineSlotRegex();
}
