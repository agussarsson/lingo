using System.Security.Claims;
using System.Threading.RateLimiting;
using FluentValidation;
using Lingo.Application.Contracts;
using Lingo.Application.Services;
using Lingo.Application.Validators;
using Lingo.Domain.Common;
using Lingo.Infrastructure;
using Lingo.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddLingoInfrastructure(builder.Configuration);
builder.Services.AddValidatorsFromAssemblyContaining<AuthRequestValidator>();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

builder.Services.AddRateLimiter(opt =>
{
    opt.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    opt.AddFixedWindowLimiter("auth", limiter =>
    {
        limiter.PermitLimit = 15;
        limiter.Window = TimeSpan.FromMinutes(1);
        limiter.QueueLimit = 0;
    });
});

var app = builder.Build();

// Auto-apply EF migrations in Development when using a relational provider (PostgreSQL)
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<LingoDbContext>();
    if (db.Database.IsRelational())
        await db.Database.MigrateAsync();
    app.MapOpenApi();
}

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

auth.MapPost("/register", async (
    AuthRequest req,
    IValidator<AuthRequest> validator,
    UserManager<ApplicationUser> users,
    SignInManager<ApplicationUser> signIn) =>
{
    var validation = await validator.ValidateAsync(req);
    if (!validation.IsValid)
        return Results.ValidationProblem(validation.ToDictionary());

    var username = req.Username.Trim();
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

    await signIn.SignInAsync(user, isPersistent: true);
    return Results.Created("/api/auth/me", new MeResponse(user.Id, user.UserName!, false, null));
}).RequireRateLimiting("auth");

auth.MapPost("/login", async (
    AuthRequest req,
    UserManager<ApplicationUser> users,
    SignInManager<ApplicationUser> signIn,
    LearningAppService learning) =>
{
    var user = await users.FindByNameAsync(req.Username.Trim());
    if (user is null)
        return Results.Unauthorized();

    var check = await signIn.PasswordSignInAsync(user, req.Password, isPersistent: true, lockoutOnFailure: false);
    if (!check.Succeeded)
        return Results.Unauthorized();

    var profile = await learning.GetProfileAsync(user.Id);
    return Results.Ok(new MeResponse(user.Id, user.UserName!, profile is not null, profile));
}).RequireRateLimiting("auth");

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

api.MapPut("/sessions/{lessonId}", async (string lessonId, SaveSessionRequest req, ClaimsPrincipal principal, LearningAppService learning, CancellationToken ct) =>
{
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

app.Run();

static Guid GetUserId(ClaimsPrincipal principal) =>
    Guid.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!);

public partial class Program;
