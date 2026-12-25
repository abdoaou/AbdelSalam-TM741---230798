using MindBalance.Api.Application.DTOs.Yoga;
using MindBalance.Api.Application.Interfaces;
using MindBalance.Api.Domain.Entities;
using MindBalance.Api.Infrastructure.Repositories;

namespace MindBalance.Api.Application.Services;

public class YogaLevelService : IYogaLevelService
{
    private readonly IYogaLevelRepository _repository;

    public YogaLevelService(IYogaLevelRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<YogaLevelDto>> GetAllAsync(bool activeOnly = false)
    {
        var levels = await _repository.GetAllAsync(activeOnly);
        return levels.Select(Map).ToList();
    }

    public async Task<YogaLevelDto?> GetByIdAsync(int id)
    {
        var level = await _repository.GetByIdAsync(id);
        return level == null ? null : Map(level);
    }

    public async Task<YogaLevelDto> CreateAsync(UpsertYogaLevelDto request)
    {
        var now = DateTime.UtcNow;
        var level = new YogaLevel
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            Difficulty = request.Difficulty.Trim(),
            Category = request.Category.Trim(),
            VideoUrl = string.IsNullOrWhiteSpace(request.VideoUrl) ? null : request.VideoUrl.Trim(),
            ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl) ? null : request.ImageUrl.Trim(),
            Duration = request.Duration,
            IsActive = request.IsActive,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _repository.AddAsync(level);
        await _repository.SaveChangesAsync();
        return Map(level);
    }

    public async Task<YogaLevelDto?> UpdateAsync(int id, UpsertYogaLevelDto request)
    {
        var level = await _repository.GetByIdAsync(id);
        if (level == null) return null;

        level.Name = request.Name.Trim();
        level.Description = request.Description?.Trim();
        level.Difficulty = request.Difficulty.Trim();
        level.Category = request.Category.Trim();
        level.VideoUrl = string.IsNullOrWhiteSpace(request.VideoUrl) ? null : request.VideoUrl.Trim();
        level.ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl) ? null : request.ImageUrl.Trim();
        level.Duration = request.Duration;
        level.IsActive = request.IsActive;
        level.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(level);
        await _repository.SaveChangesAsync();
        return Map(level);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var level = await _repository.GetByIdAsync(id);
        if (level == null) return false;

        level.IsActive = false;
        level.UpdatedAt = DateTime.UtcNow;
        await _repository.UpdateAsync(level);
        await _repository.SaveChangesAsync();
        return true;
    }

    private static YogaLevelDto Map(YogaLevel l) => new()
    {
        LevelId = l.LevelId,
        Name = l.Name,
        Description = l.Description,
        Difficulty = l.Difficulty,
        Category = l.Category,
        VideoUrl = l.VideoUrl,
        ImageUrl = l.ImageUrl,
        Duration = l.Duration,
        IsActive = l.IsActive,
        CreatedAt = l.CreatedAt
    };
}
