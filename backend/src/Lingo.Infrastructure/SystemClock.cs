using Lingo.Application.Abstractions;
using Lingo.Domain.Learner;

namespace Lingo.Infrastructure;

public sealed class SystemClock : IClock
{
    public DateOnly Today => TodayIn(LearnerProfile.DefaultTimeZoneId);

    public DateOnly TodayIn(string? timeZoneId)
    {
        var local = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, ResolveZone(timeZoneId));
        return DateOnly.FromDateTime(local.DateTime);
    }

    public int CurrentHourIn(string? timeZoneId)
    {
        var local = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, ResolveZone(timeZoneId));
        return local.Hour;
    }

    private static TimeZoneInfo ResolveZone(string? timeZoneId)
    {
        if (!string.IsNullOrWhiteSpace(timeZoneId) &&
            TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId.Trim(), out var tz))
        {
            return tz;
        }

        if (TimeZoneInfo.TryFindSystemTimeZoneById(LearnerProfile.DefaultTimeZoneId, out var stockholm))
            return stockholm;

        return TimeZoneInfo.Utc;
    }
}
