using MindBalance.Api.Domain.Entities;

namespace MindBalance.Api.Infrastructure.Repositories;

public interface IBreathingTechniqueRepository
{
    Task<List<BreathingTechnique>> GetAllActiveTechniquesWithPhasesAsync();
    Task<List<BreathingTechnique>> GetAllTechniquesWithPhasesAsync();
    Task<BreathingTechnique?> GetTechniqueByIdWithPhasesAsync(int techniqueId);
    Task AddAsync(BreathingTechnique technique);
    Task UpdateAsync(BreathingTechnique technique);
    Task RemovePhasesAsync(IEnumerable<BreathingTechniquePhase> phases);
    Task SaveChangesAsync();
}
