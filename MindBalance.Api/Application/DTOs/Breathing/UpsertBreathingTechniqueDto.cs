using System.ComponentModel.DataAnnotations;

namespace MindBalance.Api.Application.DTOs.Breathing;

public class UpsertBreathingTechniqueDto
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [StringLength(200)]
    public string? Purpose { get; set; }

    [Range(1, 180)]
    public int DefaultSessionDuration { get; set; } = 5;

    [StringLength(20)]
    public string? Level { get; set; } = "Beginner";

    public decimal? CycleDuration { get; set; }

    public bool IsActive { get; set; } = true;

    [MinLength(1, ErrorMessage = "At least one phase is required")]
    public List<UpsertBreathingPhaseDto> Phases { get; set; } = new();
}

public class UpsertBreathingPhaseDto
{
    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string PhaseName { get; set; } = string.Empty;

    [Range(0.5, 300)]
    public decimal Duration { get; set; }

    [Range(1, 50)]
    public int PhaseOrder { get; set; }
}
