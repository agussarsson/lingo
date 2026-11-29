namespace Lingo.Domain.Curriculum;

public static class PinyinHelper
{
    private static readonly Dictionary<char, string> Table = new()
    {
        ['a'] = "aāáǎà",
        ['e'] = "eēéěè",
        ['i'] = "iīíǐì",
        ['o'] = "oōóǒò",
        ['u'] = "uūúǔù",
        ['ü'] = "üǖǘǚǜ",
    };

    private static readonly Dictionary<char, (char Base, int Tone, bool Upper)> Lookup = BuildLookup();

    private static Dictionary<char, (char Base, int Tone, bool Upper)> BuildLookup()
    {
        var map = new Dictionary<char, (char, int, bool)>();
        foreach (var (baseChar, row) in Table)
        {
            for (var tone = 0; tone < row.Length; tone++)
            {
                var ch = row[tone];
                map[ch] = (baseChar, tone, false);
                map[char.ToUpperInvariant(ch)] = (baseChar, tone, true);
            }
        }
        return map;
    }

    private static char CharFor(char baseChar, int tone, bool upper)
    {
        var ch = Table[baseChar][tone];
        return upper ? char.ToUpperInvariant(ch) : ch;
    }

    public sealed record ToneMark(int Index, char Base, int Tone, bool Upper);

    public static List<ToneMark> GetToneMarks(string pinyin)
    {
        var marks = new List<ToneMark>();
        for (var i = 0; i < pinyin.Length; i++)
        {
            if (Lookup.TryGetValue(pinyin[i], out var info) && info.Tone > 0)
                marks.Add(new ToneMark(i, info.Base, info.Tone, info.Upper));
        }
        return marks;
    }

    public static List<int> GetToneNumbers(string pinyin) =>
        GetToneMarks(pinyin).Select(m => m.Tone).ToList();

    public static string StripTones(string pinyin)
    {
        var chars = pinyin.ToCharArray();
        for (var i = 0; i < chars.Length; i++)
        {
            if (Lookup.TryGetValue(chars[i], out var info))
                chars[i] = info.Upper ? char.ToUpperInvariant(info.Base) : info.Base;
        }
        return new string(chars);
    }

    public static List<string> GenerateToneVariants(string pinyin, int count = 3, Random? rng = null)
    {
        rng ??= Random.Shared;
        var marks = GetToneMarks(pinyin);
        if (marks.Count == 0) return [];

        var single = new HashSet<string>();
        foreach (var m in marks)
        {
            for (var t = 1; t <= 4; t++)
            {
                if (t == m.Tone) continue;
                var chars = pinyin.ToCharArray();
                chars[m.Index] = CharFor(m.Base, t, m.Upper);
                single.Add(new string(chars));
            }
        }

        var list = single.OrderBy(_ => rng.Next()).ToList();
        if (marks.Count > 1)
        {
            var chars = pinyin.ToCharArray();
            foreach (var m in marks)
            {
                var others = new[] { 1, 2, 3, 4 }.Where(t => t != m.Tone).ToArray();
                chars[m.Index] = CharFor(m.Base, others[rng.Next(others.Length)], m.Upper);
            }
            list.Insert(Math.Min(1, list.Count), new string(chars));
        }

        return list.Distinct().Where(v => v != pinyin).Take(count).ToList();
    }
}
