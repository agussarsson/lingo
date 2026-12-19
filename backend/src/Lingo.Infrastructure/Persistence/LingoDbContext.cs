using Lingo.Domain.Knowledge;
using Lingo.Domain.Learner;
using Lingo.Domain.Learning;
using Lingo.Domain.Notifications;
using Lingo.Domain.Security;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Lingo.Infrastructure.Persistence;

public sealed class LingoDbContext(DbContextOptions<LingoDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options), IDataProtectionKeyContext
{
    public DbSet<LearnerProfile> LearnerProfiles => Set<LearnerProfile>();
    public DbSet<LearnerProgress> LearnerProgresses => Set<LearnerProgress>();
    public DbSet<LessonCompletion> LessonCompletions => Set<LessonCompletion>();
    public DbSet<ReviewItem> ReviewItems => Set<ReviewItem>();
    public DbSet<ActiveSession> ActiveSessions => Set<ActiveSession>();
    public DbSet<SecurityEvent> SecurityEvents => Set<SecurityEvent>();
    public DbSet<PushSubscription> PushSubscriptions => Set<PushSubscription>();
    public DbSet<KnowledgeReadingProgress> KnowledgeReadingProgresses => Set<KnowledgeReadingProgress>();
    public DbSet<DataProtectionKey> DataProtectionKeys => Set<DataProtectionKey>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<LearnerProfile>(e =>
        {
            e.ToTable("learner_profiles");
            e.HasKey(x => x.UserId);
            e.Property(x => x.FirstName).HasMaxLength(30).IsRequired();
            e.Property(x => x.Gender).HasMaxLength(20).IsRequired();
            e.Property(x => x.CountryCode).HasMaxLength(32).IsRequired();
            e.Property(x => x.City).HasMaxLength(40);
            e.Property(x => x.OccupationCode).HasMaxLength(32).IsRequired();
            e.Property(x => x.HobbyCodes).IsRequired();
            e.Property(x => x.TimeZoneId).HasMaxLength(64).HasDefaultValue(LearnerProfile.DefaultTimeZoneId).IsRequired();
            e.HasOne<ApplicationUser>()
                .WithOne()
                .HasForeignKey<LearnerProfile>(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<LearnerProgress>(e =>
        {
            e.ToTable("learner_stats");
            e.HasKey(x => x.UserId);
            e.HasOne<ApplicationUser>()
                .WithOne()
                .HasForeignKey<LearnerProgress>(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasMany(x => x.Completions)
                .WithOne()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasMany(x => x.ReviewItems)
                .WithOne()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            e.Navigation(x => x.Completions).UsePropertyAccessMode(PropertyAccessMode.Field);
            e.Navigation(x => x.ReviewItems).UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        builder.Entity<LessonCompletion>(e =>
        {
            e.ToTable("lesson_completions");
            e.HasKey(x => new { x.UserId, x.LessonId });
            e.Property(x => x.LessonId).HasMaxLength(32);
            e.Property(x => x.PartsCompleted).HasDefaultValue(1).IsRequired();
        });

        builder.Entity<ReviewItem>(e =>
        {
            e.ToTable("review_items");
            e.HasKey(x => new { x.UserId, x.ItemKey });
            e.Property(x => x.ItemKey).HasMaxLength(64);
        });

        builder.Entity<ActiveSession>(e =>
        {
            e.ToTable("active_sessions");
            e.HasKey(x => new { x.UserId, x.LessonId });
            e.Property(x => x.LessonId).HasMaxLength(32);
            e.Property(x => x.Mode).HasMaxLength(16).IsRequired();
            e.Property(x => x.Title).HasMaxLength(120).IsRequired();
            e.Property(x => x.QueueJson).IsRequired();
            e.Property(x => x.ResultsJson).IsRequired();
            e.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<SecurityEvent>(e =>
        {
            e.ToTable("security_events");
            e.HasKey(x => x.Id);
            e.Property(x => x.EventType).HasMaxLength(32).IsRequired();
            e.Property(x => x.IpAddress).HasMaxLength(64).IsRequired();
            e.Property(x => x.Username).HasMaxLength(64);
            e.Property(x => x.UserAgent).HasMaxLength(256);
            e.Property(x => x.Details).HasMaxLength(500).IsRequired();
            e.HasIndex(x => new { x.EventType, x.IpAddress, x.OccurredAt });
        });

        builder.Entity<PushSubscription>(e =>
        {
            e.ToTable("push_subscriptions");
            e.HasKey(x => x.Id);
            e.Property(x => x.Endpoint).HasMaxLength(2048).IsRequired();
            e.Property(x => x.P256dh).HasMaxLength(256).IsRequired();
            e.Property(x => x.Auth).HasMaxLength(128).IsRequired();
            e.Property(x => x.ReminderHours).HasMaxLength(64).IsRequired();
            e.HasIndex(x => new { x.UserId, x.Endpoint }).IsUnique();
            e.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<KnowledgeReadingProgress>(e =>
        {
            e.ToTable("knowledge_reading_progress");
            e.HasKey(x => x.UserId);
            e.Property(x => x.ReadConceptIds).HasMaxLength(2000).IsRequired();
            e.HasOne<ApplicationUser>()
                .WithOne()
                .HasForeignKey<KnowledgeReadingProgress>(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<DataProtectionKey>(e =>
        {
            e.ToTable("data_protection_keys");
        });
    }
}
