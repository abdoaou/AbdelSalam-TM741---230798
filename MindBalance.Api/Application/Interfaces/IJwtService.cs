using MindBalance.Api.Domain.Entities;

namespace MindBalance.Api.Application.Interfaces;

/// <summary>
/// Service interface for JWT token operations
/// </summary>
public interface IJwtService
{
    /// <summary>
    /// Generate JWT token for user
    /// </summary>
    string GenerateToken(User user);

    /// <summary>
    /// Validate JWT token
    /// </summary>
    bool ValidateToken(string token, out int userId);

    /// <summary>
    /// Hash token for storage
    /// </summary>
    string HashToken(string token);
}

