using Microsoft.EntityFrameworkCore;
using MindBalance.Api.Domain.Entities;

namespace MindBalance.Api.Infrastructure.Data;

/// <summary>
/// Entity Framework Core DbContext for MindBalance database
/// </summary>
public class MindBalanceDbContext : DbContext
{
    public MindBalanceDbContext(DbContextOptions<MindBalanceDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<UserSession> UserSessions { get; set; }
    public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }
    public DbSet<BreathingTechnique> BreathingTechniques { get; set; }
    public DbSet<BreathingTechniquePhase> BreathingTechniquePhases { get; set; }
    public DbSet<YogaLevel> YogaLevels { get; set; }
    public DbSet<IntakeProfile> IntakeProfiles { get; set; }
    public DbSet<TherapistReview> TherapistReviews { get; set; }
    public DbSet<AvailabilitySlot> AvailabilitySlots { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<MoodEntry> MoodEntries { get; set; }
    public DbSet<JournalEntry> JournalEntries { get; set; }
    public DbSet<HomeworkAssignment> HomeworkAssignments { get; set; }
    public DbSet<LibraryItem> LibraryItems { get; set; }
    public DbSet<ChatThread> ChatThreads { get; set; }
    public DbSet<ChatMessage> ChatMessages { get; set; }
    public DbSet<CommunityRoom> CommunityRooms { get; set; }
    public DbSet<CommunityMessage> CommunityMessages { get; set; }
    public DbSet<UserBlock> UserBlocks { get; set; }
    public DbSet<ChatReport> ChatReports { get; set; }
    public DbSet<SessionNote> SessionNotes { get; set; }
    public DbSet<AppNotification> Notifications { get; set; }
    public DbSet<AiCheckInReport> AiCheckInReports { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply entity configurations
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MindBalanceDbContext).Assembly);

        // Additional configurations
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.Email, "IX_Users_Email");
        });

        modelBuilder.Entity<UserSession>(entity =>
        {
            entity.HasIndex(e => e.UserID, "IX_UserSessions_UserID");
            entity.HasIndex(e => e.TokenHash, "IX_UserSessions_TokenHash");
        });

        modelBuilder.Entity<PasswordResetToken>(entity =>
        {
            entity.HasIndex(e => e.UserID, "IX_PasswordResetTokens_UserID");
        });
    }
}

