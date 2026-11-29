using Microsoft.AspNetCore.Identity;

namespace Lingo.Infrastructure.Persistence;

public sealed class ApplicationUser : IdentityUser<Guid>
{
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
