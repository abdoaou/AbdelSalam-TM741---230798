using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MindBalance.Api.Application.DTOs.Auth;
using MindBalance.Api.Application.DTOs.User;
using MindBalance.Api.Infrastructure.Repositories;
using System.Security.Claims;

namespace MindBalance.Api.Controllers;

/// <summary>
/// Users controller - handles profile and account management
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize] // Requires authentication
public class UsersController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UsersController> _logger;
    private readonly IWebHostEnvironment _environment;
    private const long MaxFileSize = 5 * 1024 * 1024; // 5MB
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

    public UsersController(
        IUserRepository userRepository,
        ILogger<UsersController> logger,
        IWebHostEnvironment environment)
    {
        _userRepository = userRepository;
        _logger = logger;
        _environment = environment;
    }

    /// <summary>
    /// Get current user ID from JWT token
    /// </summary>
    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            throw new UnauthorizedAccessException("Invalid token");
        }
        return userId;
    }

    /// <summary>
    /// Get current authenticated user profile
    /// GET /api/users/me
    /// </summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCurrentUser()
    {
        try
        {
            var userId = GetCurrentUserId();
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return NotFound(new { success = false, error = "User not found" });
            }

            // Build full URL for profile photo if it exists
            var profilePhotoUrl = user.ProfilePhoto != null
                ? $"{Request.Scheme}://{Request.Host}/uploads/profiles/{user.ProfilePhoto}"
                : null;

            var userDto = new UserDto
            {
                UserID = user.UserID,
                FullName = user.FullName,
                Email = user.Email,
                UserType = user.UserType,
                ProfilePhoto = profilePhotoUrl,
                PhoneNumber = user.PhoneNumber,
                Specialization = user.Specialization,
                Bio = user.Bio,
                YearsOfExperience = user.YearsOfExperience,
                LicenseNumber = user.LicenseNumber,
                DegreeDocument = user.DegreeDocument != null
                    ? $"{Request.Scheme}://{Request.Host}/uploads/degrees/{user.DegreeDocument}"
                    : null,
                ApprovalStatus = user.ApprovalStatus,
                RejectionReason = user.RejectionReason,
                CreatedAt = user.CreatedAt
            };

            return Ok(new
            {
                success = true,
                data = userDto
            });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new { success = false, error = "Invalid token" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting current user");
            return StatusCode(500, new
            {
                success = false,
                error = "Failed to get user information"
            });
        }
    }

    /// <summary>
    /// Upload profile photo
    /// POST /api/users/photo
    /// </summary>
    [HttpPost("photo")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UploadProfilePhoto(IFormFile file)
    {
        try
        {
            var userId = GetCurrentUserId();

            if (file == null || file.Length == 0)
            {
                return BadRequest(new { success = false, error = "No file uploaded" });
            }

            if (file.Length > MaxFileSize)
            {
                return BadRequest(new { success = false, error = "File size must be less than 5MB" });
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
            {
                return BadRequest(new { success = false, error = "Invalid file type. Allowed: JPG, PNG, GIF, WEBP" });
            }

            // Get user
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return NotFound(new { success = false, error = "User not found" });
            }

            // Create uploads directory if it doesn't exist
            // Files are stored in wwwroot/uploads/profiles (relative to ContentRootPath)
            var wwwrootPath = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
            var uploadsDir = Path.Combine(wwwrootPath, "uploads", "profiles");
            
            if (!Directory.Exists(uploadsDir))
            {
                Directory.CreateDirectory(uploadsDir);
            }

            // Delete old photo if exists
            if (!string.IsNullOrEmpty(user.ProfilePhoto))
            {
                var oldPhotoPath = Path.Combine(uploadsDir, user.ProfilePhoto);
                if (System.IO.File.Exists(oldPhotoPath))
                {
                    try
                    {
                        System.IO.File.Delete(oldPhotoPath);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to delete old profile photo: {PhotoPath}", oldPhotoPath);
                    }
                }
            }

            // Generate unique filename: userId_timestamp.extension
            var fileName = $"{userId}_{DateTime.UtcNow:yyyyMMddHHmmss}{extension}";
            var filePath = Path.Combine(uploadsDir, fileName);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Update user profile photo in database
            user.ProfilePhoto = fileName;
            user.UpdatedAt = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);
            await _userRepository.SaveChangesAsync();

            var photoUrl = $"{Request.Scheme}://{Request.Host}/uploads/profiles/{fileName}";

            return Ok(new
            {
                success = true,
                message = "Profile photo uploaded successfully",
                data = new { profilePhoto = photoUrl }
            });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new { success = false, error = "Invalid token" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading profile photo");
            return StatusCode(500, new
            {
                success = false,
                error = "Failed to upload profile photo"
            });
        }
    }

    /// <summary>
    /// Update user profile (full name)
    /// PUT /api/users/profile
    /// </summary>
    [HttpPut("profile")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequestDto request)
    {
        try
        {
            var userId = GetCurrentUserId();
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return NotFound(new { success = false, error = "User not found" });
            }

            // Update full name if provided
            if (!string.IsNullOrWhiteSpace(request.FullName))
            {
                user.FullName = request.FullName.Trim();
            }

            user.UpdatedAt = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);
            await _userRepository.SaveChangesAsync();

            // Build profile photo URL
            var profilePhotoUrl = user.ProfilePhoto != null
                ? $"{Request.Scheme}://{Request.Host}/uploads/profiles/{user.ProfilePhoto}"
                : null;

            var userDto = new UserDto
            {
                UserID = user.UserID,
                FullName = user.FullName,
                Email = user.Email,
                UserType = user.UserType,
                ProfilePhoto = profilePhotoUrl,
                CreatedAt = user.CreatedAt
            };

            return Ok(new
            {
                success = true,
                message = "Profile updated successfully",
                data = userDto
            });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new { success = false, error = "Invalid token" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating profile");
            return StatusCode(500, new
            {
                success = false,
                error = "Failed to update profile"
            });
        }
    }
}

