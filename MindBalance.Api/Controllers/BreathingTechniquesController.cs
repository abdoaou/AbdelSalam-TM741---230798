using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MindBalance.Api.Application.DTOs.Breathing;
using MindBalance.Api.Application.Interfaces;
using MindBalance.Api.Infrastructure.Repositories;

namespace MindBalance.Api.Controllers;

[ApiController]
[Route("api/breathing")]
public class BreathingTechniquesController : ControllerBase
{
    private readonly IBreathingTechniqueService _breathingTechniqueService;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<BreathingTechniquesController> _logger;

    public BreathingTechniquesController(
        IBreathingTechniqueService breathingTechniqueService,
        IUserRepository userRepository,
        ILogger<BreathingTechniquesController> logger)
    {
        _breathingTechniqueService = breathingTechniqueService;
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

    [HttpGet("techniques")]
    public async Task<IActionResult> GetTechniques()
    {
        try
        {
            var techniques = await _breathingTechniqueService.GetAllTechniquesAsync();
            return Ok(new ApiResponse<List<BreathingTechniqueDto>>
            {
                Success = true,
                Data = techniques,
                Message = "Techniques retrieved successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving breathing techniques");
            return StatusCode(500, new ApiResponse<List<BreathingTechniqueDto>>
            {
                Success = false,
                Message = $"An error occurred while retrieving techniques: {ex.Message}"
            });
        }
    }

    [HttpGet("techniques/{id:int}")]
    public async Task<IActionResult> GetTechniqueById(int id)
    {
        try
        {
            var technique = await _breathingTechniqueService.GetTechniqueByIdAsync(id);
            if (technique == null)
            {
                return NotFound(new ApiResponse<BreathingTechniqueDto>
                {
                    Success = false,
                    Message = "Technique not found"
                });
            }

            return Ok(new ApiResponse<BreathingTechniqueDto>
            {
                Success = true,
                Data = technique,
                Message = "Technique retrieved successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving breathing technique {TechniqueId}", id);
            return StatusCode(500, new ApiResponse<BreathingTechniqueDto>
            {
                Success = false,
                Message = "An error occurred while retrieving the technique"
            });
        }
    }

    [Authorize]
    [HttpGet("admin/techniques")]
    public async Task<IActionResult> GetAllForAdmin()
    {
        if (!await IsAdminAsync()) return Forbid();

        var techniques = await _breathingTechniqueService.GetAllTechniquesForAdminAsync();
        return Ok(new { success = true, data = techniques });
    }

    [Authorize]
    [HttpPost("admin/techniques")]
    public async Task<IActionResult> Create([FromBody] UpsertBreathingTechniqueDto request)
    {
        try
        {
            if (!await IsAdminAsync()) return Forbid();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = await _breathingTechniqueService.CreateTechniqueAsync(request);
            return StatusCode(201, new { success = true, message = "Technique created", data = created });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { success = false, error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating breathing technique");
            return StatusCode(500, new { success = false, error = "Failed to create technique" });
        }
    }

    [Authorize]
    [HttpPut("admin/techniques/{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpsertBreathingTechniqueDto request)
    {
        try
        {
            if (!await IsAdminAsync()) return Forbid();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var updated = await _breathingTechniqueService.UpdateTechniqueAsync(id, request);
            if (updated == null) return NotFound(new { success = false, error = "Technique not found" });

            return Ok(new { success = true, message = "Technique updated", data = updated });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { success = false, error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating breathing technique {Id}", id);
            return StatusCode(500, new { success = false, error = "Failed to update technique" });
        }
    }

    [Authorize]
    [HttpDelete("admin/techniques/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            if (!await IsAdminAsync()) return Forbid();
            var deleted = await _breathingTechniqueService.DeleteTechniqueAsync(id);
            if (!deleted) return NotFound(new { success = false, error = "Technique not found" });
            return Ok(new { success = true, message = "Technique deactivated" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting breathing technique {Id}", id);
            return StatusCode(500, new { success = false, error = "Failed to delete technique" });
        }
    }
}

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? Message { get; set; }
}
