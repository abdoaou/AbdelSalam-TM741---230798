using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MindBalance.Api.Domain.Entities;

/// <summary>
/// Entity representing a phase within a breathing technique
/// </summary>
[Table("BreathingTechniquePhases", Schema = "dbo")]
public class BreathingTechniquePhase
{
    [Key]
    [Column("PhaseID")]
    public int PhaseId { get; set; }

    [Required]
    [Column("TechniqueID")]
    public int TechniqueId { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("PhaseName")]
    public string PhaseName { get; set; } = string.Empty;

    [Column("Duration")] // Database column name is "Duration"
    public decimal DurationSeconds { get; set; }

    [Column("PhaseOrder")]
    public int PhaseOrder { get; set; }

    // Navigation property
    [ForeignKey("TechniqueId")]
    public virtual BreathingTechnique? Technique { get; set; }
}

