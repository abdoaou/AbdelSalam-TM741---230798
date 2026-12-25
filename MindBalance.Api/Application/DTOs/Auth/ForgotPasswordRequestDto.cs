using System.ComponentModel.DataAnnotations;

namespace MindBalance.Api.Application.DTOs.Auth;

public class ForgotPasswordRequestDto
{
    [Required(ErrorMessage = "Email or nickname is required")]
    public string Email { get; set; } = string.Empty;
}
