namespace Lingo.Domain.Curriculum;

public static class CourseIds
{
    public const string Mandarin = "zh";
    public const string French = "fr";

    public static string Normalize(string? course) =>
        string.Equals(course?.Trim(), French, StringComparison.OrdinalIgnoreCase)
            ? French
            : Mandarin;

    public static string AudioLang(string? course) =>
        Normalize(course) == French ? "fr-FR" : "zh-CN";

    public static string ReviewSessionKey(string? course) =>
        Normalize(course) == French ? "__review_fr__" : "__review__";

    public static string CourseForLesson(string lessonId) =>
        lessonId.StartsWith("fr-", StringComparison.Ordinal) ? French : Mandarin;

    public static string CourseForItemId(string itemId) =>
        itemId.StartsWith("fr:", StringComparison.Ordinal) ? French : Mandarin;

    public static string CourseForSrsKey(string srsKey) =>
        srsKey.StartsWith("fr:", StringComparison.Ordinal) ? French : Mandarin;

    public static bool IsKeyForCourse(string srsKey, string course) =>
        Normalize(course) == French
            ? srsKey.StartsWith("fr:", StringComparison.Ordinal)
            : !srsKey.StartsWith("fr:", StringComparison.Ordinal);

    public static bool IsWordKeyForCourse(string srsKey, string course) =>
        Normalize(course) == French
            ? srsKey.StartsWith("fr:w:", StringComparison.Ordinal)
            : srsKey.StartsWith("w:", StringComparison.Ordinal);

    public static bool IsSentenceKeyForCourse(string srsKey, string course) =>
        Normalize(course) == French
            ? srsKey.StartsWith("fr:s:", StringComparison.Ordinal)
            : srsKey.StartsWith("s:", StringComparison.Ordinal);

    public static string? ExtractWordItemId(string srsKey)
    {
        if (srsKey.StartsWith("fr:w:", StringComparison.Ordinal))
            return "fr:" + srsKey[5..];
        if (srsKey.StartsWith("w:", StringComparison.Ordinal))
            return srsKey[2..];
        return null;
    }

    public static string? ExtractSentenceId(string srsKey)
    {
        if (srsKey.StartsWith("fr:s:", StringComparison.Ordinal))
            return srsKey[5..];
        if (srsKey.StartsWith("s:", StringComparison.Ordinal))
            return srsKey[2..];
        return null;
    }

    public static bool IsValidSrsKey(string? srsKey)
    {
        if (string.IsNullOrWhiteSpace(srsKey) || srsKey.Length > 64)
            return false;

        var prefixLen = srsKey.StartsWith("fr:w:", StringComparison.Ordinal) || srsKey.StartsWith("fr:s:", StringComparison.Ordinal)
            ? 5
            : srsKey.StartsWith("w:", StringComparison.Ordinal) || srsKey.StartsWith("s:", StringComparison.Ordinal)
                ? 2
                : 0;

        if (prefixLen == 0 || srsKey.Length <= prefixLen)
            return false;

        for (var i = prefixLen; i < srsKey.Length; i++)
        {
            var ch = srsKey[i];
            if (!(char.IsAsciiLetterOrDigit(ch) || ch is '_' or '-' or ':'))
                return false;
        }
        return true;
    }
}
