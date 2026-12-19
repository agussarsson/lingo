using Lingo.Domain.Common;

namespace Lingo.Domain.Notifications;

/// <summary>
/// Stores a browser/PWA Web Push subscription and the user's preferred daily reminder hours (local time).
/// </summary>
public sealed class PushSubscription
{
    public const int MinReminderHour = 15;
    public const int MaxReminderHour = 23;
    public static readonly int[] DefaultReminderHours = [15, 20, 22, 23];

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Endpoint { get; private set; } = string.Empty;
    public string P256dh { get; private set; } = string.Empty;
    public string Auth { get; private set; } = string.Empty;
    public string ReminderHours { get; private set; } = "15,20,22,23";
    public DateOnly? LastNotifiedDate { get; private set; }
    public int? LastNotifiedHour { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private PushSubscription() { } // EF Core

    public static PushSubscription Create(
        Guid userId,
        string endpoint,
        string p256dh,
        string auth,
        IEnumerable<int>? reminderHours = null)
    {
        var sub = new PushSubscription
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CreatedAt = DateTimeOffset.UtcNow,
        };
        sub.UpdateKeys(endpoint, p256dh, auth);
        sub.SetReminderHours(reminderHours ?? DefaultReminderHours);
        return sub;
    }

    public void UpdateKeys(string endpoint, string p256dh, string auth)
    {
        var cleanEndpoint = endpoint?.Trim() ?? string.Empty;
        if (!IsAllowedEndpoint(cleanEndpoint))
        {
            throw new DomainException("invalid_push_endpoint", "Push endpoint must be a valid HTTPS Web Push provider URL.");
        }

        if (string.IsNullOrWhiteSpace(p256dh) || p256dh.Length > 256 || string.IsNullOrWhiteSpace(auth) || auth.Length > 128)
            throw new DomainException("invalid_push_keys", "Push encryption keys are invalid.");

        Endpoint = cleanEndpoint;
        P256dh = p256dh.Trim();
        Auth = auth.Trim();
    }

    public static bool IsAllowedEndpoint(string? endpoint)
    {
        var cleanEndpoint = endpoint?.Trim() ?? string.Empty;
        return Uri.TryCreate(cleanEndpoint, UriKind.Absolute, out var uri)
            && uri.Scheme == Uri.UriSchemeHttps
            && uri.IsDefaultPort
            && cleanEndpoint.Length <= 2048
            && IsAllowedPushHost(uri.Host);
    }

    private static bool IsAllowedPushHost(string host)
    {
        var h = host.ToLowerInvariant();
        return h == "web.push.apple.com" || h.EndsWith(".push.apple.com", StringComparison.Ordinal) ||
               h == "fcm.googleapis.com" ||
               h == "updates.push.services.mozilla.com" || h.EndsWith(".push.services.mozilla.com", StringComparison.Ordinal) ||
               h.EndsWith(".notify.windows.com", StringComparison.Ordinal);
    }

    public void SetReminderHours(IEnumerable<int> hours)
    {
        var normalized = hours
            .Where(h => h is >= MinReminderHour and <= MaxReminderHour)
            .Distinct()
            .OrderBy(h => h)
            .ToArray();

        ReminderHours = string.Join(",", normalized);
    }

    public IReadOnlyList<int> ParsedReminderHours()
    {
        if (string.IsNullOrWhiteSpace(ReminderHours))
            return [];

        return ReminderHours
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(s => int.TryParse(s, out var h) ? h : -1)
            .Where(h => h is >= MinReminderHour and <= MaxReminderHour)
            .Distinct()
            .OrderBy(h => h)
            .ToList();
    }

    /// <summary>
    /// Returns the latest enabled reminder hour &lt;= localHour that has not yet been notified today,
    /// so slightly delayed cron triggers still deliver the missed reminder cleanly without duplicating.
    /// </summary>
    public int? PendingReminderHour(DateOnly localDate, int localHour)
    {
        var dueHours = ParsedReminderHours().Where(h => h <= localHour).ToList();
        if (dueHours.Count == 0)
            return null;

        var latestDue = dueHours[^1];
        if (LastNotifiedDate == localDate && LastNotifiedHour >= latestDue)
            return null;

        return latestDue;
    }

    public bool ShouldNotifyAt(DateOnly localDate, int localHour) =>
        PendingReminderHour(localDate, localHour) is not null;

    public void MarkNotified(DateOnly localDate, int localHour)
    {
        LastNotifiedDate = localDate;
        LastNotifiedHour = localHour;
    }
}
