using System.ComponentModel.DataAnnotations;

namespace MindBalance.Api.Application.DTOs.Yoga;

public class YogaLevelDto
{
    public int LevelId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Difficulty { get; set; } = "Beginner";
    public string Category { get; set; } = "Yoga";
    public string? VideoUrl { get; set; }
    public string? ImageUrl { get; set; }
    public int? Duration { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}

public class UpsertYogaLevelDto
{
    [Required]
    [StringLength(150, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required]
    [RegularExpression("^(Beginner|Intermediate|Advanced)$")]
    public string Difficulty { get; set; } = "Beginner";

    [Required]
    [RegularExpression("^(Yoga|Breathing)$")]
    public string Category { get; set; } = "Yoga";

    [StringLength(500)]
    public string? VideoUrl { get; set; }

    [StringLength(500)]
    public string? ImageUrl { get; set; }

    [Range(1, 300)]
    public int? Duration { get; set; }

    public bool IsActive { get; set; } = true;
}
