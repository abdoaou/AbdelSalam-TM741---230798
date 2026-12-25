# MindBalance API

ASP.NET Core Web API backend for MindBalance wellness application.

## Technology Stack

- **Framework:** ASP.NET Core 8.0 Web API
- **Language:** C#
- **Database:** SQL Server (LocalDB)
- **ORM:** Entity Framework Core
- **Authentication:** JWT (JSON Web Tokens)
- **Password Hashing:** BCrypt
- **Architecture:** Clean Architecture / Layered

## Project Structure

```
MindBalance.Api/
├── Controllers/
│   ├── AuthController.cs           # Login & Register endpoints
│   └── UsersController.cs          # Profile & account management
├── Application/
│   ├── DTOs/
│   │   └── Auth/                   # Data Transfer Objects
│   ├── Interfaces/                 # Service interfaces
│   └── Services/                   # Business logic
├── Domain/
│   └── Entities/                   # Domain models
├── Infrastructure/
│   ├── Data/                       # DbContext & configurations
│   └── Repositories/               # Data access layer
├── Middleware/                     # Custom middleware
├── appsettings.json               # Configuration
└── Program.cs                     # Application entry point
```

## Setup Instructions

### 1. Prerequisites

- .NET 8.0 SDK
- SQL Server LocalDB (or SQL Server Express)
- Visual Studio 2022 or VS Code

### 2. Database Setup

1. Open SQL Server Management Studio (SSMS)
2. Connect to `(localdb)\MSSQLLocalDB`
3. Run the schema script: `database/schema.sql` (from project root)
4. Verify `MindBalanceDB` database exists

### 3. Configuration

Update `appsettings.json` with your database connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=MindBalanceDB;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "YOUR_VERY_LONG_SECURE_SECRET_KEY_HERE",
    "Issuer": "MindBalance",
    "Audience": "MindBalanceUsers",
    "ExpiresInMinutes": 30
  }
}
```

### 4. Run the Application

```bash
cd MindBalance.Api
dotnet restore
dotnet run
```

Or use Visual Studio:
- Open `MindBalance.Api.csproj`
- Press F5 to run

The API will be available at:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger UI: `http://localhost:5000` (root)

## API Endpoints

### Authentication (Public)

#### POST `/api/auth/register`
Register a new user.

**Request:**
```json
{
  "fullName": "John Doe",
  "email": "john@example.com",
  "password": "password123",
  "userType": "Patient"
}
```

**Response:**
```json
{
  "success": true,
  "message": "Registration successful",
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIs...",
    "user": {
      "userID": 1,
      "fullName": "John Doe",
      "email": "john@example.com",
      "userType": "Patient",
      "profilePhoto": null,
      "createdAt": "2024-01-15T10:30:00Z"
    }
  }
}
```

#### POST `/api/auth/login`
Login user.

**Request:**
```json
{
  "email": "john@example.com",
  "password": "password123"
}
```

**Response:**
```json
{
  "success": true,
  "message": "Login successful",
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIs...",
    "user": { ... }
  }
}
```

### Users (Protected - Requires Authentication)

#### GET `/api/users/me`
Get current authenticated user profile.

**Headers:**
```
Authorization: Bearer <token>
```

**Response:**
```json
{
  "success": true,
  "data": {
    "userID": 1,
    "fullName": "John Doe",
    "email": "john@example.com",
    "userType": "Patient",
    "profilePhoto": null,
    "createdAt": "2024-01-15T10:30:00Z"
  }
}
```

## Security Features

### Password Storage
- **Hashing:** BCrypt with 10 salt rounds
- **Storage:** Hashed passwords stored in `dbo.Users.PasswordHash`
- **Never returned:** PasswordHash is never included in API responses

### JWT Tokens
- **Expiration:** 30 minutes (configurable)
- **Storage:** Token hash stored in `dbo.UserSessions`
- **Validation:** Automatic validation via middleware
- **Claims:** UserID, Email, FullName, UserType

### Data Validation
- Input validation via DataAnnotations
- Email format validation
- Password strength requirements (6-128 characters)
- UserType validation (Patient or Content Helper)

## Architecture

### Clean Architecture Layers

1. **Controllers** - HTTP request/response handling
2. **Application** - Business logic and DTOs
3. **Domain** - Entities and domain models
4. **Infrastructure** - Data access and external services

### Data Flow

```
Request → Controller → Service → Repository → DbContext → Database
Response ← Controller ← Service ← Repository ← DbContext ← Database
```

## Development

### Running in Development Mode

```bash
dotnet watch run
```

This enables hot reload - changes are automatically applied.

### Database Migrations (if needed)

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

Note: This project uses existing database schema. Migrations are optional.

## Testing

Use Swagger UI to test endpoints:
1. Navigate to `http://localhost:5000` (root)
2. Try the `/api/auth/register` endpoint
3. Copy the returned token
4. Click "Authorize" button in Swagger
5. Enter: `Bearer <your-token>`
6. Test protected endpoints

## Troubleshooting

### Database Connection Issues

1. Verify LocalDB is running:
   ```powershell
   sqllocaldb info MSSQLLocalDB
   ```

2. Check connection string in `appsettings.json`

3. Ensure database exists in SSMS

### JWT Token Issues

1. Check JWT configuration in `appsettings.json`
2. Ensure token is sent in `Authorization: Bearer <token>` header
3. Verify token hasn't expired (30 minutes default)

## Production Deployment

1. Change JWT Key to a secure random string (at least 32 characters)
2. Update connection string for production database
3. Enable HTTPS
4. Set `ASPNETCORE_ENVIRONMENT=Production`
5. Review and update CORS settings

## License

ISC

