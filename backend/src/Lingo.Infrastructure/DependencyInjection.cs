using Lingo.Application.Abstractions;
using Lingo.Application.Services;
using Lingo.Infrastructure.Notifications;
using Lingo.Infrastructure.Persistence;
using Lingo.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Lingo.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddLingoInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        Action<DbContextOptionsBuilder>? customDbOptions = null,
        bool isProduction = false)
    {
        if (customDbOptions is not null)
        {
            services.AddDbContext<LingoDbContext>(customDbOptions);
        }
        else
        {
            var rawConn = Environment.GetEnvironmentVariable("DATABASE_URL")
                ?? configuration.GetConnectionString("Default")
                ?? "Host=localhost;Port=5433;Database=lingo;Username=lingo;Password=lingo_dev_password";
            var connStr = NormalizePostgresConnectionString(rawConn);
            services.AddDbContext<LingoDbContext>(opt =>
                opt.UseNpgsql(connStr).UseSnakeCaseNamingConvention());
        }

        services.AddIdentityCore<ApplicationUser>(opt =>
        {
            opt.Password.RequiredLength = 8;
            opt.Password.RequireDigit = false;
            opt.Password.RequireLowercase = false;
            opt.Password.RequireUppercase = false;
            opt.Password.RequireNonAlphanumeric = false;
            opt.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_.-";
            opt.Lockout.AllowedForNewUsers = true;
            opt.Lockout.MaxFailedAccessAttempts = 5;
            opt.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        })
        .AddEntityFrameworkStores<LingoDbContext>()
        .AddSignInManager();

        services.AddDataProtection()
            .SetApplicationName("Lingo")
            .PersistKeysToDbContext<LingoDbContext>();

        services.Configure<SecurityStampValidatorOptions>(opt =>
        {
            opt.ValidationInterval = TimeSpan.FromMinutes(15);
        });

        services.AddAuthentication(IdentityConstants.ApplicationScheme)
            .AddCookie(IdentityConstants.ApplicationScheme, opt =>
            {
                opt.Cookie.Name = "lingo_session";
                opt.Cookie.HttpOnly = true;
                opt.Cookie.SameSite = SameSiteMode.Strict;
                opt.Cookie.SecurePolicy = isProduction ? CookieSecurePolicy.Always : CookieSecurePolicy.SameAsRequest;
                opt.ExpireTimeSpan = TimeSpan.FromDays(30);
                opt.SlidingExpiration = true;
                opt.Events = new CookieAuthenticationEvents
                {
                    OnValidatePrincipal = SecurityStampValidator.ValidatePrincipalAsync,
                    OnRedirectToLogin = ctx =>
                    {
                        ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        return Task.CompletedTask;
                    },
                    OnRedirectToAccessDenied = ctx =>
                    {
                        ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
                        return Task.CompletedTask;
                    }
                };
            });

        services.AddAuthorization();
        services.AddHttpClient("Resend", client =>
            {
                client.Timeout = TimeSpan.FromSeconds(15);
            })
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            {
                AllowAutoRedirect = false,
                PooledConnectionLifetime = TimeSpan.FromMinutes(2),
            });
        services.AddHttpClient("WebPush", client =>
            {
                client.Timeout = TimeSpan.FromSeconds(15);
            })
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            {
                AllowAutoRedirect = false,
                PooledConnectionLifetime = TimeSpan.FromMinutes(2),
            });
        services.AddScoped<ISecurityAlertService, SecurityAlertService>();
        services.AddSingleton<IPushNotificationService, WebPushNotificationService>();
        services.AddScoped<ILearnerRepository, LearnerRepository>();
        services.AddScoped<LearningAppService>();
        services.AddScoped<DailyKnowledgeService>();
        services.AddSingleton<IClock, SystemClock>();

        return services;
    }

    /// <summary>
    /// Converts a standard PostgreSQL URI (e.g. Neon's postgresql://user:pass@host/db?sslmode=require)
    /// into an Npgsql key-value connection string, or returns key-value strings unchanged.
    /// </summary>
    public static string NormalizePostgresConnectionString(string input)
    {
        var trimmed = input.Trim();
        if (!trimmed.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) &&
            !trimmed.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
        {
            return trimmed;
        }

        var uri = new Uri(trimmed);
        var userInfo = uri.UserInfo.Split(':', 2);
        var builder = new Npgsql.NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = uri.AbsolutePath.TrimStart('/'),
            Username = Uri.UnescapeDataString(userInfo[0]),
            Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : string.Empty,
            SslMode = Npgsql.SslMode.Require,
        };
        return builder.ConnectionString;
    }
}
