using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace MindBalance.Api.Application.DTOs.Auth;

public class TherapistRegisterRequestDto
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(128, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [StringLength(30, MinimumLength = 6)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string Specialization { get; set; } = string.Empty;

    [Required]
    [StringLength(1000, MinimumLength = 20)]
    public string Bio { get; set; } = string.Empty;

    [Required]
    [Range(0, 60)]
    public int YearsOfExperience { get; set; }

    [StringLength(100)]
    public string? LicenseNumber { get; set; }

    /// <summary>Whether the therapist has a clinic</summary>
    [Required]
    public bool HasClinic { get; set; }

    [StringLength(150)]
    public string? ClinicName { get; set; }

    [StringLength(300)]
    public string? ClinicAddress { get; set; }

    [StringLength(200)]
    public string? Languages { get; set; }

    [StringLength(30)]
    public string? Gender { get; set; }

    public decimal? SessionPrice { get; set; }

    public decimal? SlidingScaleMin { get; set; }

    public IFormFile? ProfilePhoto { get; set; }

    [Required]
    public IFormFile DegreeDocument { get; set; } = null!;

    public IFormFile? LicenseDocument { get; set; }
}
