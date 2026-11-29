namespace Lingo.Domain.Curriculum;

public sealed record NumberPinyin(string Pinyin, string Hanzi);

/// <summary>
/// Converts integers 0–99 and calendar dates into Mandarin pinyin + hidden hanzi for TTS.
/// </summary>
public static class ChineseNumberConverter
{
    private static readonly (string Pinyin, string Hanzi)[] Digits =
    [
        ("líng", "零"),
        ("yī", "一"),
        ("èr", "二"),
        ("sān", "三"),
        ("sì", "四"),
        ("wǔ", "五"),
        ("liù", "六"),
        ("qī", "七"),
        ("bā", "八"),
        ("jiǔ", "九"),
    ];

    private static readonly string[] EnglishMonths =
    [
        "", "January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December",
    ];

    public static NumberPinyin ToChinese(int number)
    {
        var n = Math.Clamp(number, 0, 99);
        if (n < 10) return new(Digits[n].Pinyin, Digits[n].Hanzi);
        if (n == 10) return new("shí", "十");

        var tens = n / 10;
        var ones = n % 10;

        if (tens == 1)
        {
            var sep = ones == 2 ? "'" : ""; // shí'èr avoids syllable ambiguity
            return new($"shí{sep}{Digits[ones].Pinyin}", $"十{Digits[ones].Hanzi}");
        }

        if (ones == 0)
            return new($"{Digits[tens].Pinyin}shí", $"{Digits[tens].Hanzi}十");

        var onesSep = ones == 2 ? "'" : "";
        return new(
            $"{Digits[tens].Pinyin}shí{onesSep}{Digits[ones].Pinyin}",
            $"{Digits[tens].Hanzi}十{Digits[ones].Hanzi}");
    }

    public static (string Pinyin, string Hanzi, string English) Month(int month)
    {
        var m = Math.Clamp(month, 1, 12);
        var num = ToChinese(m);
        return ($"{num.Pinyin} yuè", $"{num.Hanzi}月", EnglishMonths[m]);
    }

    public static (string Pinyin, string Hanzi, string English) DayOfMonth(int day)
    {
        var d = Math.Clamp(day, 1, 31);
        var num = ToChinese(d);
        return ($"{num.Pinyin} hào", $"{num.Hanzi}号", Ordinal(d));
    }

    public static (string Pinyin, string Hanzi, string English) Birthday(DateOnly birthday)
    {
        var m = Month(birthday.Month);
        var d = DayOfMonth(birthday.Day);
        return ($"{m.Pinyin} {d.Pinyin}", $"{m.Hanzi}{d.Hanzi}", $"{m.English} {birthday.Day}");
    }

    private static string Ordinal(int d) =>
        (d % 100) is 11 or 12 or 13
            ? $"the {d}th"
            : (d % 10) switch
            {
                1 => $"the {d}st",
                2 => $"the {d}nd",
                3 => $"the {d}rd",
                _ => $"the {d}th",
            };
}
