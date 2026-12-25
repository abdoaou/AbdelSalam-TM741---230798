# Database Schema

The full database schema is:
```
MindBalance.Api/database/schema.sql
```

## Setup Instructions

1. Open SQL Server Management Studio (SSMS)
2. Connect to `localhost\SQLEXPRESS`
3. Run `MindBalance.Api/database/schema.sql`
4. Verify `MindBalanceDB` database and tables are created

## Database Structure

- **dbo.Users** - User accounts and authentication
- **dbo.UserSessions** - JWT token storage
- **dbo.BreathingTechniques** - Breathing technique definitions
- **dbo.BreathingTechniquePhases** - Phases for each technique
- **dbo.BreathingSessions** - User breathing practice sessions
- **dbo.YogaLevels** - Yoga and breathing content
- **dbo.UserHistory** - User activity tracking

## Connection String

Update `appsettings.json` with your connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=MindBalanceDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

