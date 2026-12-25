using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MindBalance.Api.Domain.Entities;

[Table("IntakeProfiles")]
public class IntakeProfile
{
    [Key] public int IntakeID { get; set; }
    public int UserID { get; set; }
    public string? Goals { get; set; }
    public string? Concerns { get; set; }
    public string? PreferredLanguage { get; set; }
    public string? PreferredTherapistGender { get; set; }
    public decimal? Budget { get; set; }
    public DateTime UpdatedAt { get; set; }
}

[Table("TherapistReviews")]
public class TherapistReview
{
    [Key] public int ReviewID { get; set; }
    public int TherapistID { get; set; }
    public int ClientID { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}

[Table("AvailabilitySlots")]
public class AvailabilitySlot
{
    [Key] public int SlotID { get; set; }
    public int TherapistID { get; set; }
    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }
    public bool IsBooked { get; set; }
}

[Table("Appointments")]
public class Appointment
{
    [Key] public int AppointmentID { get; set; }
    public int ClientID { get; set; }
    public int TherapistID { get; set; }
    public int? SlotID { get; set; }
    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }
    public string SessionType { get; set; } = "video";
    public string Status { get; set; } = "scheduled";
    public string? MeetingRoom { get; set; }
    public bool ReminderSent { get; set; }
    public decimal Price { get; set; }
    public string PaymentStatus { get; set; } = "unpaid";
    public DateTime CreatedAt { get; set; }
}

[Table("Payments")]
public class Payment
{
    [Key] public int PaymentID { get; set; }
    public int ClientID { get; set; }
    public int TherapistID { get; set; }
    public int? AppointmentID { get; set; }
    public decimal Amount { get; set; }
    public string PackageType { get; set; } = "single";
    public string Status { get; set; } = "paid";
    public DateTime CreatedAt { get; set; }
}

[Table("MoodEntries")]
public class MoodEntry
{
    [Key] public int MoodID { get; set; }
    public int UserID { get; set; }
    public int Score { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; }
}

[Table("JournalEntries")]
public class JournalEntry
{
    [Key] public int JournalID { get; set; }
    public int UserID { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

[Table("HomeworkAssignments")]
public class HomeworkAssignment
{
    [Key] public int HomeworkID { get; set; }
    public int TherapistID { get; set; }
    public int ClientID { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Instructions { get; set; } = string.Empty;
    public string Status { get; set; } = "assigned";
    public DateTime CreatedAt { get; set; }
}

[Table("LibraryItems")]
public class LibraryItem
{
    [Key] public int ItemID { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public string? ContentUrl { get; set; }
    public string? Body { get; set; }
    public bool IsPublished { get; set; } = true;
}

[Table("ChatThreads")]
public class ChatThread
{
    [Key] public int ThreadID { get; set; }
    public int ClientID { get; set; }
    public int TherapistID { get; set; }
    public DateTime CreatedAt { get; set; }
}

[Table("ChatMessages")]
public class ChatMessage
{
    [Key] public int MessageID { get; set; }
    public int ThreadID { get; set; }
    public int SenderID { get; set; }
    public string CipherText { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

[Table("CommunityRooms")]
public class CommunityRoom
{
    [Key] public int RoomID { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public bool IsSupportGroup { get; set; }
    public int? LeaderTherapistID { get; set; }
}

[Table("CommunityMessages")]
public class CommunityMessage
{
    [Key] public int MessageID { get; set; }
    public int RoomID { get; set; }
    public int SenderID { get; set; }
    public string Body { get; set; } = string.Empty;
    public bool IsHidden { get; set; }
    public DateTime CreatedAt { get; set; }
}

[Table("UserBlocks")]
public class UserBlock
{
    [Key] public int BlockID { get; set; }
    public int BlockerID { get; set; }
    public int BlockedID { get; set; }
    public DateTime CreatedAt { get; set; }
}

[Table("ChatReports")]
public class ChatReport
{
    [Key] public int ReportID { get; set; }
    public int ReporterID { get; set; }
    public int? ReportedUserID { get; set; }
    public string ContextType { get; set; } = "community";
    public int? ContextID { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

[Table("SessionNotes")]
public class SessionNote
{
    [Key] public int NoteID { get; set; }
    public int TherapistID { get; set; }
    public int ClientID { get; set; }
    public int? AppointmentID { get; set; }
    public string Body { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

[Table("Notifications")]
public class AppNotification
{
    [Key] public int NotificationID { get; set; }
    public int UserID { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string Channel { get; set; } = "inapp";
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}
