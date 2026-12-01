using System.Net;
using System.Net.Http.Json;
using Lingo.Application.Abstractions;
using Lingo.Application.Contracts;
using Lingo.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Lingo.Api.Tests;

public sealed class FakeClock : IClock
{
    public DateOnly Today { get; set; } = new(2026, 11, 29);
}

public sealed class LingoWebFactory : WebApplicationFactory<Program>
{
    public FakeClock Clock { get; } = new();
    private readonly string _dbName = $"lingo_test_{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<LingoDbContext>>();
            services.RemoveAll<LingoDbContext>();
            var efConfig = services.Where(d => d.ServiceType.FullName?.Contains("IDbContextOptionsConfiguration") == true).ToList();
            foreach (var d in efConfig) services.Remove(d);
            services.AddDbContext<LingoDbContext>(opt => opt.UseInMemoryDatabase(_dbName));

            services.RemoveAll<IClock>();
            services.AddSingleton<IClock>(Clock);
        });
    }
}

public sealed class ApiIntegrationTests
{
    private static HttpClient CreateClientWithCookies(LingoWebFactory factory) =>
        factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            HandleCookies = true,
            AllowAutoRedirect = false,
        });

    [Fact]
    public async Task FullLearnerJourney_RegisterOnboardLessonAndNextDayReview()
    {
        using var factory = new LingoWebFactory();
        var client = CreateClientWithCookies(factory);

        // 1. Health & unauthenticated guard
        var health = await client.GetAsync("/api/health");
        Assert.Equal(HttpStatusCode.OK, health.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/auth/me")).StatusCode);

        // 2. Register
        var reg = await client.PostAsJsonAsync("/api/auth/register", new AuthRequest("arvid", "hunter22pass"));
        Assert.Equal(HttpStatusCode.Created, reg.StatusCode);
        var me = await reg.Content.ReadFromJsonAsync<MeResponse>();
        Assert.NotNull(me);
        Assert.Equal("arvid", me!.Username);
        Assert.False(me.HasProfile);

        // Duplicate username rejected
        var dup = await CreateClientWithCookies(factory)
            .PostAsJsonAsync("/api/auth/register", new AuthRequest("ARVID", "hunter22pass"));
        Assert.Equal(HttpStatusCode.Conflict, dup.StatusCode);

        // 3. Save onboarding profile
        var profile = new ProfileDto(
            "Arvid", new DateOnly(1995, 4, 12), "male", "sweden", "Stockholm",
            "programmer", ["reading", "music", "hiking"], 1);
        var saveRes = await client.PutAsJsonAsync("/api/profile", profile);
        Assert.Equal(HttpStatusCode.OK, saveRes.StatusCode);

        // 4. Fetch path -> Lesson 1 is current, Lesson 2 is locked
        var path = await client.GetFromJsonAsync<PathResponse>("/api/path");
        Assert.NotNull(path);
        Assert.Equal("b1-l1", path!.NextLessonId);
        Assert.False(path.ReviewRequired);

        // Trying locked Lesson 2 returns 409 Conflict (both session and cheat sheet)
        Assert.Equal(HttpStatusCode.Conflict, (await client.GetAsync("/api/lessons/b1-l2/session")).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await client.GetAsync("/api/lessons/b1-l2/cheatsheet")).StatusCode);

        // Unlocked Lesson 1 cheat sheet returns resolved words, sentences & tips
        var cs = await client.GetFromJsonAsync<CheatSheetResponse>("/api/lessons/b1-l1/cheatsheet");
        Assert.NotNull(cs);
        Assert.NotEmpty(cs!.Words);
        Assert.NotEmpty(cs.Sentences);
        Assert.NotEmpty(cs.Tips);

        // 5. Start Lesson 1, pause mid-way (auto-save), verify path shows paused state & Lesson 2 stays locked
        var session = await client.GetFromJsonAsync<SessionResponse>("/api/lessons/b1-l1/session");
        Assert.NotNull(session);
        Assert.Contains(session!.Steps, s => s.Phase == "learn");
        Assert.Contains(session.Steps, s => s.Phase == "test");

        var saveSess = await client.PutAsJsonAsync("/api/sessions/b1-l1",
            new SaveSessionRequest("lesson", session.Title, false, 3, session.Steps.Count, "[]", "[]"));
        Assert.Equal(HttpStatusCode.OK, saveSess.StatusCode);

        var pausedPath = await client.GetFromJsonAsync<PathResponse>("/api/path");
        var l1Node = pausedPath!.Blocks[0].Lessons.Single(l => l.Id == "b1-l1");
        Assert.True(l1Node.HasPausedSession);
        Assert.Equal(3, l1Node.PausedStep);
        Assert.Equal(HttpStatusCode.Conflict, (await client.GetAsync("/api/lessons/b1-l2/session")).StatusCode);

        var saved = await client.GetFromJsonAsync<SavedSessionDto>("/api/sessions/b1-l1");
        Assert.Equal(3, saved!.CurrentIndex);

        // Complete Lesson 1 with a meaning miss on w:xiexie -> clears active session & flags weak word
        var compRes = await client.PostAsJsonAsync("/api/lessons/b1-l1/complete",
            new CompleteLessonRequest(0.95, MeaningMissedKeys: ["w:xiexie"]));
        Assert.Equal(HttpStatusCode.OK, compRes.StatusCode);
        var comp = await compRes.Content.ReadFromJsonAsync<CompleteLessonResponse>();
        Assert.True(comp!.Passed);
        Assert.True(comp.XpEarned > 0);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/api/sessions/b1-l1")).StatusCode);

        // Learned words dictionary & stats reflect completed Lesson 1
        var words = await client.GetFromJsonAsync<WordsResponse>("/api/words");
        Assert.NotNull(words);
        Assert.Contains(words!.Words, w => w.Id == "xiexie" && w.IsWeak);
        var stats = await client.GetFromJsonAsync<StatsResponse>("/api/stats");
        Assert.NotNull(stats);
        Assert.Equal(1, stats!.LessonsCompleted);
        Assert.True(stats.WordsLearned >= 6);

        // 6. Advance to tomorrow -> daily review gate blocks Lesson 2 until review is done
        factory.Clock.Today = factory.Clock.Today.AddDays(1);
        var nextDayPath = await client.GetFromJsonAsync<PathResponse>("/api/path");
        Assert.True(nextDayPath!.ReviewRequired);
        Assert.True(nextDayPath.DueReviewCount > 0);
        Assert.Equal(HttpStatusCode.Conflict, (await client.GetAsync("/api/lessons/b1-l2/session")).StatusCode);

        var reviewSession = await client.GetFromJsonAsync<SessionResponse>("/api/reviews/daily");
        Assert.NotNull(reviewSession);
        Assert.NotEmpty(reviewSession!.Steps);

        var answers = reviewSession.Steps.Select(s => new ReviewAnswerDto(s.SrsKey!, true)).ToList();
        var revComp = await client.PostAsJsonAsync("/api/reviews/daily/complete", new CompleteReviewRequest(answers));
        Assert.Equal(HttpStatusCode.OK, revComp.StatusCode);

        // Getting w:xiexie right in Day 1's review pushes its weak-word dropoff out by 1 day (to Day 2).
        // On Day 2, starting Lesson 2 includes the weak-word warmup for w:xiexie!
        factory.Clock.Today = factory.Clock.Today.AddDays(1);
        var l2 = await client.GetAsync("/api/lessons/b1-l2/session");
        Assert.Equal(HttpStatusCode.OK, l2.StatusCode);
        var l2Session = await l2.Content.ReadFromJsonAsync<SessionResponse>();
        Assert.Contains(l2Session!.Steps, s => s.Phase == "warmup" && s.SrsKey == "w:xiexie");

        // 7. Logout & log back in
        await client.PostAsync("/api/auth/logout", null);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/auth/me")).StatusCode);

        var login = await client.PostAsJsonAsync("/api/auth/login", new AuthRequest("arvid", "hunter22pass"));
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var loggedIn = await login.Content.ReadFromJsonAsync<MeResponse>();
        Assert.True(loggedIn!.HasProfile);
    }

    [Fact]
    public async Task RepeatedFailedLogins_TriggerAccountLockoutAndSecurityAuditLog()
    {
        using var factory = new LingoWebFactory();
        var client = CreateClientWithCookies(factory);

        var reg = await client.PostAsJsonAsync("/api/auth/register", new AuthRequest("locktest", "strongpass123"));
        Assert.Equal(HttpStatusCode.Created, reg.StatusCode);
        await client.PostAsync("/api/auth/logout", null);

        // 4 failed attempts return 401; 5th triggers 423 Locked
        for (var i = 0; i < 4; i++)
        {
            var bad = await client.PostAsJsonAsync("/api/auth/login", new AuthRequest("locktest", "wrongpassword"));
            Assert.Equal(HttpStatusCode.Unauthorized, bad.StatusCode);
        }

        var locked = await client.PostAsJsonAsync("/api/auth/login", new AuthRequest("locktest", "wrongpassword"));
        Assert.Equal(HttpStatusCode.Locked, locked.StatusCode);

        // Security audit log persisted failed logins + account_locked
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LingoDbContext>();
        var events = await db.SecurityEvents.ToListAsync();
        Assert.Contains(events, e => e.EventType == "account_created" && e.Username == "locktest");
        Assert.Contains(events, e => e.EventType == "account_locked" && e.Username == "locktest");
    }

    [Fact]
    public async Task LoginInputValidation_AndChangePasswordSecurity()
    {
        using var factory = new LingoWebFactory();
        var client = CreateClientWithCookies(factory);

        // Oversized or empty login payloads rejected with 400 before hashing
        var emptyLogin = await client.PostAsJsonAsync("/api/auth/login", new AuthRequest("", ""));
        Assert.Equal(HttpStatusCode.BadRequest, emptyLogin.StatusCode);

        var hugeLogin = await client.PostAsJsonAsync("/api/auth/login", new AuthRequest("user", new string('a', 250)));
        Assert.Equal(HttpStatusCode.BadRequest, hugeLogin.StatusCode);

        // Register & verify change-password rejects wrong current password
        var reg = await client.PostAsJsonAsync("/api/auth/register", new AuthRequest("pwuser", "initialpass1"));
        Assert.Equal(HttpStatusCode.Created, reg.StatusCode);

        var badChange = await client.PostAsJsonAsync("/api/auth/change-password",
            new ChangePasswordRequest("wrongcurrent", "newstrongpass2"));
        Assert.Equal(HttpStatusCode.BadRequest, badChange.StatusCode);

        // Valid password change succeeds & new password works on fresh login
        var okChange = await client.PostAsJsonAsync("/api/auth/change-password",
            new ChangePasswordRequest("initialpass1", "newstrongpass2"));
        Assert.Equal(HttpStatusCode.OK, okChange.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/auth/me")).StatusCode);

        var freshClient = CreateClientWithCookies(factory);
        var oldPwLogin = await freshClient.PostAsJsonAsync("/api/auth/login", new AuthRequest("pwuser", "initialpass1"));
        Assert.Equal(HttpStatusCode.Unauthorized, oldPwLogin.StatusCode);

        var newPwLogin = await freshClient.PostAsJsonAsync("/api/auth/login", new AuthRequest("pwuser", "newstrongpass2"));
        Assert.Equal(HttpStatusCode.OK, newPwLogin.StatusCode);
    }

    [Fact]
    public async Task SecurityHeaders_CsrfOriginBlocking_AndSessionPayloadLimits()
    {
        using var factory = new LingoWebFactory();
        var client = CreateClientWithCookies(factory);

        // 1. Strict CSP (no unsafe-inline in script-src) & Cache-Control: no-store on /api/*
        var health = await client.GetAsync("/api/health");
        Assert.Equal(HttpStatusCode.OK, health.StatusCode);
        var csp = string.Join(" ", health.Headers.GetValues("Content-Security-Policy"));
        Assert.Contains("script-src 'self';", csp);
        Assert.Contains("object-src 'none';", csp);
        Assert.True(health.Headers.CacheControl?.NoStore);

        // 2. Cross-site Sec-Fetch-Site and mismatched Origin blocked with 403 on mutations
        using var crossSiteReq = new HttpRequestMessage(HttpMethod.Post, "/api/auth/login")
        {
            Content = JsonContent.Create(new AuthRequest("anyone", "password123"))
        };
        crossSiteReq.Headers.Add("Sec-Fetch-Site", "cross-site");
        var crossSiteRes = await client.SendAsync(crossSiteReq);
        Assert.Equal(HttpStatusCode.Forbidden, crossSiteRes.StatusCode);

        using var badOriginReq = new HttpRequestMessage(HttpMethod.Post, "/api/auth/login")
        {
            Content = JsonContent.Create(new AuthRequest("anyone", "password123"))
        };
        badOriginReq.Headers.Add("Origin", "https://evil.example");
        var badOriginRes = await client.SendAsync(badOriginReq);
        Assert.Equal(HttpStatusCode.Forbidden, badOriginRes.StatusCode);

        // 3. Oversized PUT /api/sessions/{lessonId} rejected with 400
        var reg = await client.PostAsJsonAsync("/api/auth/register", new AuthRequest("sessuser", "strongpass123"));
        Assert.Equal(HttpStatusCode.Created, reg.StatusCode);

        var hugeSession = await client.PutAsJsonAsync("/api/sessions/b1-l1",
            new SaveSessionRequest("lesson", "Test", false, 0, 10, new string('x', 210_000), "[]"));
        Assert.Equal(HttpStatusCode.BadRequest, hugeSession.StatusCode);
    }
}
