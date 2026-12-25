using Microsoft.AspNetCore.Mvc;
using MindBalance.Api.Application.DTOs.Auth;
using MindBalance.Api.Application.Interfaces;

namespace MindBalance.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IAuthService authService,
        IWebHostEnvironment environment,
        ILogger<AuthController> logger)
    {
        _authService = authService;
        _environment = environment;
        _logger = logger;
    }

    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _authService.RegisterAsync(request);

            return CreatedAtAction(nameof(Register), new { id = result.User.UserID }, new
            {
                success = true,
                message = "Registration successful",
                data = result
            });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("already"))
        {
            return Conflict(new { success = false, error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { success = false, error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during registration");
            return StatusCode(500, new { success = false, error = "Registration failed. Please try again." });
        }
    }

    /// <summary>
    /// Therapist registration with personal info, photo, and psychology degree document.
    /// Account stays Pending until approved.
    /// </summary>
    [HttpPost("register-therapist")]
    [RequestSizeLimit(10_000_000)]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> RegisterTherapist([FromForm] TherapistRegisterRequestDto request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var webRoot = _environment.WebRootPath
                ?? Path.Combine(_environment.ContentRootPath, "wwwroot");

            var result = await _authService.RegisterTherapistAsync(request, webRoot);

            return StatusCode(StatusCodes.Status201Created, new
            {
                success = true,
                message = "Therapist registration submitted. Your profile is pending review.",
                data = result,
                waitingRoom = true
            });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("already registered"))
        {
            return Conflict(new { success = false, error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { success = false, error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during therapist registration");
            return StatusCode(500, new { success = false, error = "Therapist registration failed. Please try again." });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _authService.LoginAsync(request);
            var pending = result.User.UserType == "Therapist"
                && string.Equals(result.User.ApprovalStatus, "Pending", StringComparison.OrdinalIgnoreCase);

            return Ok(new
            {
                success = true,
                message = pending
                    ? "Login successful. Your therapist profile is still pending approval."
                    : "Login successful",
                data = result,
                waitingRoom = pending
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { success = false, error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login");
            return StatusCode(500, new { success = false, error = "Login failed. Please try again." });
        }
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var firstError = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault();
                return BadRequest(new { success = false, error = firstError ?? "Email or nickname is required" });
            }

            var result = await _authService.ForgotPasswordAsync(request);

            return Ok(new
            {
                success = true,
                message = result.Message,
                data = new
                {
                    devCode = _environment.IsDevelopment() ? result.DevCode : null
                }
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { success = false, error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during password reset request");
            return StatusCode(500, new { success = false, error = "Could not start a password reset. Please try again." });
        }
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var firstError = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault();
                return BadRequest(new { success = false, error = firstError ?? "Please check the reset form and try again." });
            }

            await _authService.ResetPasswordAsync(request);

            return Ok(new
            {
                success = true,
                message = "Password updated. You can sign in with your new password."
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { success = false, error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during password reset");
            return StatusCode(500, new { success = false, error = "Could not update the password. Please try again." });
        }
    }
}
