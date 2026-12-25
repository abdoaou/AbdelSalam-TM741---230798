using System.Security.Cryptography;
using System.Text;
using MindBalance.Api.Application.DTOs.Auth;
using MindBalance.Api.Application.Interfaces;
using MindBalance.Api.Domain.Entities;
using MindBalance.Api.Infrastructure.Repositories;

namespace MindBalance.Api.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;
    private static readonly string[] PhotoExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
    private static readonly string[] DegreeExtensions = { ".pdf", ".jpg", ".jpeg", ".png" };
    private const long MaxFileSize = 8 * 1024 * 1024; // 8MB
    private const int ResetCodeMinutes = 20;
    private const int MaxResetAttempts = 5;
    private const string GenericResetMessage =
        "If an account matches, a reset code is ready. Enter it with your new password.";

    public AuthService(IUserRepository userRepository, IJwtService jwtService)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        var nickname = (request.Nickname ?? request.FullName ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(nickname))
        {
            throw new ArgumentException("Please enter a name or nickname");
        }

        var normalizedEmail = request.IsAnonymous
            ? $"anon_{Guid.NewGuid():N}@anonymous.mindbalance.local"
            : (request.Email ?? string.Empty).Trim().ToLowerInvariant();

        if (!request.IsAnonymous && string.IsNullOrWhiteSpace(normalizedEmail))
        {
            throw new ArgumentException("Email is required unless you register anonymously");
        }

        var existingUser = await _userRepository.GetByEmailAsync(normalizedEmail);
        if (existingUser != null)
        {
            throw new InvalidOperationException("Email already registered");
        }

        if (request.UserType != "Patient")
        {
            throw new ArgumentException("Invalid user type. Public registration is for patients. Therapists must use therapist registration.");
        }

        var existingNickname = await _userRepository.GetByLoginAsync(nickname);
        if (existingNickname != null)
        {
            throw new InvalidOperationException("Nickname already taken");
        }

        if (request.Password.Length < 6 || request.Password.Length > 128)
        {
            throw new ArgumentException("Password must be between 6 and 128 characters");
        }

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password, 10);

        var user = new User
        {
            FullName = nickname,
            DisplayName = nickname,
            IsAnonymous = request.IsAnonymous,
            Email = normalizedEmail,
            PasswordHash = passwordHash,
            UserType = request.UserType,
            ApprovalStatus = "Approved",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsActive = true
        };

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        return await CreateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto> RegisterTherapistAsync(TherapistRegisterRequestDto request, string webRootPath)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var existingUser = await _userRepository.GetByEmailAsync(normalizedEmail);
        if (existingUser != null)
        {
            throw new InvalidOperationException("Email already registered");
        }

        if (request.Password.Length < 6 || request.Password.Length > 128)
        {
            throw new ArgumentException("Password must be between 6 and 128 characters");
        }

        if (request.DegreeDocument == null || request.DegreeDocument.Length == 0)
        {
            throw new ArgumentException("Psychology degree document is required");
        }

        if (request.HasClinic)
        {
            if (string.IsNullOrWhiteSpace(request.ClinicName))
            {
                throw new ArgumentException("Clinic name is required when you have a clinic");
            }
            if (string.IsNullOrWhiteSpace(request.ClinicAddress))
            {
                throw new ArgumentException("Clinic address is required when you have a clinic");
            }
        }

        ValidateFile(request.DegreeDocument, DegreeExtensions, "degree document");
        if (request.LicenseDocument != null && request.LicenseDocument.Length > 0)
        {
            ValidateFile(request.LicenseDocument, DegreeExtensions, "license document");
        }
        if (request.ProfilePhoto != null && request.ProfilePhoto.Length > 0)
        {
            ValidateFile(request.ProfilePhoto, PhotoExtensions, "profile photo");
        }

        var profilesDir = Path.Combine(webRootPath, "uploads", "profiles");
        var degreesDir = Path.Combine(webRootPath, "uploads", "degrees");
        Directory.CreateDirectory(profilesDir);
        Directory.CreateDirectory(degreesDir);

        var stamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        string? profileFileName = null;

        if (request.ProfilePhoto != null && request.ProfilePhoto.Length > 0)
        {
            var photoExt = Path.GetExtension(request.ProfilePhoto.FileName).ToLowerInvariant();
            profileFileName = $"therapist_{stamp}_photo{photoExt}";
            await using var photoStream = new FileStream(Path.Combine(profilesDir, profileFileName), FileMode.Create);
            await request.ProfilePhoto.CopyToAsync(photoStream);
        }

        var degreeExt = Path.GetExtension(request.DegreeDocument.FileName).ToLowerInvariant();
        var degreeFileName = $"therapist_{stamp}_degree{degreeExt}";
        await using (var degreeStream = new FileStream(Path.Combine(degreesDir, degreeFileName), FileMode.Create))
        {
            await request.DegreeDocument.CopyToAsync(degreeStream);
        }

        string? licenseFileName = null;
        if (request.LicenseDocument != null && request.LicenseDocument.Length > 0)
        {
            var licenseExt = Path.GetExtension(request.LicenseDocument.FileName).ToLowerInvariant();
            licenseFileName = $"therapist_{stamp}_license{licenseExt}";
            await using var licenseStream = new FileStream(Path.Combine(degreesDir, licenseFileName), FileMode.Create);
            await request.LicenseDocument.CopyToAsync(licenseStream);
        }

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password, 10);

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = normalizedEmail,
            PasswordHash = passwordHash,
            UserType = "Therapist",
            PhoneNumber = request.PhoneNumber.Trim(),
            Specialization = request.Specialization.Trim(),
            Bio = request.Bio.Trim(),
            YearsOfExperience = request.YearsOfExperience,
            LicenseNumber = string.IsNullOrWhiteSpace(request.LicenseNumber) ? null : request.LicenseNumber.Trim(),
            ProfilePhoto = profileFileName,
            DegreeDocument = degreeFileName,
            LicenseDocument = licenseFileName,
            HasClinic = request.HasClinic,
            ClinicName = request.HasClinic ? request.ClinicName?.Trim() : null,
            ClinicAddress = request.HasClinic ? request.ClinicAddress?.Trim() : null,
            Languages = string.IsNullOrWhiteSpace(request.Languages) ? "English" : request.Languages.Trim(),
            Gender = string.IsNullOrWhiteSpace(request.Gender) ? null : request.Gender.Trim(),
            SessionPrice = request.SessionPrice ?? 50,
            SlidingScaleMin = request.SlidingScaleMin,
            DisplayName = request.FullName.Trim(),
            ApprovalStatus = "Pending",
            IsBanned = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsActive = true
        };

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        return await CreateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var user = await _userRepository.GetByLoginAsync(request.Email);
        if (user == null)
        {
            throw new UnauthorizedAccessException("Invalid email or password");
        }

        if (!user.IsActive)
        {
            throw new UnauthorizedAccessException("Account has been deleted. Please contact support.");
        }

        if (user.IsBanned)
        {
            throw new UnauthorizedAccessException(
                user.BanReason is { Length: > 0 }
                    ? $"Account banned: {user.BanReason}"
                    : "Account has been banned. Please contact support.");
        }

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid email or password");
        }

        if (user.UserType == "Therapist" && user.ApprovalStatus == "Rejected")
        {
            throw new UnauthorizedAccessException(
                user.RejectionReason is { Length: > 0 }
                    ? $"Therapist application rejected: {user.RejectionReason}"
                    : "Therapist application was rejected. Please contact support.");
        }

        user.LastLoginAt = DateTime.UtcNow;
        await _userRepository.UpdateAsync(user);
        await _userRepository.SaveChangesAsync();

        return await CreateAuthResponseAsync(user);
    }

    public async Task<ForgotPasswordResultDto> ForgotPasswordAsync(ForgotPasswordRequestDto request)
    {
        var login = (request.Email ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(login))
        {
            throw new ArgumentException("Email or nickname is required");
        }

        var user = await _userRepository.GetByLoginAsync(login);
        if (user == null || !user.IsActive || user.IsBanned)
        {
            return new ForgotPasswordResultDto { Message = GenericResetMessage };
        }

        await _userRepository.InvalidatePasswordResetsAsync(user.UserID);

        var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
        await _userRepository.AddPasswordResetAsync(new PasswordResetToken
        {
            UserID = user.UserID,
            CodeHash = HashResetCode(code),
            ExpiresAt = DateTime.UtcNow.AddMinutes(ResetCodeMinutes),
            CreatedAt = DateTime.UtcNow,
            AttemptCount = 0
        });
        await _userRepository.SaveChangesAsync();

        return new ForgotPasswordResultDto
        {
            Message = GenericResetMessage,
            DevCode = code
        };
    }

    public async Task ResetPasswordAsync(ResetPasswordRequestDto request)
    {
        var login = (request.Email ?? string.Empty).Trim();
        var code = (request.Code ?? string.Empty).Trim();
        var newPassword = request.NewPassword ?? string.Empty;

        if (string.IsNullOrWhiteSpace(login))
        {
            throw new ArgumentException("Email or nickname is required");
        }

        if (code.Length != 6 || !code.All(char.IsDigit))
        {
            throw new ArgumentException("Enter the 6-digit reset code");
        }

        if (newPassword.Length < 6 || newPassword.Length > 128)
        {
            throw new ArgumentException("Password must be between 6 and 128 characters");
        }

        const string invalid = "Reset code is invalid or expired";
        var user = await _userRepository.GetByLoginAsync(login);
        if (user == null || !user.IsActive || user.IsBanned)
        {
            throw new ArgumentException(invalid);
        }

        var reset = await _userRepository.GetActivePasswordResetAsync(user.UserID);
        if (reset == null)
        {
            throw new ArgumentException(invalid);
        }

        if (!string.Equals(reset.CodeHash, HashResetCode(code), StringComparison.Ordinal))
        {
            reset.AttemptCount += 1;
            if (reset.AttemptCount >= MaxResetAttempts)
            {
                reset.UsedAt = DateTime.UtcNow;
            }
            await _userRepository.SaveChangesAsync();
            throw new ArgumentException(invalid);
        }

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword, 10);
        reset.UsedAt = DateTime.UtcNow;
        await _userRepository.UpdateAsync(user);
        await _userRepository.RevokeUserSessionsAsync(user.UserID);
        await _userRepository.SaveChangesAsync();
    }

    private static string HashResetCode(string code)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(code));
        return Convert.ToHexString(bytes);
    }

    private async Task<AuthResponseDto> CreateAuthResponseAsync(User user)
    {
        var token = _jwtService.GenerateToken(user);
        await _userRepository.AddSessionAsync(user.UserID, _jwtService.HashToken(token), DateTime.UtcNow.AddMinutes(30));

        return new AuthResponseDto
        {
            Token = token,
            User = MapUser(user)
        };
    }

    public static UserDto MapUser(User user) => new()
    {
        UserID = user.UserID,
        FullName = user.FullName,
        Email = user.Email,
        UserType = user.UserType,
        ProfilePhoto = user.ProfilePhoto,
        PhoneNumber = user.PhoneNumber,
        Specialization = user.Specialization,
        Bio = user.Bio,
        YearsOfExperience = user.YearsOfExperience,
        LicenseNumber = user.LicenseNumber,
        DegreeDocument = user.DegreeDocument,
        LicenseDocument = user.LicenseDocument,
        ApprovalStatus = user.ApprovalStatus,
        RejectionReason = user.RejectionReason,
        HasClinic = user.HasClinic,
        ClinicName = user.ClinicName,
        ClinicAddress = user.ClinicAddress,
        IsBanned = user.IsBanned,
        BanReason = user.BanReason,
        IsActive = user.IsActive,
        CreatedAt = user.CreatedAt,
        LastLoginAt = user.LastLoginAt,
        DisplayName = user.DisplayName ?? user.FullName,
        IsAnonymous = user.IsAnonymous,
        Languages = user.Languages,
        Gender = user.Gender,
        SessionPrice = user.SessionPrice,
        SlidingScaleMin = user.SlidingScaleMin,
        ReminderChannel = user.ReminderChannel
    };

    private static void ValidateFile(IFormFile file, string[] allowedExtensions, string label)
    {
        if (file.Length > MaxFileSize)
        {
            throw new ArgumentException($"The {label} must be smaller than 8MB");
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (string.IsNullOrEmpty(extension) || !allowedExtensions.Contains(extension))
        {
            throw new ArgumentException($"Invalid {label} type. Allowed: {string.Join(", ", allowedExtensions)}");
        }
    }
}
