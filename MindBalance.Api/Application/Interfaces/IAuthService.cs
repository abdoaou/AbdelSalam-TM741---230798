using MindBalance.Api.Application.DTOs.Auth;

namespace MindBalance.Api.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request);
    Task<AuthResponseDto> RegisterTherapistAsync(TherapistRegisterRequestDto request, string webRootPath);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
    Task<ForgotPasswordResultDto> ForgotPasswordAsync(ForgotPasswordRequestDto request);
    Task ResetPasswordAsync(ResetPasswordRequestDto request);
}
