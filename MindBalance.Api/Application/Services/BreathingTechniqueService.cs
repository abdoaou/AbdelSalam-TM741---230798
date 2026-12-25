using MindBalance.Api.Application.DTOs.Breathing;
using MindBalance.Api.Application.Interfaces;
using MindBalance.Api.Domain.Entities;
using MindBalance.Api.Infrastructure.Repositories;

namespace MindBalance.Api.Application.Services;

public class BreathingTechniqueService : IBreathingTechniqueService
{
    private readonly IBreathingTechniqueRepository _repository;

    public BreathingTechniqueService(IBreathingTechniqueRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<BreathingTechniqueDto>> GetAllTechniquesAsync()
    {
        var techniques = await _repository.GetAllActiveTechniquesWithPhasesAsync();
        return techniques.Select(Map).ToList();
    }

    public async Task<List<BreathingTechniqueDto>> GetAllTechniquesForAdminAsync()
    {
        var techniques = await _repository.GetAllTechniquesWithPhasesAsync();
        return techniques.Select(Map).ToList();
    }

    public async Task<BreathingTechniqueDto?> GetTechniqueByIdAsync(int techniqueId)
    {
        var technique = await _repository.GetTechniqueByIdWithPhasesAsync(techniqueId);
        return technique == null ? null : Map(technique);
    }

    public async Task<BreathingTechniqueDto> CreateTechniqueAsync(UpsertBreathingTechniqueDto request)
    {
        ValidatePhases(request);

        var now = DateTime.UtcNow;
        var cycle = request.CycleDuration ?? request.Phases.Sum(p => p.Duration);

        var technique = new BreathingTechnique
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            Purpose = request.Purpose?.Trim(),
            DefaultSessionDuration = request.DefaultSessionDuration,
            Level = string.IsNullOrWhiteSpace(request.Level) ? "Beginner" : request.Level.Trim(),
            CycleDuration = cycle,
            IsActive = request.IsActive,
            CreatedAt = now,
            UpdatedAt = now,
            Phases = request.Phases
                .OrderBy(p => p.PhaseOrder)
                .Select(p => new BreathingTechniquePhase
                {
                    PhaseName = p.PhaseName.Trim(),
                    DurationSeconds = p.Duration,
                    PhaseOrder = p.PhaseOrder
                })
                .ToList()
        };

        await _repository.AddAsync(technique);
        await _repository.SaveChangesAsync();
        return Map(technique);
    }

    public async Task<BreathingTechniqueDto?> UpdateTechniqueAsync(int techniqueId, UpsertBreathingTechniqueDto request)
    {
        ValidatePhases(request);

        var technique = await _repository.GetTechniqueByIdWithPhasesAsync(techniqueId);
        if (technique == null) return null;

        technique.Name = request.Name.Trim();
        technique.Description = request.Description?.Trim();
        technique.Purpose = request.Purpose?.Trim();
        technique.DefaultSessionDuration = request.DefaultSessionDuration;
        technique.Level = string.IsNullOrWhiteSpace(request.Level) ? "Beginner" : request.Level.Trim();
        technique.CycleDuration = request.CycleDuration ?? request.Phases.Sum(p => p.Duration);
        technique.IsActive = request.IsActive;
        technique.UpdatedAt = DateTime.UtcNow;

        if (technique.Phases.Any())
        {
            await _repository.RemovePhasesAsync(technique.Phases.ToList());
            technique.Phases.Clear();
        }

        foreach (var phase in request.Phases.OrderBy(p => p.PhaseOrder))
        {
            technique.Phases.Add(new BreathingTechniquePhase
            {
                TechniqueId = technique.TechniqueId,
                PhaseName = phase.PhaseName.Trim(),
                DurationSeconds = phase.Duration,
                PhaseOrder = phase.PhaseOrder
            });
        }

        await _repository.UpdateAsync(technique);
        await _repository.SaveChangesAsync();
        return Map(technique);
    }

    public async Task<bool> DeleteTechniqueAsync(int techniqueId)
    {
        var technique = await _repository.GetTechniqueByIdWithPhasesAsync(techniqueId);
        if (technique == null) return false;

        technique.IsActive = false;
        technique.UpdatedAt = DateTime.UtcNow;
        await _repository.UpdateAsync(technique);
        await _repository.SaveChangesAsync();
        return true;
    }

    private static void ValidatePhases(UpsertBreathingTechniqueDto request)
    {
        if (request.Phases == null || request.Phases.Count == 0)
        {
            throw new ArgumentException("At least one breathing phase is required");
        }
    }

    private static BreathingTechniqueDto Map(BreathingTechnique t) => new()
    {
        TechniqueId = t.TechniqueId,
        Name = t.Name,
        Description = t.Description,
        Purpose = t.Purpose,
        DefaultSessionDuration = t.DefaultSessionDuration,
        Level = t.Level,
        CycleDuration = t.CycleDuration,
        IsActive = t.IsActive,
        Phases = t.Phases
            .OrderBy(p => p.PhaseOrder)
            .Select(p => new BreathingPhaseDto
            {
                PhaseId = p.PhaseId,
                PhaseName = p.PhaseName,
                Duration = p.DurationSeconds,
                PhaseOrder = p.PhaseOrder
            })
            .ToList()
    };
}
