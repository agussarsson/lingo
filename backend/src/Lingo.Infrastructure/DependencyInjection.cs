using Lingo.Application.Abstractions;
using Lingo.Application.Services;
using Lingo.Infrastructure.Persistence;
using Lingo.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.Cookies;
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
        Action<DbContextOptionsBuilder>? customDbOptions = null)
    {
        if (customDbOptions is not null)
        {
            services.AddDbContext<LingoDbContext>(customDbOptions);
        }
        else
        {
            var connStr = configuration.GetConnectionString("Default")
                ?? "Host=localhost;Port=5433;Database=lingo;Username=lingo;Password=lingo_dev_password";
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

        services.AddAuthentication(IdentityConstants.ApplicationScheme)
            .AddCookie(IdentityConstants.ApplicationScheme, opt =>
            {
                opt.Cookie.Name = "lingo_session";
                opt.Cookie.HttpOnly = true;
                opt.Cookie.SameSite = SameSiteMode.Lax;
                opt.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                opt.ExpireTimeSpan = TimeSpan.FromDays(30);
                opt.SlidingExpiration = true;
                opt.Events = new CookieAuthenticationEvents
                {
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
        services.AddHttpClient("Resend");
        services.AddScoped<ISecurityAlertService, SecurityAlertService>();
        services.AddScoped<ILearnerRepository, LearnerRepository>();
        services.AddScoped<LearningAppService>();
        services.AddSingleton<IClock, SystemClock>();

        return services;
    }
}
