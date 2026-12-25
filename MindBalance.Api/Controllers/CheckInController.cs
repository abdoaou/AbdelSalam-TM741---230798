using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MindBalance.Api.Domain.Entities;
using MindBalance.Api.Infrastructure.Data;

namespace MindBalance.Api.Controllers;

[ApiController]
[Route("api/checkin")]
[Authorize]
public class CheckInController : ControllerBase
{
    private readonly MindBalanceDbContext _db;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<CheckInController> _logger;

    public CheckInController(
        MindBalanceDbContext db,
        IHttpClientFactory httpClientFactory,
        ILogger<CheckInController> logger)
    {
        _db = db;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    private int UserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpGet("status")]
    public async Task<IActionResult> Status()
    {
        var patient = await RequirePatient();
        if (patient == null) return Forbid();

        var latest = await _db.AiCheckInReports
            .Where(r => r.PatientID == patient.UserID)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new { r.SessionNumber, r.CreatedAt })
            .FirstOrDefaultAsync();

        object? current = null;
        try
        {
            current = await CallSam("/v1/sessions/current", new { userId = SamUserId(patient.UserID) });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Sam status check failed");
        }

        return Ok(new
        {
            success = true,
            data = new
            {
                hasCompletedCheckIn = latest != null,
                lastSession = latest?.SessionNumber,
                lastCompletedAt = latest?.CreatedAt,
                active = current
            }
        });
    }

    [HttpPost("start")]
    public async Task<IActionResult> Start()
    {
        var patient = await RequirePatient();
        if (patient == null) return Forbid();

        try
        {
            var data = await CallSam("/v1/sessions/start", new { userId = SamUserId(patient.UserID) });
            return Ok(new { success = true, data });
        }
        catch (Exception ex)
        {
            return SamUnavailable(ex);
        }
    }

    [HttpPost("message")]
    public async Task<IActionResult> Message([FromBody] CheckInMessageRequest request)
    {
        var patient = await RequirePatient();
        if (patient == null) return Forbid();

        var text = (request.Message ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(text))
            return BadRequest(new { success = false, error = "Please write a message." });

        try
        {
            var data = await CallSam("/v1/sessions/message", new
            {
                userId = SamUserId(patient.UserID),
                message = text
            });
            return Ok(new { success = true, data });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { success = false, error = ex.Message });
        }
        catch (Exception ex)
        {
            return SamUnavailable(ex);
        }
    }

    [HttpPost("end")]
    public async Task<IActionResult> End()
    {
        var patient = await RequirePatient();
        if (patient == null) return Forbid();

        try
        {
            var data = await CallSam("/v1/sessions/end", new { userId = SamUserId(patient.UserID) });
            var session = data.TryGetProperty("session", out var sessionEl) ? sessionEl.GetInt32() : 1;
            var risk = data.TryGetProperty("riskLevel", out var riskEl) ? riskEl.GetString() ?? "low" : "low";
            var reportJson = data.TryGetProperty("report", out var reportEl)
                ? reportEl.GetRawText()
                : "{}";

            var row = new AiCheckInReport
            {
                PatientID = patient.UserID,
                SessionNumber = session,
                RiskLevel = risk,
                ReportJson = reportJson,
                CreatedAt = DateTime.UtcNow
            };
            _db.AiCheckInReports.Add(row);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Your check-in was saved for your therapist to review before the session.",
                data = new
                {
                    session,
                    completedAt = row.CreatedAt
                }
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { success = false, error = ex.Message });
        }
        catch (Exception ex)
        {
            return SamUnavailable(ex);
        }
    }

    [HttpGet("brief/{clientId:int}")]
    public async Task<IActionResult> Brief(int clientId)
    {
        var therapist = await RequireApprovedTherapist();
        if (therapist == null) return Forbid();

        var linked = await _db.Appointments.AnyAsync(a => a.TherapistID == therapist.UserID && a.ClientID == clientId);
        if (!linked) return Forbid();

        var client = await _db.Users.FirstOrDefaultAsync(u => u.UserID == clientId);
        if (client == null) return NotFound(new { success = false, error = "Client not found." });

        var latest = await _db.AiCheckInReports
            .Where(r => r.PatientID == clientId)
            .OrderByDescending(r => r.CreatedAt)
            .FirstOrDefaultAsync();

        if (latest == null)
        {
            return Ok(new
            {
                success = true,
                data = new
                {
                    clientId,
                    clientName = client.IsAnonymous ? (client.DisplayName ?? "Anonymous") : client.FullName,
                    hasBrief = false
                }
            });
        }

        using var doc = JsonDocument.Parse(string.IsNullOrWhiteSpace(latest.ReportJson) ? "{}" : latest.ReportJson);
        return Ok(new
        {
            success = true,
            data = new
            {
                clientId,
                clientName = client.IsAnonymous ? (client.DisplayName ?? "Anonymous") : client.FullName,
                hasBrief = true,
                session = latest.SessionNumber,
                riskLevel = latest.RiskLevel,
                completedAt = latest.CreatedAt,
                report = doc.RootElement.Clone()
            }
        });
    }

    private async Task<User?> RequirePatient()
    {
        var user = await _db.Users.FindAsync(UserId());
        if (user == null || user.UserType != "Patient" || !user.IsActive || user.IsBanned) return null;
        return user;
    }

    private async Task<User?> RequireApprovedTherapist()
    {
        var user = await _db.Users.FindAsync(UserId());
        if (user == null || user.UserType != "Therapist" || user.ApprovalStatus != "Approved" || !user.IsActive || user.IsBanned)
            return null;
        return user;
    }

    private static string SamUserId(int patientId) => $"mindbalance-{patientId}";

    private async Task<JsonElement> CallSam(string path, object body)
    {
        var client = _httpClientFactory.CreateClient("Sam");
        using var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
        content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        using var response = await client.PostAsync(path, content);
        var raw = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(string.IsNullOrWhiteSpace(raw) ? "{}" : raw);
        var root = doc.RootElement.Clone();

        if (!response.IsSuccessStatusCode || (root.TryGetProperty("success", out var ok) && ok.ValueKind == JsonValueKind.False))
        {
            var error = root.TryGetProperty("error", out var err) ? err.GetString() : "The check-in assistant could not complete that step.";
            if ((int)response.StatusCode >= 400 && (int)response.StatusCode < 500)
                throw new InvalidOperationException(error);
            throw new HttpRequestException(error);
        }

        if (root.TryGetProperty("data", out var data))
            return data.Clone();
        return root;
    }

    private IActionResult SamUnavailable(Exception ex)
    {
        _logger.LogError(ex, "Sam check-in service call failed");
        return StatusCode(503, new
        {
            success = false,
            error = "The check-in assistant is not available right now. Please try again in a moment."
        });
    }
}

public class CheckInMessageRequest
{
    public string Message { get; set; } = string.Empty;
}
