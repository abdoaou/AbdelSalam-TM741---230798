using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MindBalance.Api.Domain.Entities;

[Table("Users", Schema = "dbo")]
public class User
{
    [Key]
    public int UserID { get; set; }

    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [MaxLength(40)]
    public string UserType { get; set; } = string.Empty; // Patient | Content Helper | Therapist

    public string? ProfilePhoto { get; set; }

    [MaxLength(30)]
    public string? PhoneNumber { get; set; }

    [MaxLength(150)]
    public string? Specialization { get; set; }

    [MaxLength(1000)]
    public string? Bio { get; set; }

    public int? YearsOfExperience { get; set; }

    [MaxLength(100)]
    public string? LicenseNumber { get; set; }

    [MaxLength(255)]
    public string? DegreeDocument { get; set; }

    [MaxLength(255)]
    public string? LicenseDocument { get; set; }

    /// <summary>Approved | Pending | Rejected</summary>
    [Required]
    [MaxLength(20)]
    public string ApprovalStatus { get; set; } = "Approved";

    [MaxLength(500)]
    public string? RejectionReason { get; set; }

    public bool HasClinic { get; set; }

    [MaxLength(150)]
    public string? ClinicName { get; set; }

    [MaxLength(300)]
    public string? ClinicAddress { get; set; }

    public bool IsBanned { get; set; }

    [MaxLength(500)]
    public string? BanReason { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? LastLoginAt { get; set; }

    public bool IsActive { get; set; } = true;

    [MaxLength(80)]
    public string? DisplayName { get; set; }

    public bool IsAnonymous { get; set; }

    [MaxLength(200)]
    public string? Languages { get; set; }

    [MaxLength(30)]
    public string? Gender { get; set; }

    public decimal? SessionPrice { get; set; }

    public decimal? SlidingScaleMin { get; set; }

    [MaxLength(20)]
    public string ReminderChannel { get; set; } = "email";

    public virtual ICollection<UserSession> UserSessions { get; set; } = new List<UserSession>();
}
