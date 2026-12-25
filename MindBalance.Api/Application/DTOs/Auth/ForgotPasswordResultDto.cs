namespace MindBalance.Api.Application.DTOs.Auth;

public class ForgotPasswordResultDto
{
    public string Message { get; set; } = string.Empty;
    public string? DevCode { get; set; }
}
