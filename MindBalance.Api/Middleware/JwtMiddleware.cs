using System.Security.Claims;
using MindBalance.Api.Application.Interfaces;

namespace MindBalance.Api.Middleware;

/// <summary>
/// Middleware to validate JWT tokens and attach user claims to request
/// </summary>
public class JwtMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<JwtMiddleware> _logger;

    public JwtMiddleware(RequestDelegate next, ILogger<JwtMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IJwtService jwtService)
    {
        // Skip authentication for public endpoints
        var path = context.Request.Path.Value?.ToLower() ?? "";
        if (path.StartsWith("/api/auth/") || path.StartsWith("/swagger") || path == "/")
        {
            await _next(context);
            return;
        }

        var token = ExtractTokenFromHeader(context.Request);
        
        if (!string.IsNullOrEmpty(token))
        {
            if (jwtService.ValidateToken(token, out int userId))
            {
                // Attach user claims to context
                var claims = new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, userId.ToString())
                };

                var identity = new ClaimsIdentity(claims, "jwt");
                context.User = new ClaimsPrincipal(identity);
            }
            else
            {
                _logger.LogWarning("Invalid JWT token received");
            }
        }

        await _next(context);
    }

    private string? ExtractTokenFromHeader(HttpRequest request)
    {
        var authHeader = request.Headers["Authorization"].FirstOrDefault();
        
        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return authHeader.Substring("Bearer ".Length).Trim();
    }
}

