# Setup Instructions - ASP.NET Core API

## Quick Start

### 1. Install .NET 8.0 SDK
Download from: https://dotnet.microsoft.com/download/dotnet/8.0

### 2. Navigate to Project
```bash
cd MindBalance.Api
```

### 3. Restore Packages
```bash
dotnet restore
```

### 4. Configure Database

Update `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=MindBalanceDB;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "YOUR_VERY_LONG_SECURE_SECRET_KEY_AT_LEAST_32_CHARACTERS",
    "Issuer": "MindBalance",
    "Audience": "MindBalanceUsers",
    "ExpiresInMinutes": 30
  }
}
```

### 5. Create Database

1. Open SQL Server Management Studio (SSMS)
2. Connect to `(localdb)\MSSQLLocalDB`
3. Run the schema script (from project root: `database/schema.sql`)
4. Verify `MindBalanceDB` database exists

### 6. Run the API
```bash
dotnet run
```

The API will start at:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger UI: `http://localhost:5000` (root)

## Testing

### Using Swagger UI

1. Navigate to `http://localhost:5000`
2. Try `/api/auth/register` endpoint
3. Copy the returned token
4. Click "Authorize" button
5. Enter: `Bearer <your-token>`
6. Test protected endpoints

### Using Postman/curl

**Register:**
```bash
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "fullName": "John Doe",
    "email": "john@example.com",
    "password": "password123",
    "userType": "Patient"
  }'
```

**Login:**
```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john@example.com",
    "password": "password123"
  }'
```

**Get Current User:**
```bash
curl -X GET http://localhost:5000/api/users/me \
  -H "Authorization: Bearer <your-token>"
```

## Troubleshooting

### Database Connection Issues
- Verify LocalDB is running: `sqllocaldb info MSSQLLocalDB`
- Check connection string in `appsettings.json`
- Ensure database exists in SSMS

### Port Already in Use
Update `Properties/launchSettings.json` to use different ports.

### JWT Token Issues
- Check JWT Key in `appsettings.json` (must be at least 32 characters)
- Verify token format: `Bearer <token>`
- Check token expiration (30 minutes default)

## Project Structure

All backend code is in `MindBalance.Api/` folder:
- Controllers - API endpoints
- Application - Business logic & DTOs
- Domain - Entities
- Infrastructure - Data access
- Middleware - Custom middleware

