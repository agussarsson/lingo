namespace Lingo.Application.Abstractions;

public interface ISecurityAlertService
{
    Task RecordFailedLoginAsync(string ip, string username, string? userAgent, bool lockedOut, CancellationToken ct = default);
    Task RecordRateLimitedAsync(string ip, string endpoint, string? userAgent, CancellationToken ct = default);
    Task RecordInvalidInviteAsync(string ip, string username, string? userAgent, CancellationToken ct = default);
    Task RecordInvalidCronSecretAsync(string ip, string? userAgent, CancellationToken ct = default);
    Task RecordNewAccountAsync(string ip, string username, string? userAgent, CancellationToken ct = default);
}
