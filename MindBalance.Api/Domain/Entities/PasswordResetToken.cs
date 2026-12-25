using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MindBalance.Api.Domain.Entities;

[Table("PasswordResetTokens", Schema = "dbo")]
public class PasswordResetToken
{
    [Key]
    public int ResetID { get; set; }

    [Required]
    public int UserID { get; set; }

    [Required]
    [MaxLength(64)]
    public string CodeHash { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UsedAt { get; set; }

    public int AttemptCount { get; set; }

    [ForeignKey("UserID")]
    public virtual User User { get; set; } = null!;
}
