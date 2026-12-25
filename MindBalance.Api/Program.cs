using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using MindBalance.Api.Application.Interfaces;
using MindBalance.Api.Application.Services;
using MindBalance.Api.Infrastructure.Data;
using MindBalance.Api.Infrastructure.Repositories;
using MindBalance.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Use camelCase for JSON property names (matches JavaScript convention)
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.WriteIndented = true;
    });
builder.Services.AddEndpointsApiExplorer();

// Swagger/OpenAPI configuration
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MindBalance API",
        Version = "v1",
        Description = "MindBalance Wellness Application API"
    });

    // Add JWT authentication to Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Entity Framework Core configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<MindBalanceDbContext>(options =>
    options.UseSqlServer(connectionString, sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 3,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null);
    }));

// JWT Authentication configuration
var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key not configured");
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "MindBalance";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "MindBalanceUsers";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// Dependency Injection
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IBreathingTechniqueRepository, BreathingTechniqueRepository>();
builder.Services.AddScoped<IBreathingTechniqueService, BreathingTechniqueService>();
builder.Services.AddScoped<IYogaLevelRepository, YogaLevelRepository>();
builder.Services.AddScoped<IYogaLevelService, YogaLevelService>();
builder.Services.AddHostedService<ReminderBackgroundService>();
builder.Services.AddHttpClient("Sam", client =>
{
    var baseUrl = builder.Configuration["Sam:BaseUrl"] ?? "http://127.0.0.1:7861";
    client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromMinutes(4);
});

// CORS configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5500",
                "http://127.0.0.1:5500",
                "http://localhost:5501",
                "http://127.0.0.1:5501",
                "http://localhost:3000",
                "http://127.0.0.1:3000",
                "http://localhost:8080",
                "http://127.0.0.1:8080"
            )
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

// Logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

// Configure the HTTP request pipeline
// Swagger enabled in all environments for easy testing
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "MindBalance API v1");
    c.RoutePrefix = string.Empty; // Swagger UI at root (http://localhost:5000)
    c.DisplayRequestDuration(); // Show request duration
    c.EnableTryItOutByDefault(); // Enable "Try it out" by default
});

// Middleware pipeline
// CORS must be before HTTPS redirection to handle preflight requests
app.UseCors("AllowFrontend");
app.UseHttpsRedirection();

// Configure static file serving
// First, ensure wwwroot exists
var webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
if (!Directory.Exists(webRootPath))
{
    Directory.CreateDirectory(webRootPath);
}

// Create uploads directory structure
var uploadsProfilePath = Path.Combine(webRootPath, "uploads", "profiles");
if (!Directory.Exists(uploadsProfilePath))
{
    Directory.CreateDirectory(uploadsProfilePath);
}

var uploadsDegreesPath = Path.Combine(webRootPath, "uploads", "degrees");
if (!Directory.Exists(uploadsDegreesPath))
{
    Directory.CreateDirectory(uploadsDegreesPath);
}

// Serve static files from wwwroot (this will serve wwwroot/uploads/profiles at /uploads/profiles)
app.UseStaticFiles();

// Also serve uploads from root uploads folder as a fallback (if files are saved there instead of wwwroot)
var rootUploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
if (Directory.Exists(rootUploadsPath))
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(rootUploadsPath),
        RequestPath = "/uploads"
    });
}

app.UseMiddleware<ExceptionMiddleware>();
app.UseMiddleware<JwtMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Health check endpoint
app.MapGet("/api/health", () => new
{
    success = true,
    message = "Server is running",
    timestamp = DateTime.UtcNow
});

// Database connection check (runs asynchronously, doesn't block startup)
_ = Task.Run(async () =>
{
    await Task.Delay(2000); // Wait for app to fully start
    try
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<MindBalanceDbContext>();
        var canConnect = await dbContext.Database.CanConnectAsync();
        if (canConnect)
        {
            await dbContext.Database.ExecuteSqlRawAsync(@"
IF OBJECT_ID('dbo.PasswordResetTokens', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PasswordResetTokens (
        ResetID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        UserID INT NOT NULL,
        CodeHash NVARCHAR(64) NOT NULL,
        ExpiresAt DATETIME2 NOT NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_PasswordResetTokens_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UsedAt DATETIME2 NULL,
        AttemptCount INT NOT NULL CONSTRAINT DF_PasswordResetTokens_AttemptCount DEFAULT (0),
        CONSTRAINT FK_PasswordResetTokens_Users FOREIGN KEY (UserID) REFERENCES dbo.Users(UserID)
    );
    CREATE INDEX IX_PasswordResetTokens_UserID ON dbo.PasswordResetTokens(UserID);
END
IF OBJECT_ID('dbo.AiCheckInReports', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.AiCheckInReports (
        ReportID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        PatientID INT NOT NULL,
        SessionNumber INT NOT NULL,
        RiskLevel NVARCHAR(20) NOT NULL CONSTRAINT DF_AiCheckInReports_RiskLevel DEFAULT ('low'),
        ReportJson NVARCHAR(MAX) NOT NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_AiCheckInReports_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_AiCheckInReports_Users FOREIGN KEY (PatientID) REFERENCES dbo.Users(UserID)
    );
    CREATE INDEX IX_AiCheckInReports_PatientID ON dbo.AiCheckInReports(PatientID, CreatedAt DESC);
END");
            Console.WriteLine("✅ Database connection successful");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Database connection failed: {ex.Message}");
        Console.WriteLine("💡 Make sure:");
        Console.WriteLine("   1. SQL Server (SQLEXPRESS) is running");
        Console.WriteLine("   2. Database MindBalanceDB exists");
        Console.WriteLine("   3. Connection string in appsettings.json is correct");
    }
});

Console.WriteLine("=".PadRight(50, '='));
Console.WriteLine("🚀 MindBalance API Server");
Console.WriteLine("=".PadRight(50, '='));
Console.WriteLine($"✅ Environment: {app.Environment.EnvironmentName}");
Console.WriteLine($"✅ Swagger UI: http://localhost:5000 (or configured port)");
Console.WriteLine("=".PadRight(50, '='));

app.Run();

