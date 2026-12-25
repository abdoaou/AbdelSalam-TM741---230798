using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MindBalance.Api.Domain.Entities;

namespace MindBalance.Api.Infrastructure.Data.Configurations;

/// <summary>
/// EF Core configuration for BreathingTechnique entity
/// </summary>
public class BreathingTechniqueConfiguration : IEntityTypeConfiguration<BreathingTechnique>
{
    public void Configure(EntityTypeBuilder<BreathingTechnique> builder)
    {
        builder.ToTable("BreathingTechniques", "dbo");

        builder.HasKey(e => e.TechniqueId)
            .HasName("PK_BreathingTechniques");

        builder.Property(e => e.TechniqueId)
            .HasColumnName("TechniqueID")
            .ValueGeneratedOnAdd();

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnName("Name");

        builder.Property(e => e.Description)
            .HasMaxLength(500)
            .HasColumnName("Description");

        builder.Property(e => e.Purpose)
            .HasMaxLength(200)
            .HasColumnName("Purpose");

        builder.Property(e => e.DefaultSessionDuration)
            .HasColumnName("DefaultSessionDuration");

        builder.Property(e => e.Level)
            .HasMaxLength(20)
            .HasColumnName("Level");

        builder.Property(e => e.CycleDuration)
            .HasColumnType("decimal(10,2)")
            .HasColumnName("CycleDuration");

        builder.Property(e => e.IsActive)
            .HasColumnName("IsActive")
            .HasDefaultValue(true);

        builder.Property(e => e.CreatedAt)
            .HasColumnType("datetime2")
            .HasColumnName("CreatedAt");

        builder.Property(e => e.UpdatedAt)
            .HasColumnType("datetime2")
            .HasColumnName("UpdatedAt");

        // Relationship with phases
        builder.HasMany(e => e.Phases)
            .WithOne(p => p.Technique)
            .HasForeignKey(p => p.TechniqueId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

