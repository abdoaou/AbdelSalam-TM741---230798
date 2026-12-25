# LocalDB Connection Troubleshooting

## Current Error
```
getaddrinfo ENOTFOUND (localdb)
```

This means the driver is trying to resolve "(localdb)" as a hostname, which fails.

## Solution: Verify LocalDB is Running

### Step 1: Check if LocalDB is Installed and Running

Open PowerShell and run:
```powershell
sqllocaldb info MSSQLLocalDB
```

**Expected output:**
```
Name:               MSSQLLocalDB
Version:            [version number]
Shared name:        
Owner:              [your username]
Auto-create:        Yes
State:              Running  ← Should say "Running"
Last start time:    [timestamp]
Instance pipe name: np:\\.\pipe\LOCALDB#[ID]#tsql\query
```

### Step 2: Start LocalDB (if not running)

If State shows "Stopped", start it:
```powershell
sqllocaldb start MSSQLLocalDB
```

### Step 3: Verify Connection in SSMS

1. Open SQL Server Management Studio
2. Server name: `(localdb)\MSSQLLocalDB`
3. Authentication: Windows Authentication
4. Click Connect

**If SSMS connects successfully**, the database is working and the issue is with the Node.js connection.

**If SSMS fails to connect**, fix LocalDB first:
- Reinstall SQL Server LocalDB
- Or use a different SQL Server instance

### Step 4: Create Database (if it doesn't exist)

In SSMS, after connecting:
1. Right-click Databases → New Database
2. Name: `MindBalanceDB`
3. Click OK

OR run the schema script:
1. Open `database/schema.sql`
2. Execute it in SSMS

### Step 5: Test Node.js Connection

After verifying LocalDB works in SSMS, try the server again:
```bash
node server.js
```

## Alternative: Use Full SQL Server Instead of LocalDB

If LocalDB continues to have issues, you can use a regular SQL Server instance:

1. Install SQL Server Express (if not installed)
2. Update `backend/config/database.js`:
   ```javascript
   const dbConnectionString = 
     'Server=localhost\\SQLEXPRESS;Database=MindBalanceDB;Trusted_Connection=true;TrustServerCertificate=true;Encrypt=false;';
   ```

## Connection String Format for LocalDB

The connection string format is:
```
Server=(localdb)\MSSQLLocalDB;Database=MindBalanceDB;Trusted_Connection=true;TrustServerCertificate=true;Encrypt=false;
```

**Important:** 
- Use `(localdb)\\MSSQLLocalDB` (with double backslash in JavaScript)
- No password needed (Windows Authentication)
- Must use connection string format, not object config

## Quick Test Commands

```powershell
# Check LocalDB status
sqllocaldb info MSSQLLocalDB

# Start LocalDB
sqllocaldb start MSSQLLocalDB

# List all LocalDB instances
sqllocaldb info

# Stop LocalDB (if needed)
sqllocaldb stop MSSQLLocalDB
```

## Still Not Working?

1. **Reinstall LocalDB:**
   - Download SQL Server Express with LocalDB
   - Reinstall LocalDB component

2. **Use SQL Server Express instead:**
   - Install SQL Server Express
   - Use server name: `localhost\\SQLEXPRESS`
   - Update connection string accordingly

3. **Check Windows Services:**
   - Open `services.msc`
   - Look for "SQL Server (MSSQLLocalDB)"
   - Ensure it's running




