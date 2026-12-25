# Database Connection Fix Guide

## The Problem

The error you're seeing is:
```
Failed to connect to localhost\MSSQLLocalDB in 30000ms
```

This happens because the connection string format doesn't match your SQL Server setup.

## Solution: Configure Your Database Connection

You have two options:

### Option 1: If you're using SQL Server LocalDB

The connection should work with the current setup, but you need to make sure:
1. LocalDB is running (it is, based on your check)
2. The database `MindBalanceDB` exists
3. You've run the `database/schema.sql` script

**To verify:**
1. Open SQL Server Management Studio (SSMS)
2. Connect to: `(localdb)\MSSQLLocalDB`
3. Check if `MindBalanceDB` database exists
4. If not, run `database/schema.sql` in SSMS

### Option 2: If you're using a different SQL Server instance

If you're using a regular SQL Server (not LocalDB), create a `.env` file in the project root:

```env
# For SQL Server Express (default instance)
DB_SERVER=localhost
DB_NAME=MindBalanceDB
DB_INSTANCE=

# OR for SQL Server Express named instance
DB_SERVER=localhost
DB_NAME=MindBalanceDB
DB_INSTANCE=SQLEXPRESS

# OR for a remote SQL Server
DB_SERVER=your-server-name
DB_NAME=MindBalanceDB
DB_INSTANCE=

# If using SQL Authentication (not Windows Auth)
DB_USER=sa
DB_PASSWORD=YourPassword123
```

### Option 3: If you're using SQL Server with SQL Authentication

If you need to use username/password instead of Windows Authentication, update `backend/config/database.js`:

Uncomment and modify the SQL Authentication section, or add to `.env`:
```env
DB_SERVER=localhost
DB_NAME=MindBalanceDB
DB_USER=sa
DB_PASSWORD=YourPassword123
DB_INSTANCE=
```

## Quick Fix Steps

1. **Find out what SQL Server you're using:**
   - Open SSMS
   - Look at the server name you connect to
   - Is it `(localdb)\MSSQLLocalDB` or something else?

2. **Create `.env` file** in project root with your settings:
   ```env
   DB_SERVER=localhost
   DB_NAME=MindBalanceDB
   DB_INSTANCE=MSSQLLocalDB
   ```

3. **Or if using regular SQL Server:**
   ```env
   DB_SERVER=localhost
   DB_NAME=MindBalanceDB
   DB_INSTANCE=SQLEXPRESS
   ```

4. **Restart the server:**
   ```bash
   node server.js
   ```

## Common SQL Server Connection Formats

- **LocalDB:** `(localdb)\MSSQLLocalDB` → Use `DB_SERVER=localhost` and `DB_INSTANCE=MSSQLLocalDB`
- **SQL Express:** `localhost\SQLEXPRESS` → Use `DB_SERVER=localhost` and `DB_INSTANCE=SQLEXPRESS`
- **Default Instance:** `localhost` → Use `DB_SERVER=localhost` and `DB_INSTANCE=` (empty)
- **Remote Server:** `server-name` → Use `DB_SERVER=server-name`

## Still Having Issues?

Tell me:
1. What SQL Server instance name you're using (from SSMS)
2. Whether you're using Windows Authentication or SQL Authentication
3. The exact server name you see in SSMS when you connect

Then I can provide the exact configuration you need!

