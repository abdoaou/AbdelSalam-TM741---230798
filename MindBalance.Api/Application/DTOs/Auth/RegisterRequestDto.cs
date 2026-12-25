using System.ComponentModel.DataAnnotations;

namespace MindBalance.Api.Application.DTOs.Auth;

/// <summary>
/// DTO for user registration request
/// </summary>
public class RegisterRequestDto
{
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Invalid email format")]
    [StringLength(150, ErrorMessage = "Email must not exceed 150 characters")]
    public string? Email { get; set; }

    [StringLength(80)]
    public string? Nickname { get; set; }

    public bool IsAnonymous { get; set; }

    [Required(ErrorMessage = "Password is required")]
    [StringLength(128, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 128 characters")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "User type is required")]
    [RegularExpression("^Patient$", ErrorMessage = "UserType must be 'Patient'")]
    public string UserType { get; set; } = string.Empty;
}

