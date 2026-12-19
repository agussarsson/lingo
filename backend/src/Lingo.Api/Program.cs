using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.RateLimiting;
using FluentValidation;
using Lingo.Application.Abstractions;
using Lingo.Application.Contracts;
using Lingo.Application.Services;
using Lingo.Application.Validators;
using Lingo.Domain.Common;
using Lingo.Domain.Notifications;
using Lingo.Infrastructure;
using Lingo.Infrastructure.Persistence;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(k =>
{
    k.AddServerHeader = false;
    k.Limits.MaxRequestBodySize = 512 * 1024; // 512 KB cap against oversized JSON DoS payloads
});

builder.Services.AddLingoInfrastructure(builder.Configuration, isProduction: builder.Environment.IsProduction());
builder.Services.AddValidatorsFromAssemblyContaining<AuthRequestValidator>();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

builder.Services.Configure<ForwardedHeadersOptions>(opt =>
{
    opt.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    opt.ForwardLimit = 1;
    opt.KnownNetworks.Clear();
    opt.KnownProxies.Clear();
});

builder.Services.AddRateLimiter(opt =>
{
    opt.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    opt.OnRejected = async (context, ct) =>
    {
        var ip = ClientIp(context.HttpContext);
        var ua = context.HttpContext.Request.Headers.UserAgent.ToString();
        var alerts = context.HttpContext.RequestServices.GetService<ISecurityAlertService>();
        if (alerts is not null)
            await alerts.RecordRateLimitedAsync(ip, context.HttpContext.Request.Path, ua, ct);

        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        await context.HttpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = StatusCodes.Status429TooManyRequests,
            Title = "rate_limited",
            Detail = "Too many attempts. Please wait a few minutes and try again.",
        }, ct);
    };

    opt.GlobalLimiter = PartitionedRateLimiter.CreateChained(
        PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
            RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: ClientIp(httpContext),
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 180,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                })),
        PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
        {
            var path = httpContext.Request.Path.Value;
            var isAuthMutation = HttpMethods.IsPost(httpContext.Request.Method) &&
                (string.Equals(path, "/api/auth/login", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(path, "/api/auth/register", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(path, "/api/auth/change-password", StringComparison.OrdinalIgnoreCase));

            return isAuthMutation
                ? RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: "global-auth",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 120,
                        Window = TimeSpan.FromMinutes(5),
                        QueueLimit = 0,
                    })
                : RateLimitPartition.GetNoLimiter("none");
        }));

    opt.AddPolicy("auth", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: ClientIp(httpContext),
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 12,
                Window = TimeSpan.FromMinutes(5),
                QueueLimit = 0,
            }));
});

var app = builder.Build();

app.UseForwardedHeaders();

// Auto-apply EF migrations for relational databases (PostgreSQL in dev & prod)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LingoDbContext>();
    if (db.Database.IsRelational())
        await db.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseHsts();
}

// Security headers + API cache control + defense-in-depth CSRF origin check
app.Use(async (ctx, next) =>
{
    ctx.Response.Headers["X-Content-Type-Options"] = "nosniff";
    ctx.Response.Headers["X-Frame-Options"] = "DENY";
    ctx.Response.Headers["Referrer-Policy"] = "same-origin";
    ctx.Response.Headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
    ctx.Response.Headers["Content-Security-Policy"] =
        "default-src 'self'; " +
        "script-src 'self'; " +
        "style-src 'self' 'unsafe-inline' https://fonts.googleapis.com; " +
        "font-src 'self' https://fonts.gstatic.com; " +
        "img-src 'self' data:; " +
        "connect-src 'self'; " +
        "worker-src 'self'; " +
        "object-src 'none'; " +
        "form-action 'self'; " +
        "base-uri 'self'; frame-ancestors 'none'";

    var isApi = ctx.Request.Path.StartsWithSegments("/api");
    if (isApi)
    {
        ctx.Response.Headers["Cache-Control"] = "no-store";

        var isMutation = HttpMethods.IsPost(ctx.Request.Method) ||
                         HttpMethods.IsPut(ctx.Request.Method) ||
                         HttpMethods.IsPatch(ctx.Request.Method) ||
                         HttpMethods.IsDelete(ctx.Request.Method);
        if (isMutation)
        {
            var fetchSite = ctx.Request.Headers["Sec-Fetch-Site"].ToString();
            if (string.Equals(fetchSite, "cross-site", StringComparison.OrdinalIgnoreCase))
            {
                ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
                await ctx.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Status = StatusCodes.Status403Forbidden,
                    Title = "csrf_blocked",
                    Detail = "Cross-site requests are not allowed.",
                });
                return;
            }

            var origin = ctx.Request.Headers.Origin.ToString();
            if (!string.IsNullOrEmpty(origin) &&
                (!Uri.TryCreate(origin, UriKind.Absolute, out var originUri) ||
                 !string.Equals(originUri.Authority, ctx.Request.Host.Value, StringComparison.OrdinalIgnoreCase)))
            {
                ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
                await ctx.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Status = StatusCodes.Status403Forbidden,
                    Title = "csrf_blocked",
                    Detail = "Cross-origin requests are not allowed.",
                });
                return;
            }
        }
    }

    await next();
});

// Global exception handling: map DomainException to 400/404/409 ProblemDetails
app.UseExceptionHandler(errApp =>
{
    errApp.Run(async ctx =>
    {
        var ex = ctx.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;
        if (ex is DomainException dex)
        {
            var status = dex.Code switch
            {
                "lesson_not_found" or "concept_not_found" => StatusCodes.Status404NotFound,
                "lesson_locked" or "review_required" or "profile_required" => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status400BadRequest,
            };
            ctx.Response.StatusCode = status;
            await ctx.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = status,
                Title = dex.Code,
                Detail = dex.Message,
            });
            return;
        }

        ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await ctx.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "internal_error",
            Detail = "An unexpected error occurred.",
        });
    });
});

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

var api = app.MapGroup("/api");

api.MapGet("/health", () => Results.Ok(new { ok = true }));

api.MapGet("/catalog/options", () => Results.Ok(LearningAppService.GetProfileOptions()));

// ---------------- Auth ----------------
var auth = api.MapGroup("/auth");

auth.MapGet("/config", (IConfiguration config) =>
{
    var inviteCode = GetInviteCode(config);
    return Results.Ok(new AuthConfigResponse(!string.IsNullOrWhiteSpace(inviteCode)));
});

auth.MapPost("/register", async (
    AuthRequest req,
    HttpContext http,
    IConfiguration config,
    IValidator<AuthRequest> validator,
    UserManager<ApplicationUser> users,
    SignInManager<ApplicationUser> signIn,
    ISecurityAlertService alerts,
    CancellationToken ct) =>
{
    var validation = await validator.ValidateAsync(req, ct);
    if (!validation.IsValid)
        return Results.ValidationProblem(validation.ToDictionary());

    var ip = ClientIp(http);
    var ua = http.Request.Headers.UserAgent.ToString();
    var username = req.Username.Trim();

    var requiredInvite = GetInviteCode(config);
    if (!string.IsNullOrWhiteSpace(requiredInvite))
    {
        var supplied = req.InviteCode?.Trim() ?? string.Empty;
        if (!FixedTimeEquals(supplied, requiredInvite))
        {
            await alerts.RecordInvalidInviteAsync(ip, username, ua, ct);
            return Results.Json(new ProblemDetails
            {
                Status = StatusCodes.Status403Forbidden,
                Title = "invalid_invite",
                Detail = "A valid invite code is required to create an account.",
            }, statusCode: StatusCodes.Status403Forbidden);
        }
    }

    var existing = await users.FindByNameAsync(username);
    if (existing is not null)
        return Results.Conflict(new ProblemDetails { Status = 409, Title = "username_taken", Detail = "That username is already taken." });

    var user = new ApplicationUser { Id = Guid.NewGuid(), UserName = username };
    var result = await users.CreateAsync(user, req.Password);
    if (!result.Succeeded)
        return Results.BadRequest(new ProblemDetails
        {
            Status = 400,
            Title = "registration_failed",
            Detail = string.Join(" ", result.Errors.Select(e => e.Description))
        });

    await alerts.RecordNewAccountAsync(ip, username, ua, ct);
    await signIn.SignInAsync(user, isPersistent: true);
    return Results.Created("/api/auth/me", new MeResponse(user.Id, user.UserName!, false, null));
}).RequireRateLimiting("auth");

var dummyUser = new ApplicationUser { Id = Guid.Empty, UserName = "__dummy__" };
var dummyPasswordHash = new PasswordHasher<ApplicationUser>().HashPassword(dummyUser, "dummy_constant_time_padding_value");

auth.MapPost("/login", async (
    AuthRequest req,
    HttpContext http,
    UserManager<ApplicationUser> users,
    SignInManager<ApplicationUser> signIn,
    IPasswordHasher<ApplicationUser> passwordHasher,
    LearningAppService learning,
    ISecurityAlertService alerts,
    CancellationToken ct) =>
{
    var username = req.Username?.Trim() ?? string.Empty;
    var password = req.Password ?? string.Empty;
    if (string.IsNullOrEmpty(username) || username.Length > 64 || string.IsNullOrEmpty(password) || password.Length > 200)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["credentials"] = ["Please enter a valid username and password."]
        });
    }

    var ip = ClientIp(http);
    var ua = http.Request.Headers.UserAgent.ToString();

    var user = await users.FindByNameAsync(username);
    if (user is null)
    {
        // Constant-time PBKDF2 work so invalid usernames cannot be distinguished by response timing
        passwordHasher.VerifyHashedPassword(dummyUser, dummyPasswordHash, password);
        await alerts.RecordFailedLoginAsync(ip, username, ua, lockedOut: false, ct);
        return Results.Unauthorized();
    }

    var check = await signIn.PasswordSignInAsync(user, password, isPersistent: true, lockoutOnFailure: true);
    if (check.IsLockedOut)
    {
        await alerts.RecordFailedLoginAsync(ip, user.UserName!, ua, lockedOut: true, ct);
        return Results.Json(new ProblemDetails
        {
            Status = StatusCodes.Status423Locked,
            Title = "account_locked",
            Detail = "Too many failed attempts. This account is temporarily locked for 15 minutes.",
        }, statusCode: StatusCodes.Status423Locked);
    }

    if (!check.Succeeded)
    {
        await alerts.RecordFailedLoginAsync(ip, user.UserName!, ua, lockedOut: false, ct);
        return Results.Unauthorized();
    }

    var profile = await learning.GetProfileAsync(user.Id, ct);
    return Results.Ok(new MeResponse(user.Id, user.UserName!, profile is not null, profile));
}).RequireRateLimiting("auth");

auth.MapPost("/change-password", async (
    ChangePasswordRequest req,
    IValidator<ChangePasswordRequest> validator,
    ClaimsPrincipal principal,
    UserManager<ApplicationUser> users,
    SignInManager<ApplicationUser> signIn,
    CancellationToken ct) =>
{
    var validation = await validator.ValidateAsync(req, ct);
    if (!validation.IsValid)
        return Results.ValidationProblem(validation.ToDictionary());

    var user = await users.FindByIdAsync(GetUserId(principal).ToString());
    if (user is null) return Results.Unauthorized();

    var result = await users.ChangePasswordAsync(user, req.CurrentPassword, req.NewPassword);
    if (!result.Succeeded)
    {
        return Results.BadRequest(new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "password_change_failed",
            Detail = "Current password is incorrect or new password did not meet requirements.",
        });
    }

    // SecurityStamp is rotated by ChangePasswordAsync, invalidating all other sessions;
    // refresh only the caller's session cookie.
    await signIn.RefreshSignInAsync(user);
    return Results.Ok(new { ok = true });
}).RequireAuthorization().RequireRateLimiting("auth");

auth.MapPost("/logout", async (SignInManager<ApplicationUser> signIn) =>
{
    await signIn.SignOutAsync();
    return Results.Ok(new { ok = true });
});

auth.MapGet("/me", async (ClaimsPrincipal principal, UserManager<ApplicationUser> users, LearningAppService learning) =>
{
    var userId = GetUserId(principal);
    var user = await users.FindByIdAsync(userId.ToString());
    if (user is null) return Results.Unauthorized();
    var profile = await learning.GetProfileAsync(user.Id);
    return Results.Ok(new MeResponse(user.Id, user.UserName!, profile is not null, profile));
}).RequireAuthorization();

// ---------------- Profile ----------------
api.MapGet("/profile", async (ClaimsPrincipal principal, LearningAppService learning, CancellationToken ct) =>
{
    var profile = await learning.GetProfileAsync(GetUserId(principal), ct);
    return profile is null ? Results.NotFound() : Results.Ok(profile);
}).RequireAuthorization();

api.MapPut("/profile", async (
    ProfileDto req,
    IValidator<ProfileDto> validator,
    ClaimsPrincipal principal,
    LearningAppService learning,
    CancellationToken ct) =>
{
    var validation = await validator.ValidateAsync(req, ct);
    if (!validation.IsValid)
        return Results.ValidationProblem(validation.ToDictionary());

    var saved = await learning.SaveProfileAsync(GetUserId(principal), req, ct);
    return Results.Ok(saved);
}).RequireAuthorization();

api.MapPut("/profile/timezone", async (
    UpdateTimeZoneRequest req,
    ClaimsPrincipal principal,
    LearningAppService learning,
    CancellationToken ct) =>
{
    var tz = await learning.UpdateTimeZoneAsync(GetUserId(principal), req.TimeZoneId, ct);
    return Results.Ok(new { timeZoneId = tz });
}).RequireAuthorization();

api.MapGet("/profile/introduction", async (ClaimsPrincipal principal, LearningAppService learning, CancellationToken ct) =>
    Results.Ok(await learning.GetIntroductionAsync(GetUserId(principal), ct)))
    .RequireAuthorization();

// ---------------- Path, Lessons & Daily Review ----------------
api.MapGet("/path", async (string? course, ClaimsPrincipal principal, LearningAppService learning, CancellationToken ct) =>
    Results.Ok(await learning.GetPathAsync(GetUserId(principal), course, ct)))
    .RequireAuthorization();

api.MapGet("/words", async (string? course, ClaimsPrincipal principal, LearningAppService learning, CancellationToken ct) =>
    Results.Ok(await learning.GetLearnedWordsAsync(GetUserId(principal), course, ct)))
    .RequireAuthorization();

api.MapGet("/stats", async (string? course, ClaimsPrincipal principal, LearningAppService learning, CancellationToken ct) =>
    Results.Ok(await learning.GetStatsAsync(GetUserId(principal), course, ct)))
    .RequireAuthorization();

api.MapGet("/lessons/{lessonId}/cheatsheet", async (
    string lessonId,
    ClaimsPrincipal principal,
    LearningAppService learning,
    CancellationToken ct) =>
    Results.Ok(await learning.GetCheatSheetAsync(GetUserId(principal), lessonId, ct)))
    .RequireAuthorization();

api.MapGet("/lessons/{lessonId}/session", async (
    string lessonId,
    bool? testOnly,
    ClaimsPrincipal principal,
    LearningAppService learning,
    CancellationToken ct) =>
    Results.Ok(await learning.StartLessonAsync(GetUserId(principal), lessonId, testOnly ?? false, ct)))
    .RequireAuthorization();

api.MapPost("/lessons/{lessonId}/complete", async (
    string lessonId,
    CompleteLessonRequest req,
    IValidator<CompleteLessonRequest> validator,
    ClaimsPrincipal principal,
    LearningAppService learning,
    CancellationToken ct) =>
{
    var validation = await validator.ValidateAsync(req, ct);
    if (!validation.IsValid)
        return Results.ValidationProblem(validation.ToDictionary());

    return Results.Ok(await learning.CompleteLessonAsync(GetUserId(principal), lessonId, req, ct));
}).RequireAuthorization();

api.MapGet("/reviews/daily", async (string? course, ClaimsPrincipal principal, LearningAppService learning, CancellationToken ct) =>
    Results.Ok(await learning.StartDailyReviewAsync(GetUserId(principal), course, ct)))
    .RequireAuthorization();

api.MapPost("/reviews/daily/complete", async (
    string? course,
    CompleteReviewRequest req,
    IValidator<CompleteReviewRequest> validator,
    ClaimsPrincipal principal,
    LearningAppService learning,
    CancellationToken ct) =>
{
    var validation = await validator.ValidateAsync(req, ct);
    if (!validation.IsValid)
        return Results.ValidationProblem(validation.ToDictionary());

    return Results.Ok(await learning.CompleteDailyReviewAsync(GetUserId(principal), req, course, ct));
}).RequireAuthorization();

// ---------------- Auto-saved / Paused Sessions ----------------
api.MapGet("/sessions/{lessonId}", async (string lessonId, ClaimsPrincipal principal, LearningAppService learning, CancellationToken ct) =>
{
    var saved = await learning.GetSavedSessionAsync(GetUserId(principal), lessonId, ct);
    return saved is null ? Results.NotFound() : Results.Ok(saved);
}).RequireAuthorization();

api.MapPut("/sessions/{lessonId}", async (
    string lessonId,
    SaveSessionRequest req,
    IValidator<SaveSessionRequest> validator,
    ClaimsPrincipal principal,
    LearningAppService learning,
    CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(lessonId) || lessonId.Length > 32)
        return Results.ValidationProblem(new Dictionary<string, string[]> { ["lessonId"] = ["Invalid lesson id."] });

    var validation = await validator.ValidateAsync(req, ct);
    if (!validation.IsValid)
        return Results.ValidationProblem(validation.ToDictionary());

    await learning.SaveSessionAsync(GetUserId(principal), lessonId, req, ct);
    return Results.Ok(new { ok = true });
}).RequireAuthorization();

api.MapDelete("/sessions/{lessonId}", async (string lessonId, ClaimsPrincipal principal, LearningAppService learning, CancellationToken ct) =>
{
    await learning.DiscardSessionAsync(GetUserId(principal), lessonId, ct);
    return Results.Ok(new { ok = true });
}).RequireAuthorization();

api.MapPost("/progress/reset", async (ClaimsPrincipal principal, LearningAppService learning, CancellationToken ct) =>
{
    await learning.ResetProgressAsync(GetUserId(principal), ct);
    return Results.Ok(new { ok = true });
}).RequireAuthorization();

// ---------------- Daily Knowledge Portal ----------------
api.MapGet("/daily", async (
    int? wordOffset,
    int? factOffset,
    int? conceptIndex,
    ClaimsPrincipal principal,
    DailyKnowledgeService daily,
    CancellationToken ct) =>
    Results.Ok(await daily.GetDailyAsync(
        GetUserId(principal),
        wordOffset ?? 0,
        factOffset ?? 0,
        conceptIndex,
        ct)))
    .RequireAuthorization();

api.MapPost("/daily/concepts/state", async (
    UpdateConceptStateRequest req,
    IValidator<UpdateConceptStateRequest> validator,
    int? wordOffset,
    int? factOffset,
    ClaimsPrincipal principal,
    DailyKnowledgeService daily,
    CancellationToken ct) =>
{
    var validation = await validator.ValidateAsync(req, ct);
    if (!validation.IsValid)
        return Results.ValidationProblem(validation.ToDictionary());

    return Results.Ok(await daily.UpdateConceptStateAsync(
        GetUserId(principal),
        req,
        wordOffset ?? 0,
        factOffset ?? 0,
        ct));
}).RequireAuthorization();

// ---------------- Web Push Notifications & Daily Reminders ----------------
var pushGroup = api.MapGroup("/push").RequireAuthorization();

pushGroup.MapGet("/status", async (
    ClaimsPrincipal principal,
    LingoDbContext db,
    IPushNotificationService push,
    CancellationToken ct) =>
{
    var userId = GetUserId(principal);
    var subs = await db.PushSubscriptions.Where(s => s.UserId == userId).ToListAsync(ct);
    var hours = subs.Count > 0
        ? subs[0].ParsedReminderHours()
        : PushSubscription.DefaultReminderHours;
    return Results.Ok(new PushStatusResponse(push.IsConfigured, push.PublicKey, subs.Count > 0, hours));
});

pushGroup.MapPost("/subscribe", async (
    PushSubscribeRequest req,
    ClaimsPrincipal principal,
    LingoDbContext db,
    CancellationToken ct) =>
{
    var cleanEndpoint = req.Endpoint?.Trim() ?? string.Empty;
    if (!PushSubscription.IsAllowedEndpoint(cleanEndpoint))
        return Results.BadRequest(new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "invalid_push_endpoint",
            Detail = "Push endpoint must be a valid HTTPS Web Push provider URL.",
        });

    var userId = GetUserId(principal);
    var existing = await db.PushSubscriptions
        .FirstOrDefaultAsync(s => s.UserId == userId && s.Endpoint == cleanEndpoint, ct);

    if (existing is null)
    {
        var userSubs = await db.PushSubscriptions.Where(s => s.UserId == userId).ToListAsync(ct);
        if (userSubs.Count >= 5)
            return Results.BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "too_many_subscriptions",
                Detail = "Maximum of 5 push notification devices reached. Turn off notifications first to reset.",
            });
        var defaultHours = req.ReminderHours ?? (userSubs.Count > 0 ? userSubs[0].ParsedReminderHours() : PushSubscription.DefaultReminderHours);
        var sub = PushSubscription.Create(userId, cleanEndpoint, req.P256dh, req.Auth, defaultHours);
        db.PushSubscriptions.Add(sub);
    }
    else
    {
        existing.UpdateKeys(cleanEndpoint, req.P256dh, req.Auth);
        if (req.ReminderHours is not null)
            existing.SetReminderHours(req.ReminderHours);
    }

    await db.SaveChangesAsync(ct);
    var current = await db.PushSubscriptions.Where(s => s.UserId == userId).ToListAsync(ct);
    return Results.Ok(new { ok = true, reminderHours = current[0].ParsedReminderHours() });
});

pushGroup.MapPut("/preferences", async (
    PushPreferencesRequest req,
    ClaimsPrincipal principal,
    LingoDbContext db,
    CancellationToken ct) =>
{
    var userId = GetUserId(principal);
    var subs = await db.PushSubscriptions.Where(s => s.UserId == userId).ToListAsync(ct);
    foreach (var sub in subs)
        sub.SetReminderHours(req.ReminderHours ?? []);
    await db.SaveChangesAsync(ct);
    var hours = subs.Count > 0 ? subs[0].ParsedReminderHours() : [];
    return Results.Ok(new { ok = true, reminderHours = hours });
});

pushGroup.MapDelete("/subscribe", async (
    ClaimsPrincipal principal,
    LingoDbContext db,
    CancellationToken ct) =>
{
    var userId = GetUserId(principal);
    var subs = await db.PushSubscriptions.Where(s => s.UserId == userId).ToListAsync(ct);
    if (subs.Count > 0)
    {
        db.PushSubscriptions.RemoveRange(subs);
        await db.SaveChangesAsync(ct);
    }
    return Results.Ok(new { ok = true });
});

pushGroup.MapPost("/test", async (
    ClaimsPrincipal principal,
    LingoDbContext db,
    IPushNotificationService push,
    CancellationToken ct) =>
{
    if (!push.IsConfigured)
        return Results.Json(new ProblemDetails
        {
            Status = StatusCodes.Status503ServiceUnavailable,
            Title = "push_not_configured",
            Detail = "Push notifications are not configured on the server yet.",
        }, statusCode: StatusCodes.Status503ServiceUnavailable);

    var userId = GetUserId(principal);
    var subs = await db.PushSubscriptions.Where(s => s.UserId == userId).ToListAsync(ct);
    if (subs.Count == 0)
        return Results.BadRequest(new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "not_subscribed",
            Detail = "Enable notifications on this device first.",
        });

    var sent = 0;
    var removed = 0;
    foreach (var sub in subs)
    {
        var outcome = await push.SendAsync(
            sub,
            "Lingo reminders are live!",
            "Nǐ hǎo! You're all set to get daily Mandarin reminders.",
            "/",
            ct);
        if (outcome == PushDeliveryResult.Sent) sent++;
        else if (outcome == PushDeliveryResult.Expired)
        {
            db.PushSubscriptions.Remove(sub);
            removed++;
        }
    }
    if (removed > 0) await db.SaveChangesAsync(ct);
    return Results.Ok(new { sent, removedExpired = removed });
}).RequireRateLimiting("auth");

api.MapPost("/jobs/send-reminders", async (
    HttpContext http,
    IConfiguration config,
    LingoDbContext db,
    ILearnerRepository repo,
    IClock clock,
    IPushNotificationService push,
    ISecurityAlertService alerts,
    CancellationToken ct) =>
{
    var expectedSecret = config["Jobs:CronSecret"] ?? Environment.GetEnvironmentVariable("CRON_SECRET");
    var suppliedSecret = http.Request.Headers["X-Cron-Secret"].ToString().Trim();
    if (string.IsNullOrWhiteSpace(expectedSecret) || !FixedTimeEquals(suppliedSecret, expectedSecret.Trim()))
    {
        await alerts.RecordInvalidCronSecretAsync(ClientIp(http), http.Request.Headers.UserAgent.ToString(), ct);
        return Results.Unauthorized();
    }

    if (!push.IsConfigured)
        return Results.Ok(new ReminderRunResponse(0, 0, 0));

    var allSubs = await db.PushSubscriptions.ToListAsync(ct);
    var checkedUsers = 0;
    var sent = 0;
    var removedExpired = 0;

    foreach (var group in allSubs.GroupBy(s => s.UserId))
    {
        checkedUsers++;
        var userId = group.Key;
        var profile = await repo.GetProfileAsync(userId, ct);
        if (profile is null) continue;

        var today = clock.TodayIn(profile.TimeZoneId);
        var localHour = clock.CurrentHourIn(profile.TimeZoneId);
        var progress = await repo.GetOrCreateProgressAsync(userId, ct);

        var reviewRequired = progress.IsReviewRequired(today);
        var goalReached = progress.LessonsCompletedToday(today) >= profile.DailyGoal;
        if (!reviewRequired && goalReached)
            continue;

        var dueCount = progress.DueReviewItems(today).Count;
        var streak = progress.CurrentStreak(today);

        string title;
        string body;
        string url;
        if (localHour >= 22 && streak > 0)
        {
            title = $"Keep your {streak}-day streak alive!";
            body = reviewRequired
                ? $"Quick review ({dueCount} items) + today's lesson before midnight."
                : "Just a few minutes of Mandarin before midnight.";
            url = reviewRequired ? "/review" : "/";
        }
        else if (reviewRequired)
        {
            title = "Time for your daily Mandarin review";
            body = $"{dueCount} item{(dueCount == 1 ? "" : "s")} ready to refresh before today's lesson.";
            url = "/review";
        }
        else
        {
            title = "Ready for today's Mandarin lesson?";
            body = $"Nǐ hǎo, {profile.FirstName}! Keep building your Pīnyīn Path.";
            url = "/";
        }

        foreach (var sub in group)
        {
            var dueHour = sub.PendingReminderHour(today, localHour);
            if (dueHour is null)
                continue;

            var outcome = await push.SendAsync(sub, title, body, url, ct);
            if (outcome == PushDeliveryResult.Sent)
            {
                sub.MarkNotified(today, dueHour.Value);
                sent++;
            }
            else if (outcome == PushDeliveryResult.Expired)
            {
                db.PushSubscriptions.Remove(sub);
                removedExpired++;
            }
        }
    }

    await db.SaveChangesAsync(ct);
    return Results.Ok(new ReminderRunResponse(checkedUsers, sent, removedExpired));
}).RequireRateLimiting("auth");

// Serve built React SPA from wwwroot in production container
if (Directory.Exists(Path.Combine(app.Environment.ContentRootPath, "wwwroot")))
{
    app.UseDefaultFiles();
    app.UseStaticFiles();
    app.MapFallbackToFile("index.html");
}

app.Run();

static Guid GetUserId(ClaimsPrincipal principal) =>
    Guid.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!);

static string ClientIp(HttpContext ctx) =>
    ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown";

static string? GetInviteCode(IConfiguration config) =>
    config["Security:InviteCode"] ?? Environment.GetEnvironmentVariable("INVITE_CODE");

static bool FixedTimeEquals(string a, string b)
{
    var ba = Encoding.UTF8.GetBytes(a);
    var bb = Encoding.UTF8.GetBytes(b);
    return ba.Length == bb.Length && CryptographicOperations.FixedTimeEquals(ba, bb);
}

public partial class Program;
