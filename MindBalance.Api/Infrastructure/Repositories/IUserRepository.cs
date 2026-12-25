using MindBalance.Api.Domain.Entities;

namespace MindBalance.Api.Infrastructure.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByLoginAsync(string login);
    Task<User?> GetByIdAsync(int userId);
    Task<User?> GetByIdAnyStatusAsync(int userId);
    Task<List<User>> GetPendingTherapistsAsync();
    Task<List<User>> GetTherapistsAsync(string? statusFilter = null);
    Task<AdminStats> GetAdminStatsAsync();
    Task AddAsync(User user);
    Task UpdateAsync(User user);
    Task AddSessionAsync(int userId, string tokenHash, DateTime expiresAt);
    Task AddPasswordResetAsync(PasswordResetToken token);
    Task InvalidatePasswordResetsAsync(int userId);
    Task<PasswordResetToken?> GetActivePasswordResetAsync(int userId);
    Task RevokeUserSessionsAsync(int userId);
    Task SaveChangesAsync();
}

public class AdminStats
{
    public int TotalTherapists { get; set; }
    public int PendingTherapists { get; set; }
    public int ApprovedTherapists { get; set; }
    public int RejectedTherapists { get; set; }
    public int BannedTherapists { get; set; }
    public int DeletedTherapists { get; set; }
    public int WithClinic { get; set; }
    public int TotalPatients { get; set; }
    public int TotalUsers { get; set; }
}
