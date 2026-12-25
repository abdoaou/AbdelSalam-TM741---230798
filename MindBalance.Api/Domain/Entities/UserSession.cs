using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MindBalance.Api.Domain.Entities;

/// <summary>
/// UserSession entity mapping to dbo.UserSessions table
/// </summary>
[Table("UserSessions", Schema = "dbo")]
public class UserSession
{
    [Key]
    public int SessionID { get; set; }

    [Required]
    public int UserID { get; set; }

    [Required]
    [MaxLength(255)]
    public string TokenHash { get; set; } = string.Empty;

    [Required]
    public DateTime ExpiresAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool IsRevoked { get; set; } = false;

    // Navigation property
    [ForeignKey("UserID")]
    public virtual User User { get; set; } = null!;
}

