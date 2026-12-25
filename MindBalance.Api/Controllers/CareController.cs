using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MindBalance.Api.Domain.Entities;
using MindBalance.Api.Infrastructure.Data;

namespace MindBalance.Api.Controllers;

[ApiController]
[Route("api/care")]
public class CareController : ControllerBase
{
    private readonly MindBalanceDbContext _db;

    public CareController(MindBalanceDbContext db) => _db = db;

    private int? CurrentUserId()
    {
        var raw = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(raw, out var id) ? id : null;
    }

    private string PhotoUrl(string? file) =>
        string.IsNullOrWhiteSpace(file) ? "" : $"{Request.Scheme}://{Request.Host}/uploads/profiles/{file}";

    [HttpGet("directory")]
    [AllowAnonymous]
    public async Task<IActionResult> Directory([FromQuery] string? language, [FromQuery] string? gender, [FromQuery] decimal? maxPrice)
    {
        var therapists = await _db.Users
            .Where(u => u.UserType == "Therapist" && u.ApprovalStatus == "Approved" && u.IsActive && !u.IsBanned)
            .ToListAsync();

        if (!string.IsNullOrWhiteSpace(language))
            therapists = therapists.Where(t => (t.Languages ?? "").Contains(language, StringComparison.OrdinalIgnoreCase)).ToList();
        if (!string.IsNullOrWhiteSpace(gender))
            therapists = therapists.Where(t => string.Equals(t.Gender, gender, StringComparison.OrdinalIgnoreCase)).ToList();
        if (maxPrice.HasValue)
            therapists = therapists.Where(t => (t.SlidingScaleMin ?? t.SessionPrice ?? 0) <= maxPrice.Value).ToList();

        var ids = therapists.Select(t => t.UserID).ToList();
        var reviews = await _db.TherapistReviews.Where(r => ids.Contains(r.TherapistID)).ToListAsync();

        var data = therapists.Select(t =>
        {
            var tReviews = reviews.Where(r => r.TherapistID == t.UserID).ToList();
            return new
            {
                t.UserID,
                name = t.DisplayName ?? t.FullName,
                photo = PhotoUrl(t.ProfilePhoto),
                t.Specialization,
                t.Languages,
                t.Gender,
                price = t.SessionPrice ?? 50,
                slidingScaleMin = t.SlidingScaleMin,
                t.Bio,
                t.YearsOfExperience,
                isBanned = t.IsBanned,
                rating = tReviews.Count == 0 ? 0 : Math.Round(tReviews.Average(r => r.Rating), 1),
                reviewCount = tReviews.Count,
                reviews = tReviews.OrderByDescending(r => r.CreatedAt).Take(5).Select(r => new { r.Rating, r.Comment, r.CreatedAt })
            };
        });

        return Ok(new { success = true, data });
    }

    [Authorize]
    [HttpGet("intake")]
    public async Task<IActionResult> GetIntake()
    {
        var id = CurrentUserId()!.Value;
        var intake = await _db.IntakeProfiles.FirstOrDefaultAsync(i => i.UserID == id);
        return Ok(new { success = true, data = intake });
    }

    [Authorize]
    [HttpPost("intake")]
    public async Task<IActionResult> SaveIntake([FromBody] IntakeProfile request)
    {
        var id = CurrentUserId()!.Value;
        var intake = await _db.IntakeProfiles.FirstOrDefaultAsync(i => i.UserID == id);
        if (intake == null)
        {
            intake = new IntakeProfile { UserID = id };
            _db.IntakeProfiles.Add(intake);
        }
        intake.Goals = request.Goals;
        intake.Concerns = request.Concerns;
        intake.PreferredLanguage = request.PreferredLanguage;
        intake.PreferredTherapistGender = request.PreferredTherapistGender;
        intake.Budget = request.Budget;
        intake.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(new { success = true, data = intake });
    }

    [Authorize]
    [HttpGet("matches")]
    public async Task<IActionResult> Matches()
    {
        var id = CurrentUserId()!.Value;
        var intake = await _db.IntakeProfiles.FirstOrDefaultAsync(i => i.UserID == id);
        var therapists = await _db.Users
            .Where(u => u.UserType == "Therapist" && u.ApprovalStatus == "Approved" && u.IsActive && !u.IsBanned)
            .ToListAsync();
        var reviews = await _db.TherapistReviews.ToListAsync();

        var ranked = therapists.Select(t =>
        {
            var score = 0;
            if (intake != null)
            {
                if (!string.IsNullOrWhiteSpace(intake.PreferredLanguage) &&
                    (t.Languages ?? "").Contains(intake.PreferredLanguage, StringComparison.OrdinalIgnoreCase))
                    score += 30;
                if (!string.IsNullOrWhiteSpace(intake.PreferredTherapistGender) &&
                    !string.Equals(intake.PreferredTherapistGender, "any", StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(t.Gender, intake.PreferredTherapistGender, StringComparison.OrdinalIgnoreCase))
                    score += 20;
                var price = t.SlidingScaleMin ?? t.SessionPrice ?? 50;
                if (intake.Budget.HasValue && price <= intake.Budget.Value) score += 25;
                var hay = $"{t.Specialization} {t.Bio}".ToLowerInvariant();
                foreach (var word in (intake.Concerns ?? "").ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries))
                {
                    if (word.Length > 3 && hay.Contains(word)) score += 5;
                }
            }
            var tReviews = reviews.Where(r => r.TherapistID == t.UserID).ToList();
            if (tReviews.Count > 0) score += (int)tReviews.Average(r => r.Rating);
            return new
            {
                t.UserID,
                name = t.DisplayName ?? t.FullName,
                photo = PhotoUrl(t.ProfilePhoto),
                t.Specialization,
                t.Languages,
                t.Gender,
                price = t.SessionPrice ?? 50,
                slidingScaleMin = t.SlidingScaleMin,
                rating = tReviews.Count == 0 ? 0 : Math.Round(tReviews.Average(r => r.Rating), 1),
                score
            };
        }).OrderByDescending(x => x.score).ToList();

        return Ok(new { success = true, data = ranked });
    }

    [Authorize]
    [HttpPost("reviews")]
    public async Task<IActionResult> AddReview([FromBody] TherapistReview request)
    {
        var id = CurrentUserId()!.Value;
        if (request.Rating < 1 || request.Rating > 5)
            return BadRequest(new { success = false, error = "Rating must be 1-5" });

        var therapist = await _db.Users.FindAsync(request.TherapistID);
        if (therapist == null || therapist.UserType != "Therapist" || therapist.ApprovalStatus != "Approved" || !therapist.IsActive || therapist.IsBanned)
            return BadRequest(new { success = false, error = "This therapist is not available for reviews" });

        _db.TherapistReviews.Add(new TherapistReview
        {
            TherapistID = request.TherapistID,
            ClientID = id,
            Rating = request.Rating,
            Comment = request.Comment,
            CreatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();
        return Ok(new { success = true });
    }

    [Authorize]
    [HttpGet("mood")]
    public async Task<IActionResult> Mood()
    {
        var id = CurrentUserId()!.Value;
        var data = await _db.MoodEntries.Where(m => m.UserID == id).OrderByDescending(m => m.CreatedAt).Take(30).ToListAsync();
        return Ok(new { success = true, data });
    }

    [Authorize]
    [HttpPost("mood")]
    public async Task<IActionResult> AddMood([FromBody] MoodEntry request)
    {
        var id = CurrentUserId()!.Value;
        var entry = new MoodEntry { UserID = id, Score = request.Score, Note = request.Note, CreatedAt = DateTime.UtcNow };
        _db.MoodEntries.Add(entry);
        await _db.SaveChangesAsync();
        return Ok(new { success = true, data = entry });
    }

    [Authorize]
    [HttpGet("journal")]
    public async Task<IActionResult> Journal()
    {
        var id = CurrentUserId()!.Value;
        var data = await _db.JournalEntries.Where(j => j.UserID == id).OrderByDescending(j => j.CreatedAt).ToListAsync();
        return Ok(new { success = true, data });
    }

    [Authorize]
    [HttpPost("journal")]
    public async Task<IActionResult> AddJournal([FromBody] JournalEntry request)
    {
        var id = CurrentUserId()!.Value;
        var entry = new JournalEntry { UserID = id, Title = request.Title, Body = request.Body, CreatedAt = DateTime.UtcNow };
        _db.JournalEntries.Add(entry);
        await _db.SaveChangesAsync();
        return Ok(new { success = true, data = entry });
    }

    [Authorize]
    [HttpGet("homework")]
    public async Task<IActionResult> Homework()
    {
        var id = CurrentUserId()!.Value;
        var user = await _db.Users.FindAsync(id);
        var query = user?.UserType == "Therapist"
            ? _db.HomeworkAssignments.Where(h => h.TherapistID == id)
            : _db.HomeworkAssignments.Where(h => h.ClientID == id);
        var data = await query.OrderByDescending(h => h.CreatedAt).ToListAsync();
        return Ok(new { success = true, data });
    }

    [Authorize]
    [HttpPost("homework/{homeworkId:int}/complete")]
    public async Task<IActionResult> CompleteHomework(int homeworkId)
    {
        var id = CurrentUserId()!.Value;
        var hw = await _db.HomeworkAssignments.FirstOrDefaultAsync(h => h.HomeworkID == homeworkId && h.ClientID == id);
        if (hw == null) return NotFound(new { success = false, error = "Homework not found" });
        hw.Status = "completed";
        await _db.SaveChangesAsync();
        return Ok(new { success = true });
    }

    [HttpGet("library")]
    [AllowAnonymous]
    public async Task<IActionResult> Library([FromQuery] string? category)
    {
        var query = _db.LibraryItems.Where(i => i.IsPublished);
        if (!string.IsNullOrWhiteSpace(category)) query = query.Where(i => i.Category == category);
        var data = await query.OrderBy(i => i.Category).ThenBy(i => i.Title).ToListAsync();
        return Ok(new { success = true, data });
    }

    [Authorize]
    [HttpPost("pay")]
    public async Task<IActionResult> Pay([FromBody] Payment request)
    {
        var id = CurrentUserId()!.Value;
        var payment = new Payment
        {
            ClientID = id,
            TherapistID = request.TherapistID,
            AppointmentID = request.AppointmentID,
            Amount = request.Amount,
            PackageType = string.IsNullOrWhiteSpace(request.PackageType) ? "single" : request.PackageType,
            Status = "paid",
            CreatedAt = DateTime.UtcNow
        };
        _db.Payments.Add(payment);
        if (request.AppointmentID.HasValue)
        {
            var appt = await _db.Appointments.FindAsync(request.AppointmentID.Value);
            if (appt != null && appt.ClientID == id) appt.PaymentStatus = "paid";
        }
        await _db.SaveChangesAsync();
        return Ok(new { success = true, data = payment, message = "Payment recorded (demo checkout)." });
    }

    [Authorize]
    [HttpGet("notifications")]
    public async Task<IActionResult> Notifications()
    {
        var id = CurrentUserId()!.Value;
        var data = await _db.Notifications.Where(n => n.UserID == id).OrderByDescending(n => n.CreatedAt).Take(30).ToListAsync();
        return Ok(new { success = true, data });
    }

    [Authorize]
    [HttpPost("reminder-channel")]
    public async Task<IActionResult> SetReminderChannel([FromBody] Dictionary<string, string> body)
    {
        var id = CurrentUserId()!.Value;
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();
        var channel = body.GetValueOrDefault("channel") ?? "email";
        user.ReminderChannel = channel is "sms" ? "sms" : "email";
        if (body.TryGetValue("phone", out var phone) && !string.IsNullOrWhiteSpace(phone))
            user.PhoneNumber = phone.Trim();
        await _db.SaveChangesAsync();
        return Ok(new { success = true, channel = user.ReminderChannel, phone = user.PhoneNumber });
    }
}
