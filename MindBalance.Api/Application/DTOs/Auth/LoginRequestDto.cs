using System.ComponentModel.DataAnnotations;

namespace MindBalance.Api.Application.DTOs.Auth;

/// <summary>
/// DTO for user login request
/// </summary>
public class LoginRequestDto
{
    [Required(ErrorMessage = "Email or nickname is required")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    public string Password { get; set; } = string.Empty;
}

