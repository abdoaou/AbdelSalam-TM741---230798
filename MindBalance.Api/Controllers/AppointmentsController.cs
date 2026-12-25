using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MindBalance.Api.Domain.Entities;
using MindBalance.Api.Infrastructure.Data;

namespace MindBalance.Api.Controllers;

[ApiController]
[Route("api/appointments")]
[Authorize]
public class AppointmentsController : ControllerBase
{
    private readonly MindBalanceDbContext _db;
    public AppointmentsController(MindBalanceDbContext db) => _db = db;

    private int UserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpGet]
    public async Task<IActionResult> Mine()
    {
        var id = UserId();
        var data = await _db.Appointments
            .Where(a => a.ClientID == id || a.TherapistID == id)
            .OrderBy(a => a.StartsAt)
            .ToListAsync();
        return Ok(new { success = true, data });
    }

    private static bool IsPublicTherapist(User? therapist) =>
        therapist != null
        && therapist.UserType == "Therapist"
        && therapist.ApprovalStatus == "Approved"
        && therapist.IsActive
        && !therapist.IsBanned;

    [HttpGet("slots/{therapistId:int}")]
    public async Task<IActionResult> Slots(int therapistId)
    {
        var therapist = await _db.Users.FindAsync(therapistId);
        if (!IsPublicTherapist(therapist))
            return Ok(new { success = true, data = Array.Empty<AvailabilitySlot>() });

        var data = await _db.AvailabilitySlots
            .Where(s => s.TherapistID == therapistId && !s.IsBooked && s.StartsAt > DateTime.UtcNow)
            .OrderBy(s => s.StartsAt)
            .ToListAsync();
        return Ok(new { success = true, data });
    }

    [HttpPost]
    public async Task<IActionResult> Book([FromBody] Appointment request)
    {
        var id = UserId();
        var slot = request.SlotID.HasValue ? await _db.AvailabilitySlots.FindAsync(request.SlotID.Value) : null;
        if (slot == null || slot.IsBooked)
            return BadRequest(new { success = false, error = "Please choose an available slot" });

        var therapist = await _db.Users.FindAsync(slot.TherapistID);
        if (!IsPublicTherapist(therapist))
            return BadRequest(new { success = false, error = "This therapist is not available for booking" });

        var price = therapist?.SessionPrice ?? 50;
        var type = request.SessionType is "voice" or "chat" ? request.SessionType : "video";

        slot.IsBooked = true;
        var appt = new Appointment
        {
            ClientID = id,
            TherapistID = slot.TherapistID,
            SlotID = slot.SlotID,
            StartsAt = slot.StartsAt,
            EndsAt = slot.EndsAt,
            SessionType = type,
            Status = "scheduled",
            MeetingRoom = $"MindBalance-{slot.TherapistID}-{Guid.NewGuid():N}"[..24],
            Price = price,
            PaymentStatus = "unpaid",
            CreatedAt = DateTime.UtcNow
        };
        _db.Appointments.Add(appt);
        await _db.SaveChangesAsync();

        _db.Notifications.Add(new AppNotification
        {
            UserID = slot.TherapistID,
            Title = "New booking",
            Body = $"A client booked a {type} session.",
            Channel = "inapp",
            CreatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();

        return Ok(new { success = true, data = appt });
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = UserId();
        var appt = await _db.Appointments.FindAsync(id);
        if (appt == null || (appt.ClientID != userId && appt.TherapistID != userId))
            return NotFound(new { success = false, error = "Appointment not found" });

        appt.Status = "cancelled";
        if (appt.SlotID.HasValue)
        {
            var slot = await _db.AvailabilitySlots.FindAsync(appt.SlotID.Value);
            if (slot != null) slot.IsBooked = false;
        }
        await _db.SaveChangesAsync();
        return Ok(new { success = true });
    }
}
