using System.Collections.Concurrent;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Lingo.Application.Abstractions;
using Lingo.Domain.Security;
using Lingo.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Lingo.Infrastructure.Security;

/// <summary>
/// Persists security audit events to PostgreSQL and sends deduplicated threat alerts via Resend (HTTPS).
/// </summary>
public sealed class SecurityAlertService(
    LingoDbContext db,
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration,
    ILogger<SecurityAlertService> logger) : ISecurityAlertService
{
    private static readonly ConcurrentDictionary<string, DateTimeOffset> Cooldowns = new();
    private static readonly TimeSpan CooldownWindow = TimeSpan.FromMinutes(15);
    private static readonly TimeSpan ThreatWindow = TimeSpan.FromMinutes(10);

    public async Task RecordFailedLoginAsync(string ip, string username, string? userAgent, bool lockedOut, CancellationToken ct = default)
    {
        var eventType = lockedOut ? "account_locked" : "login_failed";
        var details = lockedOut
            ? $"Account '{username}' was locked out after repeated failed attempts."
            : $"Failed login attempt for username '{username}'.";

        await PersistAsync(eventType, ip, username, userAgent, details, ct);

        if (lockedOut)
        {
            await SendAlertIfNotCoolingDownAsync(
                $"lockout:{username.ToLowerInvariant()}",
                $"[Lingo Security] 🔒 Account locked: {username}",
                $"Account '{username}' was locked out for 15 minutes after repeated failed logins.\n\nIP: {ip}\nUser-Agent: {userAgent ?? "unknown"}\nTime (UTC): {DateTimeOffset.UtcNow:u}",
                ct);
            return;
        }

        var since = DateTimeOffset.UtcNow - ThreatWindow;
        var recentByIp = await db.SecurityEvents.CountAsync(
            e => e.EventType == "login_failed" && e.IpAddress == ip && e.OccurredAt >= since, ct);
        var recentByUser = await db.SecurityEvents.CountAsync(
            e => e.EventType == "login_failed" && e.Username == username && e.OccurredAt >= since, ct);

        if (recentByIp >= 5 || recentByUser >= 5)
        {
            await SendAlertIfNotCoolingDownAsync(
                $"bruteforce:{ip}",
                $"[Lingo Security] 🚨 Repeated failed logins from {ip}",
                $"Detected repeated failed login attempts in the last 10 minutes.\n\nIP: {ip} ({recentByIp} attempts)\nTarget username: {username} ({recentByUser} attempts)\nUser-Agent: {userAgent ?? "unknown"}\nTime (UTC): {DateTimeOffset.UtcNow:u}",
                ct);
        }
    }

    public async Task RecordRateLimitedAsync(string ip, string endpoint, string? userAgent, CancellationToken ct = default)
    {
        await PersistAsync("rate_limited", ip, null, userAgent, $"Rate limit exceeded on {endpoint}.", ct);

        var since = DateTimeOffset.UtcNow - ThreatWindow;
        var recent = await db.SecurityEvents.CountAsync(
            e => e.EventType == "rate_limited" && e.IpAddress == ip && e.OccurredAt >= since, ct);

        if (recent >= 3)
        {
            await SendAlertIfNotCoolingDownAsync(
                $"ratelimit:{ip}",
                $"[Lingo Security] 🛡️ Rate limit abuse from {ip}",
                $"IP {ip} hit rate limits {recent} times in the last 10 minutes.\n\nLast endpoint: {endpoint}\nUser-Agent: {userAgent ?? "unknown"}\nTime (UTC): {DateTimeOffset.UtcNow:u}",
                ct);
        }
    }

    public async Task RecordInvalidInviteAsync(string ip, string username, string? userAgent, CancellationToken ct = default)
    {
        var safeUser = Sanitize(username, 64);
        var safeUa = Sanitize(userAgent, 256);
        await PersistAsync("invalid_invite", ip, safeUser, safeUa, $"Invalid invite code used while registering '{safeUser}'.", ct);

        var since = DateTimeOffset.UtcNow - ThreatWindow;
        var recent = await db.SecurityEvents.CountAsync(
            e => e.EventType == "invalid_invite" && e.IpAddress == ip && e.OccurredAt >= since, ct);

        if (recent >= 3)
        {
            await SendAlertIfNotCoolingDownAsync(
                $"invite:{ip}",
                $"[Lingo Security] 🛡️ Repeated invalid invite codes from {ip}",
                $"IP {ip} tried {recent} invalid invite codes in the last 10 minutes.\n\nLast username tried: {safeUser}\nUser-Agent: {safeUa}\nTime (UTC): {DateTimeOffset.UtcNow:u}",
                ct);
        }
    }

    public async Task RecordInvalidCronSecretAsync(string ip, string? userAgent, CancellationToken ct = default)
    {
        var safeUa = Sanitize(userAgent, 256);
        await PersistAsync("invalid_cron", ip, null, safeUa, "Unauthorized attempt to trigger /api/jobs/send-reminders.", ct);

        var since = DateTimeOffset.UtcNow - ThreatWindow;
        var recent = await db.SecurityEvents.CountAsync(
            e => e.EventType == "invalid_cron" && e.IpAddress == ip && e.OccurredAt >= since, ct);

        if (recent >= 3)
        {
            await SendAlertIfNotCoolingDownAsync(
                $"cron:{ip}",
                $"[Lingo Security] 🚨 Repeated unauthorized cron probes from {ip}",
                $"IP {ip} made {recent} unauthorized requests to /api/jobs/send-reminders in the last 10 minutes.\n\nUser-Agent: {safeUa}\nTime (UTC): {DateTimeOffset.UtcNow:u}",
                ct);
        }
    }

    public async Task RecordNewAccountAsync(string ip, string username, string? userAgent, CancellationToken ct = default)
    {
        var safeUser = Sanitize(username, 64);
        var safeUa = Sanitize(userAgent, 256);
        await PersistAsync("account_created", ip, safeUser, safeUa, $"New account '{safeUser}' registered.", ct);

        await SendAlertIfNotCoolingDownAsync(
            $"signup:{safeUser.ToLowerInvariant()}",
            $"[Lingo] 👤 New account registered: {safeUser}",
            $"A new account was created on your Lingo instance.\n\nUsername: {safeUser}\nIP: {ip}\nUser-Agent: {safeUa}\nTime (UTC): {DateTimeOffset.UtcNow:u}",
            ct);
    }

    private static string Sanitize(string? value, int maxLen)
    {
        if (string.IsNullOrWhiteSpace(value)) return "unknown";
        var cleaned = new string(value.Trim().Where(ch => !char.IsControl(ch)).ToArray());
        return cleaned.Length > maxLen ? cleaned[..maxLen] : cleaned;
    }

    private async Task PersistAsync(string eventType, string ip, string? username, string? userAgent, string details, CancellationToken ct)
    {
        try
        {
            db.SecurityEvents.Add(new SecurityEvent(eventType, ip, username, userAgent, details));
            await db.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to persist security event {EventType}", eventType);
        }
    }

    private async Task SendAlertIfNotCoolingDownAsync(string key, string subject, string body, CancellationToken ct)
    {
        var now = DateTimeOffset.UtcNow;
        if (Cooldowns.Count > 1000)
        {
            foreach (var kv in Cooldowns)
            {
                if (now - kv.Value >= CooldownWindow)
                    Cooldowns.TryRemove(kv.Key, out _);
            }
        }
        if (Cooldowns.TryGetValue(key, out var lastSent) && now - lastSent < CooldownWindow)
            return;
        Cooldowns[key] = now;

        var apiKey = configuration["SecurityAlerts:ResendApiKey"] ?? Environment.GetEnvironmentVariable("RESEND_API_KEY");
        var toEmail = configuration["SecurityAlerts:AlertEmailTo"] ?? Environment.GetEnvironmentVariable("ALERT_EMAIL_TO");
        var fromEmail = configuration["SecurityAlerts:FromEmail"]
            ?? Environment.GetEnvironmentVariable("ALERT_EMAIL_FROM")
            ?? "Lingo Security <onboarding@resend.dev>";

        if (string.IsNullOrWhiteSpace(apiKey) || string.IsNullOrWhiteSpace(toEmail))
        {
            logger.LogWarning("Security alert (email not configured): {Subject}\n{Body}", subject, body);
            return;
        }

        try
        {
            var client = httpClientFactory.CreateClient("Resend");
            using var req = new HttpRequestMessage(HttpMethod.Post, "https://api.resend.com/emails");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            req.Content = JsonContent.Create(new
            {
                from = fromEmail,
                to = new[] { toEmail },
                subject,
                text = body,
            });

            var res = await client.SendAsync(req, ct);
            if (!res.IsSuccessStatusCode)
            {
                var err = await res.Content.ReadAsStringAsync(ct);
                logger.LogWarning("Resend email alert failed ({Status}): {Error}", res.StatusCode, err);
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to send security alert email for {Subject}", subject);
        }
    }
}
