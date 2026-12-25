using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MindBalance.Api.Domain.Entities;
using MindBalance.Api.Infrastructure.Data;

namespace MindBalance.Api.Controllers;

[ApiController]
[Route("api/workspace")]
[Authorize]
public class TherapistWorkspaceController : ControllerBase
{
    private readonly MindBalanceDbContext _db;
    public TherapistWorkspaceController(MindBalanceDbContext db) => _db = db;

    private int UserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    private async Task<User?> RequireApprovedTherapist()
    {
        var user = await _db.Users.FindAsync(UserId());
        if (user == null || user.UserType != "Therapist" || user.ApprovalStatus != "Approved") return null;
        return user;
    }

    [HttpGet("clients")]
    public async Task<IActionResult> Clients()
    {
        var therapist = await RequireApprovedTherapist();
        if (therapist == null) return Forbid();

        var clientIds = await _db.Appointments.Where(a => a.TherapistID == therapist.UserID).Select(a => a.ClientID).Distinct().ToListAsync();
        var clients = await _db.Users.Where(u => clientIds.Contains(u.UserID)).ToListAsync();
        var moods = await _db.MoodEntries.Where(m => clientIds.Contains(m.UserID)).ToListAsync();
        var briefs = await _db.AiCheckInReports
            .Where(r => clientIds.Contains(r.PatientID))
            .GroupBy(r => r.PatientID)
            .Select(g => new { PatientID = g.Key, CreatedAt = g.Max(x => x.CreatedAt) })
            .ToListAsync();

        var data = clients.Select(c => new
        {
            c.UserID,
            name = c.IsAnonymous ? (c.DisplayName ?? "Anonymous") : c.FullName,
            appointments = _db.Appointments.Count(a => a.TherapistID == therapist.UserID && a.ClientID == c.UserID),
            lastMood = moods.Where(m => m.UserID == c.UserID).OrderByDescending(m => m.CreatedAt).Select(m => m.Score).FirstOrDefault(),
            hasBrief = briefs.Any(b => b.PatientID == c.UserID),
            briefAt = briefs.Where(b => b.PatientID == c.UserID).Select(b => (DateTime?)b.CreatedAt).FirstOrDefault()
        });
        return Ok(new { success = true, data });
    }

    [HttpGet("availability")]
    public async Task<IActionResult> Availability()
    {
        var therapist = await RequireApprovedTherapist();
        if (therapist == null) return Forbid();
        var data = await _db.AvailabilitySlots.Where(s => s.TherapistID == therapist.UserID).OrderBy(s => s.StartsAt).ToListAsync();
        return Ok(new { success = true, data });
    }

    [HttpPost("availability")]
    public async Task<IActionResult> AddSlot([FromBody] AvailabilitySlot request)
    {
        var therapist = await RequireApprovedTherapist();
        if (therapist == null) return Forbid();
        if (request.EndsAt <= request.StartsAt)
            return BadRequest(new { success = false, error = "End time must be after start time" });

        var slot = new AvailabilitySlot
        {
            TherapistID = therapist.UserID,
            StartsAt = request.StartsAt.ToUniversalTime(),
            EndsAt = request.EndsAt.ToUniversalTime(),
            IsBooked = false
        };
        _db.AvailabilitySlots.Add(slot);
        await _db.SaveChangesAsync();
        return Ok(new { success = true, data = slot });
    }

    [HttpGet("notes/{clientId:int}")]
    public async Task<IActionResult> Notes(int clientId)
    {
        var therapist = await RequireApprovedTherapist();
        if (therapist == null) return Forbid();
        var data = await _db.SessionNotes
            .Where(n => n.TherapistID == therapist.UserID && n.ClientID == clientId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
        return Ok(new { success = true, data });
    }

    [HttpPost("notes")]
    public async Task<IActionResult> AddNote([FromBody] SessionNote request)
    {
        var therapist = await RequireApprovedTherapist();
        if (therapist == null) return Forbid();
        var note = new SessionNote
        {
            TherapistID = therapist.UserID,
            ClientID = request.ClientID,
            AppointmentID = request.AppointmentID,
            Body = request.Body,
            CreatedAt = DateTime.UtcNow
        };
        _db.SessionNotes.Add(note);
        await _db.SaveChangesAsync();
        return Ok(new { success = true, data = note });
    }

    [HttpPost("homework")]
    public async Task<IActionResult> AssignHomework([FromBody] HomeworkAssignment request)
    {
        var therapist = await RequireApprovedTherapist();
        if (therapist == null) return Forbid();
        var hw = new HomeworkAssignment
        {
            TherapistID = therapist.UserID,
            ClientID = request.ClientID,
            Title = request.Title,
            Instructions = request.Instructions,
            Status = "assigned",
            CreatedAt = DateTime.UtcNow
        };
        _db.HomeworkAssignments.Add(hw);
        await _db.SaveChangesAsync();
        return Ok(new { success = true, data = hw });
    }

    [HttpGet("earnings")]
    public async Task<IActionResult> Earnings()
    {
        var therapist = await RequireApprovedTherapist();
        if (therapist == null) return Forbid();
        var payments = await _db.Payments.Where(p => p.TherapistID == therapist.UserID && p.Status == "paid").ToListAsync();
        var total = payments.Sum(p => p.Amount);
        return Ok(new
        {
            success = true,
            data = new
            {
                total,
                payoutPending = Math.Round(total * 0.8m, 2),
                platformFee = Math.Round(total * 0.2m, 2),
                payments
            }
        });
    }

    [HttpGet("progress/{clientId:int}")]
    public async Task<IActionResult> Progress(int clientId)
    {
        var therapist = await RequireApprovedTherapist();
        if (therapist == null) return Forbid();
        var moods = await _db.MoodEntries.Where(m => m.UserID == clientId).OrderBy(m => m.CreatedAt).ToListAsync();
        var history = await _db.Appointments.Where(a => a.TherapistID == therapist.UserID && a.ClientID == clientId).OrderByDescending(a => a.StartsAt).ToListAsync();
        var homework = await _db.HomeworkAssignments.Where(h => h.TherapistID == therapist.UserID && h.ClientID == clientId).ToListAsync();
        return Ok(new { success = true, data = new { moods, history, homework } });
    }
}
