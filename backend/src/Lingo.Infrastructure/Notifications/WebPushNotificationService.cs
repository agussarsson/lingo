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

    private string Subject =>
        Normalize(configuration["WebPush:Subject"] ?? Environment.GetEnvironmentVariable("VAPID_SUBJECT"))
        ?? "mailto:lingo@localhost";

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
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to send Web Push notification for user {UserId}", subscription.UserId);
            return PushDeliveryResult.Failed;
        }
    }

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
