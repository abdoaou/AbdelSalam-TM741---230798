using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MindBalance.Api.Domain.Entities;

/// <summary>
/// Entity representing a breathing technique
/// </summary>
[Table("BreathingTechniques", Schema = "dbo")]
public class BreathingTechnique
{
    [Key]
    [Column("TechniqueID")]
    public int TechniqueId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    [Column("Description")]
    public string? Description { get; set; }

    [MaxLength(200)]
    [Column("Purpose")]
    public string? Purpose { get; set; }

    [Column("DefaultSessionDuration")]
    public int DefaultSessionDuration { get; set; }

    [MaxLength(20)]
    [Column("Level")]
    public string? Level { get; set; }

    [Column("CycleDuration")]
    public decimal? CycleDuration { get; set; }

    [Column("IsActive")]
    public bool IsActive { get; set; } = true;

    [Column("CreatedAt")]
    public DateTime? CreatedAt { get; set; }

    [Column("UpdatedAt")]
    public DateTime? UpdatedAt { get; set; }

    // Navigation property
    public virtual ICollection<BreathingTechniquePhase> Phases { get; set; } = new List<BreathingTechniquePhase>();
}

