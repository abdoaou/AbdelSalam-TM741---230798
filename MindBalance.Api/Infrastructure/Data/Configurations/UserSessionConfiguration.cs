using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MindBalance.Api.Domain.Entities;

namespace MindBalance.Api.Infrastructure.Data.Configurations;

/// <summary>
/// Entity Framework configuration for UserSession entity
/// </summary>
public class UserSessionConfiguration : IEntityTypeConfiguration<UserSession>
{
    public void Configure(EntityTypeBuilder<UserSession> builder)
    {
        builder.ToTable("UserSessions", "dbo");

        builder.HasKey(e => e.SessionID);

        builder.Property(e => e.SessionID)
            .HasColumnName("SessionID")
            .ValueGeneratedOnAdd();

        builder.Property(e => e.UserID)
            .IsRequired()
            .HasColumnName("UserID");

        builder.Property(e => e.TokenHash)
            .IsRequired()
            .HasMaxLength(255)
            .HasColumnName("TokenHash");

        builder.Property(e => e.ExpiresAt)
            .IsRequired()
            .HasColumnName("ExpiresAt");

        builder.Property(e => e.CreatedAt)
            .IsRequired()
            .HasColumnName("CreatedAt")
            .HasDefaultValueSql("GETDATE()");

        builder.Property(e => e.IsRevoked)
            .IsRequired()
            .HasColumnName("IsRevoked")
            .HasDefaultValue(false);

        // Relationships
        builder.HasOne(e => e.User)
            .WithMany(e => e.UserSessions)
            .HasForeignKey(e => e.UserID)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

