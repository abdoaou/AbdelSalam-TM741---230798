using Microsoft.EntityFrameworkCore;
using MindBalance.Api.Domain.Entities;
using MindBalance.Api.Infrastructure.Data;

namespace MindBalance.Api.Infrastructure.Repositories;

public class YogaLevelRepository : IYogaLevelRepository
{
    private readonly MindBalanceDbContext _context;

    public YogaLevelRepository(MindBalanceDbContext context)
    {
        _context = context;
    }

    public async Task<List<YogaLevel>> GetAllAsync(bool activeOnly = false)
    {
        var query = _context.YogaLevels.AsQueryable();
        if (activeOnly)
        {
            query = query.Where(l => l.IsActive);
        }

        return await query
            .OrderByDescending(l => l.UpdatedAt)
            .ThenBy(l => l.Name)
            .ToListAsync();
    }

    public async Task<YogaLevel?> GetByIdAsync(int id)
    {
        return await _context.YogaLevels.FirstOrDefaultAsync(l => l.LevelId == id);
    }

    public async Task AddAsync(YogaLevel level)
    {
        await _context.YogaLevels.AddAsync(level);
    }

    public Task UpdateAsync(YogaLevel level)
    {
        _context.YogaLevels.Update(level);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
