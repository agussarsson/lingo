namespace Lingo.Domain.Security;

/// <summary>
/// Audit log entry for security-relevant events (failed logins, lockouts, rate limits, new signups).
/// </summary>
public sealed class SecurityEvent
{
    public long Id { get; private set; }
    public string EventType { get; private set; } = string.Empty;
    public string IpAddress { get; private set; } = string.Empty;
    public string? Username { get; private set; }
    public string? UserAgent { get; private set; }
    public string Details { get; private set; } = string.Empty;
    public DateTimeOffset OccurredAt { get; private set; }

    private SecurityEvent() { }

    public SecurityEvent(string eventType, string ipAddress, string? username, string? userAgent, string details)
    {
        EventType = Truncate(eventType, 32)!;
        IpAddress = Truncate(ipAddress, 64)!;
        Username = Truncate(username, 64);
        UserAgent = Truncate(userAgent, 256);
        Details = Truncate(details, 500)!;
        OccurredAt = DateTimeOffset.UtcNow;
    }

    private static string? Truncate(string? value, int maxLength) =>
        value is not null && value.Length > maxLength ? value[..maxLength] : value;
}
