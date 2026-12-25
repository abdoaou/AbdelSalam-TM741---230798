using MindBalance.Api.Application.DTOs.Yoga;

namespace MindBalance.Api.Application.Interfaces;

public interface IYogaLevelService
{
    Task<List<YogaLevelDto>> GetAllAsync(bool activeOnly = false);
    Task<YogaLevelDto?> GetByIdAsync(int id);
    Task<YogaLevelDto> CreateAsync(UpsertYogaLevelDto request);
    Task<YogaLevelDto?> UpdateAsync(int id, UpsertYogaLevelDto request);
    Task<bool> DeleteAsync(int id);
}
