using System.Net;
using System.Text.Json;
using Lib.Net.Http.WebPush;
using Lib.Net.Http.WebPush.Authentication;
using Lingo.Application.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using DomainPushSubscription = Lingo.Domain.Notifications.PushSubscription;

namespace Lingo.Infrastructure.Notifications;

public sealed class WebPushNotificationService(
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration,
    ILogger<WebPushNotificationService> logger) : IPushNotificationService
{
    public string? PublicKey =>
        Normalize(configuration["WebPush:PublicKey"] ?? Environment.GetEnvironmentVariable("VAPID_PUBLIC_KEY"));

    private string? PrivateKey =>
        Normalize(configuration["WebPush:PrivateKey"] ?? Environment.GetEnvironmentVariable("VAPID_PRIVATE_KEY"));

    /// <summary>
    /// Apple APNs (web.push.apple.com) strictly rejects localhost subjects (403 BadJwtToken).
    /// Prefer explicit VAPID_SUBJECT, then mailto:{ALERT_EMAIL_TO}, then a valid HTTPS project URL.
    /// </summary>
    private string Subject
    {
        get
        {
            var explicitSub = Normalize(configuration["WebPush:Subject"] ?? Environment.GetEnvironmentVariable("VAPID_SUBJECT"));
            if (explicitSub is not null && !explicitSub.Contains("localhost", StringComparison.OrdinalIgnoreCase))
                return explicitSub;

            var alertEmail = Normalize(configuration["SecurityAlerts:AlertEmailTo"] ?? Environment.GetEnvironmentVariable("ALERT_EMAIL_TO"));
            if (alertEmail is not null && alertEmail.Contains('@') && !alertEmail.EndsWith("@localhost", StringComparison.OrdinalIgnoreCase))
                return $"mailto:{alertEmail}";

            return "https://github.com/agussarsson/lingo";
        }
    }

    public bool IsConfigured => !string.IsNullOrEmpty(PublicKey) && !string.IsNullOrEmpty(PrivateKey);

    public async Task<PushDeliveryResult> SendAsync(
        DomainPushSubscription subscription,
        string title,
        string body,
        string url,
        CancellationToken ct = default)
    {
        if (!IsConfigured)
        {
            logger.LogWarning("Web Push is not configured (missing VAPID_PUBLIC_KEY / VAPID_PRIVATE_KEY).");
            return PushDeliveryResult.Failed;
        }

        if (!DomainPushSubscription.IsAllowedEndpoint(subscription.Endpoint))
        {
            logger.LogWarning("Blocked Web Push send to non-allowlisted endpoint for user {UserId}", subscription.UserId);
            return PushDeliveryResult.Failed;
        }

        try
        {
            var httpClient = httpClientFactory.CreateClient("WebPush");
            var pushClient = new PushServiceClient(httpClient)
            {
                DefaultAuthentication = new VapidAuthentication(PublicKey!, PrivateKey!)
                {
                    Subject = Subject,
                },
            };

            var target = new Lib.Net.Http.WebPush.PushSubscription
            {
                Endpoint = subscription.Endpoint,
                Keys = new Dictionary<string, string>
                {
                    ["p256dh"] = subscription.P256dh,
                    ["auth"] = subscription.Auth,
                },
            };

            var payload = JsonSerializer.Serialize(new { title, body, url });
            var message = new PushMessage(payload)
            {
                Urgency = PushMessageUrgency.Normal,
                TimeToLive = 3600,
            };

            await pushClient.RequestPushMessageDeliveryAsync(target, message, ct);
            return PushDeliveryResult.Sent;
        }
        catch (PushServiceClientException ex) when (ex.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Gone)
        {
            logger.LogInformation("Removing expired push subscription ({Status}) for user {UserId}", ex.StatusCode, subscription.UserId);
            return PushDeliveryResult.Expired;
        }
        catch (PushServiceClientException ex)
        {
            logger.LogWarning(ex, "Web Push rejected ({Status}) for user {UserId}: {Body}", ex.StatusCode, subscription.UserId, ex.Message);
            return PushDeliveryResult.Failed;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to send Web Push notification for user {UserId}", subscription.UserId);
            return PushDeliveryResult.Failed;
        }
    }

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
