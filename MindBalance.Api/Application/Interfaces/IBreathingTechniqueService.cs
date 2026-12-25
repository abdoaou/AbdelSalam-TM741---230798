using MindBalance.Api.Application.DTOs.Breathing;

namespace MindBalance.Api.Application.Interfaces;

public interface IBreathingTechniqueService
{
    Task<List<BreathingTechniqueDto>> GetAllTechniquesAsync();
    Task<List<BreathingTechniqueDto>> GetAllTechniquesForAdminAsync();
    Task<BreathingTechniqueDto?> GetTechniqueByIdAsync(int techniqueId);
    Task<BreathingTechniqueDto> CreateTechniqueAsync(UpsertBreathingTechniqueDto request);
    Task<BreathingTechniqueDto?> UpdateTechniqueAsync(int techniqueId, UpsertBreathingTechniqueDto request);
    Task<bool> DeleteTechniqueAsync(int techniqueId);
}
