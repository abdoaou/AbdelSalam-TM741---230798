using Microsoft.EntityFrameworkCore;
using MindBalance.Api.Domain.Entities;
using MindBalance.Api.Infrastructure.Data;

namespace MindBalance.Api.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly MindBalanceDbContext _context;

    public UserRepository(MindBalanceDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        // Include banned/inactive so login can return a clear error
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail);
    }

    public async Task<User?> GetByLoginAsync(string login)
    {
        var value = login.Trim().ToLowerInvariant();
        if (value.Contains('@'))
        {
            return await GetByEmailAsync(value);
        }

        return await _context.Users.FirstOrDefaultAsync(u =>
            (u.DisplayName != null && u.DisplayName.ToLower() == value) ||
            u.FullName.ToLower() == value);
    }

    public async Task<User?> GetByIdAsync(int userId)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.UserID == userId && u.IsActive);
    }

    public async Task<User?> GetByIdAnyStatusAsync(int userId)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.UserID == userId);
    }

    public async Task<List<User>> GetPendingTherapistsAsync()
    {
        return await _context.Users
            .Where(u => u.UserType == "Therapist" && u.ApprovalStatus == "Pending" && u.IsActive && !u.IsBanned)
            .OrderBy(u => u.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<User>> GetTherapistsAsync(string? statusFilter = null)
    {
        var query = _context.Users.Where(u => u.UserType == "Therapist");

        if (!string.IsNullOrWhiteSpace(statusFilter))
        {
            var filter = statusFilter.Trim().ToLowerInvariant();
            query = filter switch
            {
                "pending" => query.Where(u => u.ApprovalStatus == "Pending" && u.IsActive && !u.IsBanned),
                "approved" => query.Where(u => u.ApprovalStatus == "Approved" && u.IsActive && !u.IsBanned),
                "rejected" => query.Where(u => u.ApprovalStatus == "Rejected" && u.IsActive && !u.IsBanned),
                "banned" => query.Where(u => u.IsBanned),
                "deleted" => query.Where(u => !u.IsActive),
                "clinic" => query.Where(u => u.HasClinic && u.IsActive),
                _ => query
            };
        }

        return await query
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();
    }

    public async Task<AdminStats> GetAdminStatsAsync()
    {
        var therapists = _context.Users.Where(u => u.UserType == "Therapist");

        return new AdminStats
        {
            TotalTherapists = await therapists.CountAsync(),
            PendingTherapists = await therapists.CountAsync(u => u.ApprovalStatus == "Pending" && u.IsActive && !u.IsBanned),
            ApprovedTherapists = await therapists.CountAsync(u => u.ApprovalStatus == "Approved" && u.IsActive && !u.IsBanned),
            RejectedTherapists = await therapists.CountAsync(u => u.ApprovalStatus == "Rejected" && u.IsActive && !u.IsBanned),
            BannedTherapists = await therapists.CountAsync(u => u.IsBanned),
            DeletedTherapists = await therapists.CountAsync(u => !u.IsActive),
            WithClinic = await therapists.CountAsync(u => u.HasClinic && u.IsActive),
            TotalPatients = await _context.Users.CountAsync(u => u.UserType == "Patient" && u.IsActive),
            TotalUsers = await _context.Users.CountAsync(u => u.IsActive)
        };
    }

    public async Task AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
    }

    public Task UpdateAsync(User user)
    {
        user.UpdatedAt = DateTime.UtcNow;
        _context.Users.Update(user);
        return Task.CompletedTask;
    }

    public async Task AddSessionAsync(int userId, string tokenHash, DateTime expiresAt)
    {
        var session = new UserSession
        {
            UserID = userId,
            TokenHash = tokenHash,
            ExpiresAt = expiresAt,
            CreatedAt = DateTime.UtcNow,
            IsRevoked = false
        };

        await _context.UserSessions.AddAsync(session);
    }

    public async Task AddPasswordResetAsync(PasswordResetToken token)
    {
        await _context.PasswordResetTokens.AddAsync(token);
    }

    public async Task InvalidatePasswordResetsAsync(int userId)
    {
        var openTokens = await _context.PasswordResetTokens
            .Where(t => t.UserID == userId && t.UsedAt == null)
            .ToListAsync();

        var now = DateTime.UtcNow;
        foreach (var token in openTokens)
        {
            token.UsedAt = now;
        }
    }

    public async Task<PasswordResetToken?> GetActivePasswordResetAsync(int userId)
    {
        var now = DateTime.UtcNow;
        return await _context.PasswordResetTokens
            .Where(t => t.UserID == userId && t.UsedAt == null && t.ExpiresAt > now)
            .OrderByDescending(t => t.CreatedAt)
            .FirstOrDefaultAsync();
    }

    public async Task RevokeUserSessionsAsync(int userId)
    {
        var sessions = await _context.UserSessions
            .Where(s => s.UserID == userId && !s.IsRevoked)
            .ToListAsync();

        foreach (var session in sessions)
        {
            session.IsRevoked = true;
        }
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
