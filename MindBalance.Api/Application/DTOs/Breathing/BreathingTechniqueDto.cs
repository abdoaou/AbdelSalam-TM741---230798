namespace MindBalance.Api.Application.DTOs.Breathing;

/// <summary>
/// DTO for breathing technique response
/// </summary>
public class BreathingTechniqueDto
{
    public int TechniqueId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Purpose { get; set; }
    public int DefaultSessionDuration { get; set; }
    public string? Level { get; set; }
    public decimal? CycleDuration { get; set; }
    public bool IsActive { get; set; } = true;
    public List<BreathingPhaseDto> Phases { get; set; } = new();
}

/// <summary>
/// DTO for breathing phase
/// </summary>
public class BreathingPhaseDto
{
    public int PhaseId { get; set; }
    public string PhaseName { get; set; } = string.Empty;
    public decimal Duration { get; set; }
    public int PhaseOrder { get; set; }
}

