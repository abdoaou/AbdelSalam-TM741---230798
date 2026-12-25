using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MindBalance.Api.Domain.Entities;

namespace MindBalance.Api.Infrastructure.Data.Configurations;

/// <summary>
/// EF Core configuration for BreathingTechniquePhase entity
/// </summary>
public class BreathingTechniquePhaseConfiguration : IEntityTypeConfiguration<BreathingTechniquePhase>
{
    public void Configure(EntityTypeBuilder<BreathingTechniquePhase> builder)
    {
        builder.ToTable("BreathingTechniquePhases", "dbo");

        builder.HasKey(e => e.PhaseId)
            .HasName("PK_BreathingTechniquePhases");

        builder.Property(e => e.PhaseId)
            .HasColumnName("PhaseID")
            .ValueGeneratedOnAdd();

        builder.Property(e => e.TechniqueId)
            .IsRequired()
            .HasColumnName("TechniqueID");

        builder.Property(e => e.PhaseName)
            .IsRequired()
            .HasMaxLength(50)
            .HasColumnName("PhaseName");

        builder.Property(e => e.DurationSeconds)
            .HasColumnType("decimal(10,2)")
            .HasColumnName("Duration"); // Database column is "Duration", not "DurationSeconds"

        builder.Property(e => e.PhaseOrder)
            .HasColumnName("PhaseOrder");

        // Relationship with technique
        builder.HasOne(e => e.Technique)
            .WithMany(t => t.Phases)
            .HasForeignKey(e => e.TechniqueId)
            .OnDelete(DeleteBehavior.Cascade);

        // Index for ordering
        builder.HasIndex(e => new { e.TechniqueId, e.PhaseOrder })
            .HasDatabaseName("IX_BreathingTechniquePhases_TechniqueID_PhaseOrder");
    }
}

