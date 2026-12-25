using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MindBalance.Api.Application.DTOs.Yoga;
using MindBalance.Api.Application.Interfaces;
using MindBalance.Api.Infrastructure.Repositories;

namespace MindBalance.Api.Controllers;

[ApiController]
[Route("api/yoga")]
public class YogaLevelsController : ControllerBase
{
    private readonly IYogaLevelService _yogaLevelService;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<YogaLevelsController> _logger;

    public YogaLevelsController(
        IYogaLevelService yogaLevelService,
        IUserRepository userRepository,
        ILogger<YogaLevelsController> logger)
    {
        _yogaLevelService = yogaLevelService;
        _userRepository = userRepository;
        _logger = logger;
    }

    private async Task<bool> IsAdminAsync()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return false;
        }

        var user = await _userRepository.GetByIdAsync(userId);
        return user != null && user.UserType == "Content Helper";
    }

    /// <summary>Public list of active yoga sessions/levels</summary>
    [HttpGet("levels")]
    public async Task<IActionResult> GetActiveLevels([FromQuery] string? category = null, [FromQuery] string? difficulty = null)
    {
        try
        {
            var levels = await _yogaLevelService.GetAllAsync(activeOnly: true);
            if (!string.IsNullOrWhiteSpace(category))
            {
                levels = levels.Where(l => l.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            if (!string.IsNullOrWhiteSpace(difficulty))
            {
                levels = levels.Where(l => l.Difficulty.Equals(difficulty, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            return Ok(new { success = true, data = levels });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading yoga levels");
            return StatusCode(500, new { success = false, error = "Failed to load yoga levels" });
        }
    }

    [HttpGet("levels/{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var level = await _yogaLevelService.GetByIdAsync(id);
        if (level == null || !level.IsActive)
        {
            return NotFound(new { success = false, error = "Yoga level not found" });
        }
        return Ok(new { success = true, data = level });
    }

    [Authorize]
    [HttpGet("admin/levels")]
    public async Task<IActionResult> GetAllForAdmin()
    {
        if (!await IsAdminAsync()) return Forbid();
        var levels = await _yogaLevelService.GetAllAsync(activeOnly: false);
        return Ok(new { success = true, data = levels });
    }

    [Authorize]
    [HttpPost("admin/levels")]
    public async Task<IActionResult> Create([FromBody] UpsertYogaLevelDto request)
    {
        try
        {
            if (!await IsAdminAsync()) return Forbid();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = await _yogaLevelService.CreateAsync(request);
            return StatusCode(201, new { success = true, message = "Yoga session created", data = created });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating yoga level");
            return StatusCode(500, new { success = false, error = "Failed to create yoga session" });
        }
    }

    [Authorize]
    [HttpPut("admin/levels/{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpsertYogaLevelDto request)
    {
        try
        {
            if (!await IsAdminAsync()) return Forbid();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var updated = await _yogaLevelService.UpdateAsync(id, request);
            if (updated == null) return NotFound(new { success = false, error = "Yoga session not found" });

            return Ok(new { success = true, message = "Yoga session updated", data = updated });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating yoga level {Id}", id);
            return StatusCode(500, new { success = false, error = "Failed to update yoga session" });
        }
    }

    [Authorize]
    [HttpDelete("admin/levels/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            if (!await IsAdminAsync()) return Forbid();
            var deleted = await _yogaLevelService.DeleteAsync(id);
            if (!deleted) return NotFound(new { success = false, error = "Yoga session not found" });
            return Ok(new { success = true, message = "Yoga session deactivated" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting yoga level {Id}", id);
            return StatusCode(500, new { success = false, error = "Failed to delete yoga session" });
        }
    }
}
