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
using Lingo.Infrastructure;
using Lingo.Infrastructure.Persistence;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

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
                "lesson_not_found" => StatusCodes.Status404NotFound,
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

api.MapGet("/profile/introduction", async (ClaimsPrincipal principal, LearningAppService learning, CancellationToken ct) =>
    Results.Ok(await learning.GetIntroductionAsync(GetUserId(principal), ct)))
    .RequireAuthorization();

// ---------------- Path, Lessons & Daily Review ----------------
api.MapGet("/path", async (ClaimsPrincipal principal, LearningAppService learning, CancellationToken ct) =>
    Results.Ok(await learning.GetPathAsync(GetUserId(principal), ct)))
    .RequireAuthorization();

api.MapGet("/words", async (ClaimsPrincipal principal, LearningAppService learning, CancellationToken ct) =>
    Results.Ok(await learning.GetLearnedWordsAsync(GetUserId(principal), ct)))
    .RequireAuthorization();

api.MapGet("/stats", async (ClaimsPrincipal principal, LearningAppService learning, CancellationToken ct) =>
    Results.Ok(await learning.GetStatsAsync(GetUserId(principal), ct)))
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

api.MapGet("/reviews/daily", async (ClaimsPrincipal principal, LearningAppService learning, CancellationToken ct) =>
    Results.Ok(await learning.StartDailyReviewAsync(GetUserId(principal), ct)))
    .RequireAuthorization();

api.MapPost("/reviews/daily/complete", async (
    CompleteReviewRequest req,
    IValidator<CompleteReviewRequest> validator,
    ClaimsPrincipal principal,
    LearningAppService learning,
    CancellationToken ct) =>
{
    var validation = await validator.ValidateAsync(req, ct);
    if (!validation.IsValid)
        return Results.ValidationProblem(validation.ToDictionary());

    return Results.Ok(await learning.CompleteDailyReviewAsync(GetUserId(principal), req, ct));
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
