using System.ComponentModel.DataAnnotations;

namespace MindBalance.Api.Application.DTOs.Auth;

public class ResetPasswordRequestDto
{
    [Required(ErrorMessage = "Email or nickname is required")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Reset code is required")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "New password is required")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
    [MaxLength(128, ErrorMessage = "Password must be at most 128 characters")]
    public string NewPassword { get; set; } = string.Empty;
}
