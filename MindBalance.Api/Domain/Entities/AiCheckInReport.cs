using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MindBalance.Api.Domain.Entities;

[Table("AiCheckInReports", Schema = "dbo")]
public class AiCheckInReport
{
    [Key]
    public int ReportID { get; set; }

    public int PatientID { get; set; }

    public int SessionNumber { get; set; }

    [MaxLength(20)]
    public string RiskLevel { get; set; } = "low";

    public string ReportJson { get; set; } = "{}";

    public DateTime CreatedAt { get; set; }
}
