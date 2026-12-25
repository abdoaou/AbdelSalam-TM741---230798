using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MindBalance.Api.Application.Services;
using MindBalance.Api.Domain.Entities;
using MindBalance.Api.Infrastructure.Repositories;

namespace MindBalance.Api.Controllers;

[ApiController]
[Route("api/therapists")]
[Authorize]
public class TherapistsController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<TherapistsController> _logger;

    public TherapistsController(
        IUserRepository userRepository,
        IWebHostEnvironment environment,
        ILogger<TherapistsController> logger)
    {
        _userRepository = userRepository;
        _environment = environment;
        _logger = logger;
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            throw new UnauthorizedAccessException("Invalid token");
        }
        return userId;
    }

    private async Task<User?> RequireAdminAsync()
    {
        var admin = await _userRepository.GetByIdAsync(GetCurrentUserId());
        if (admin == null || admin.UserType != "Content Helper")
        {
            return null;
        }
        return admin;
    }

    private string? BuildFileUrl(string folder, string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName)) return null;
        return $"{Request.Scheme}://{Request.Host}/uploads/{folder}/{fileName}";
    }

    private object ToDto(User u)
    {
        var dto = AuthService.MapUser(u);
        dto.ProfilePhoto = BuildFileUrl("profiles", u.ProfilePhoto);
        dto.DegreeDocument = BuildFileUrl("degrees", u.DegreeDocument);
        dto.LicenseDocument = BuildFileUrl("degrees", u.LicenseDocument);
        return dto;
    }

    [HttpGet("me/status")]
    public async Task<IActionResult> GetMyStatus()
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(GetCurrentUserId());
            if (user == null) return NotFound(new { success = false, error = "User not found" });
            if (user.UserType != "Therapist")
            {
                return BadRequest(new { success = false, error = "Only therapist accounts use this endpoint" });
            }

            return Ok(new
            {
                success = true,
                data = ToDto(user),
                waitingRoom = user.ApprovalStatus == "Pending"
            });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new { success = false, error = "Invalid token" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting therapist status");
            return StatusCode(500, new { success = false, error = "Failed to load therapist status" });
        }
    }

    /// <summary>Admin dashboard stats</summary>
    [HttpGet("admin/stats")]
    public async Task<IActionResult> GetAdminStats()
    {
        try
        {
            if (await RequireAdminAsync() == null) return Forbid();
            var stats = await _userRepository.GetAdminStatsAsync();
            return Ok(new { success = true, data = stats });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new { success = false, error = "Invalid token" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading admin stats");
            return StatusCode(500, new { success = false, error = "Failed to load stats" });
        }
    }

    /// <summary>List all therapists for admin (optional ?status=pending|approved|rejected|banned|deleted|clinic)</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? status = null)
    {
        try
        {
            if (await RequireAdminAsync() == null) return Forbid();
            var therapists = await _userRepository.GetTherapistsAsync(status);
            return Ok(new
            {
                success = true,
                data = therapists.Select(ToDto).ToList()
            });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new { success = false, error = "Invalid token" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing therapists");
            return StatusCode(500, new { success = false, error = "Failed to load therapists" });
        }
    }

    [HttpGet("pending")]
    public async Task<IActionResult> GetPending()
    {
        try
        {
            if (await RequireAdminAsync() == null) return Forbid();
            var pending = await _userRepository.GetPendingTherapistsAsync();
            return Ok(new { success = true, data = pending.Select(ToDto).ToList() });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new { success = false, error = "Invalid token" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing pending therapists");
            return StatusCode(500, new { success = false, error = "Failed to load pending therapists" });
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            if (await RequireAdminAsync() == null) return Forbid();
            var therapist = await _userRepository.GetByIdAnyStatusAsync(id);
            if (therapist == null || therapist.UserType != "Therapist")
            {
                return NotFound(new { success = false, error = "Therapist not found" });
            }

            return Ok(new { success = true, data = ToDto(therapist) });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new { success = false, error = "Invalid token" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting therapist {Id}", id);
            return StatusCode(500, new { success = false, error = "Failed to load therapist" });
        }
    }

    [HttpPost("{id:int}/approve")]
    public async Task<IActionResult> Approve(int id)
    {
        try
        {
            if (await RequireAdminAsync() == null) return Forbid();

            var therapist = await _userRepository.GetByIdAnyStatusAsync(id);
            if (therapist == null || therapist.UserType != "Therapist")
            {
                return NotFound(new { success = false, error = "Therapist not found" });
            }

            therapist.ApprovalStatus = "Approved";
            therapist.RejectionReason = null;
            therapist.IsBanned = false;
            therapist.BanReason = null;
            therapist.IsActive = true;
            await _userRepository.UpdateAsync(therapist);
            await _userRepository.SaveChangesAsync();

            return Ok(new { success = true, message = "Therapist approved", data = ToDto(therapist) });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new { success = false, error = "Invalid token" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error approving therapist {Id}", id);
            return StatusCode(500, new { success = false, error = "Failed to approve therapist" });
        }
    }

    [HttpPost("{id:int}/reject")]
    public async Task<IActionResult> Reject(int id, [FromBody] AdminActionRequest? request)
    {
        try
        {
            if (await RequireAdminAsync() == null) return Forbid();

            var therapist = await _userRepository.GetByIdAnyStatusAsync(id);
            if (therapist == null || therapist.UserType != "Therapist")
            {
                return NotFound(new { success = false, error = "Therapist not found" });
            }

            therapist.ApprovalStatus = "Rejected";
            therapist.RejectionReason = string.IsNullOrWhiteSpace(request?.Reason)
                ? "Application did not meet verification requirements."
                : request!.Reason.Trim();

            await _userRepository.UpdateAsync(therapist);
            await _userRepository.SaveChangesAsync();

            return Ok(new { success = true, message = "Therapist rejected", data = ToDto(therapist) });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new { success = false, error = "Invalid token" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rejecting therapist {Id}", id);
            return StatusCode(500, new { success = false, error = "Failed to reject therapist" });
        }
    }

    [HttpPost("{id:int}/ban")]
    public async Task<IActionResult> Ban(int id, [FromBody] AdminActionRequest? request)
    {
        try
        {
            if (await RequireAdminAsync() == null) return Forbid();

            var therapist = await _userRepository.GetByIdAnyStatusAsync(id);
            if (therapist == null || therapist.UserType != "Therapist")
            {
                return NotFound(new { success = false, error = "Therapist not found" });
            }

            therapist.IsBanned = true;
            therapist.BanReason = string.IsNullOrWhiteSpace(request?.Reason)
                ? "Account banned by admin."
                : request!.Reason.Trim();

            await _userRepository.UpdateAsync(therapist);
            await _userRepository.SaveChangesAsync();

            return Ok(new { success = true, message = "Therapist banned", data = ToDto(therapist) });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new { success = false, error = "Invalid token" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error banning therapist {Id}", id);
            return StatusCode(500, new { success = false, error = "Failed to ban therapist" });
        }
    }

    [HttpPost("{id:int}/unban")]
    public async Task<IActionResult> Unban(int id)
    {
        try
        {
            if (await RequireAdminAsync() == null) return Forbid();

            var therapist = await _userRepository.GetByIdAnyStatusAsync(id);
            if (therapist == null || therapist.UserType != "Therapist")
            {
                return NotFound(new { success = false, error = "Therapist not found" });
            }

            therapist.IsBanned = false;
            therapist.BanReason = null;
            await _userRepository.UpdateAsync(therapist);
            await _userRepository.SaveChangesAsync();

            return Ok(new { success = true, message = "Therapist unbanned", data = ToDto(therapist) });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new { success = false, error = "Invalid token" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error unbanning therapist {Id}", id);
            return StatusCode(500, new { success = false, error = "Failed to unban therapist" });
        }
    }

    /// <summary>Soft delete therapist account</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            if (await RequireAdminAsync() == null) return Forbid();

            var therapist = await _userRepository.GetByIdAnyStatusAsync(id);
            if (therapist == null || therapist.UserType != "Therapist")
            {
                return NotFound(new { success = false, error = "Therapist not found" });
            }

            therapist.IsActive = false;
            await _userRepository.UpdateAsync(therapist);
            await _userRepository.SaveChangesAsync();

            // Optionally remove uploaded files
            TryDeleteUpload("profiles", therapist.ProfilePhoto);
            TryDeleteUpload("degrees", therapist.DegreeDocument);

            return Ok(new { success = true, message = "Therapist account deleted", data = ToDto(therapist) });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new { success = false, error = "Invalid token" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting therapist {Id}", id);
            return StatusCode(500, new { success = false, error = "Failed to delete therapist" });
        }
    }

    [HttpPost("{id:int}/restore")]
    public async Task<IActionResult> Restore(int id)
    {
        try
        {
            if (await RequireAdminAsync() == null) return Forbid();

            var therapist = await _userRepository.GetByIdAnyStatusAsync(id);
            if (therapist == null || therapist.UserType != "Therapist")
            {
                return NotFound(new { success = false, error = "Therapist not found" });
            }

            therapist.IsActive = true;
            await _userRepository.UpdateAsync(therapist);
            await _userRepository.SaveChangesAsync();

            return Ok(new { success = true, message = "Therapist account restored", data = ToDto(therapist) });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new { success = false, error = "Invalid token" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error restoring therapist {Id}", id);
            return StatusCode(500, new { success = false, error = "Failed to restore therapist" });
        }
    }

    private void TryDeleteUpload(string folder, string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName)) return;
        try
        {
            var webRoot = _environment.WebRootPath
                ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
            var path = Path.Combine(webRoot, "uploads", folder, fileName);
            if (System.IO.File.Exists(path))
            {
                System.IO.File.Delete(path);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not delete upload {Folder}/{File}", folder, fileName);
        }
    }
}

public class AdminActionRequest
{
    public string? Reason { get; set; }
}
