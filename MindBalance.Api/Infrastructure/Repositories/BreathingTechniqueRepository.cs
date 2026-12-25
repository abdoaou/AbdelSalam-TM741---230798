using Microsoft.EntityFrameworkCore;
using MindBalance.Api.Domain.Entities;
using MindBalance.Api.Infrastructure.Data;

namespace MindBalance.Api.Infrastructure.Repositories;

public class BreathingTechniqueRepository : IBreathingTechniqueRepository
{
    private readonly MindBalanceDbContext _context;

    public BreathingTechniqueRepository(MindBalanceDbContext context)
    {
        _context = context;
    }

    public async Task<List<BreathingTechnique>> GetAllActiveTechniquesWithPhasesAsync()
    {
        var techniques = await _context.BreathingTechniques
            .Where(t => t.IsActive)
            .Include(t => t.Phases)
            .OrderBy(t => t.Name)
            .ToListAsync();

        foreach (var technique in techniques)
        {
            technique.Phases = technique.Phases.OrderBy(p => p.PhaseOrder).ToList();
        }

        return techniques;
    }

    public async Task<List<BreathingTechnique>> GetAllTechniquesWithPhasesAsync()
    {
        var techniques = await _context.BreathingTechniques
            .Include(t => t.Phases)
            .OrderByDescending(t => t.UpdatedAt)
            .ThenBy(t => t.Name)
            .ToListAsync();

        foreach (var technique in techniques)
        {
            technique.Phases = technique.Phases.OrderBy(p => p.PhaseOrder).ToList();
        }

        return techniques;
    }

    public async Task<BreathingTechnique?> GetTechniqueByIdWithPhasesAsync(int techniqueId)
    {
        var technique = await _context.BreathingTechniques
            .Include(t => t.Phases)
            .FirstOrDefaultAsync(t => t.TechniqueId == techniqueId);

        if (technique != null)
        {
            technique.Phases = technique.Phases.OrderBy(p => p.PhaseOrder).ToList();
        }

        return technique;
    }

    public async Task AddAsync(BreathingTechnique technique)
    {
        await _context.BreathingTechniques.AddAsync(technique);
    }

    public Task UpdateAsync(BreathingTechnique technique)
    {
        _context.BreathingTechniques.Update(technique);
        return Task.CompletedTask;
    }

    public Task RemovePhasesAsync(IEnumerable<BreathingTechniquePhase> phases)
    {
        _context.BreathingTechniquePhases.RemoveRange(phases);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
