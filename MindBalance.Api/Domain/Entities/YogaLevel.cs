using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MindBalance.Api.Domain.Entities;

[Table("YogaLevels", Schema = "dbo")]
public class YogaLevel
{
    [Key]
    [Column("LevelID")]
    public int LevelId { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    [Required]
    [MaxLength(30)]
    public string Difficulty { get; set; } = "Beginner";

    [Required]
    [MaxLength(30)]
    public string Category { get; set; } = "Yoga";

    [MaxLength(500)]
    public string? VideoUrl { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public int? Duration { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
