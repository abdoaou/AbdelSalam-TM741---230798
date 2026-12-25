using System.ComponentModel.DataAnnotations;

namespace MindBalance.Api.Application.DTOs.User;

/// <summary>
/// DTO for updating user profile
/// </summary>
public class UpdateProfileRequestDto
{
    [MaxLength(100)]
    public string? FullName { get; set; }
}

