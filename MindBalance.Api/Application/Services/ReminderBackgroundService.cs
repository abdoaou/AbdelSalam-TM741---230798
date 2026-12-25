using Microsoft.EntityFrameworkCore;
using MindBalance.Api.Domain.Entities;
using MindBalance.Api.Infrastructure.Data;

namespace MindBalance.Api.Application.Services;

public class ReminderBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ReminderBackgroundService> _logger;

    public ReminderBackgroundService(IServiceScopeFactory scopeFactory, ILogger<ReminderBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await SendDueRemindersAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Reminder job failed");
            }

            await Task.Delay(TimeSpan.FromMinutes(2), stoppingToken);
        }
    }

    private async Task SendDueRemindersAsync(CancellationToken stoppingToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<MindBalanceDbContext>();
        var now = DateTime.UtcNow;
        var windowEnd = now.AddHours(24);

        var due = await db.Appointments
            .Where(a => a.Status == "scheduled" && !a.ReminderSent && a.StartsAt > now && a.StartsAt <= windowEnd)
            .ToListAsync(stoppingToken);

        foreach (var appt in due)
        {
            var client = await db.Users.FirstOrDefaultAsync(u => u.UserID == appt.ClientID, stoppingToken);
            var channel = client?.ReminderChannel is "sms" ? "sms" : "email";
            var when = appt.StartsAt.ToLocalTime().ToString("g");

            db.Notifications.Add(new AppNotification
            {
                UserID = appt.ClientID,
                Title = "Session reminder",
                Body = $"Your {appt.SessionType} session starts at {when}.",
                Channel = channel,
                CreatedAt = DateTime.UtcNow
            });

            db.Notifications.Add(new AppNotification
            {
                UserID = appt.TherapistID,
                Title = "Upcoming session",
                Body = $"You have a {appt.SessionType} session at {when}.",
                Channel = "inapp",
                CreatedAt = DateTime.UtcNow
            });

            appt.ReminderSent = true;
            _logger.LogInformation("Queued {Channel} reminder for appointment {Id}", channel, appt.AppointmentID);
        }

        if (due.Count > 0)
        {
            await db.SaveChangesAsync(stoppingToken);
        }
    }
}
