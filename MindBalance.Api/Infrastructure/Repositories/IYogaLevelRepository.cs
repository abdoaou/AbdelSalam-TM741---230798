using MindBalance.Api.Domain.Entities;

namespace MindBalance.Api.Infrastructure.Repositories;

public interface IYogaLevelRepository
{
    Task<List<YogaLevel>> GetAllAsync(bool activeOnly = false);
    Task<YogaLevel?> GetByIdAsync(int id);
    Task AddAsync(YogaLevel level);
    Task UpdateAsync(YogaLevel level);
    Task SaveChangesAsync();
}
