namespace MindBalance.Api.Application.DTOs.Auth;

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public UserDto User { get; set; } = null!;
}

public class UserDto
{
    public int UserID { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UserType { get; set; } = string.Empty;
    public string? ProfilePhoto { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Specialization { get; set; }
    public string? Bio { get; set; }
    public int? YearsOfExperience { get; set; }
    public string? LicenseNumber { get; set; }
    public string? DegreeDocument { get; set; }
    public string? LicenseDocument { get; set; }
    public string ApprovalStatus { get; set; } = "Approved";
    public string? RejectionReason { get; set; }
    public bool HasClinic { get; set; }
    public string? ClinicName { get; set; }
    public string? ClinicAddress { get; set; }
    public bool IsBanned { get; set; }
    public string? BanReason { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public string? DisplayName { get; set; }
    public bool IsAnonymous { get; set; }
    public string? Languages { get; set; }
    public string? Gender { get; set; }
    public decimal? SessionPrice { get; set; }
    public decimal? SlidingScaleMin { get; set; }
    public string ReminderChannel { get; set; } = "email";
}
