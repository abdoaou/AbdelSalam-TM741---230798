# LocalDB Connection Issue - Solution

## The Problem

The `mssql` package with `tedious` driver doesn't support LocalDB's named pipes well. It tries to connect via TCP/IP (port 1433), but LocalDB uses named pipes by default.

## Solutions

### Solution 1: Enable TCP/IP for LocalDB (Recommended)

1. Open **SQL Server Configuration Manager**
   - Press `Win + R`, type `SQLServerManager15.msc` (or `SQLServerManager16.msc` for newer versions)
   - Or search for "SQL Server Configuration Manager" in Start menu

2. Navigate to:
   - **SQL Server Network Configuration** → **Protocols for MSSQLLocalDB**

3. Right-click on **TCP/IP** and select **Enable**

4. Right-click on **TCP/IP** again and select **Properties**

5. Go to **IP Addresses** tab

6. Scroll down to **IPAll** section

7. Set **TCP Dynamic Ports** to `0` (or leave empty)

8. Set **TCP Port** to `1433` (or any available port)

9. Click **OK**

10. Restart LocalDB:
    ```powershell
    sqllocaldb stop MSSQLLocalDB
    sqllocaldb start MSSQLLocalDB
    ```

11. Update your `.env` file:
    ```env
    DB_SERVER=localhost
    DB_NAME=MindBalanceDB
    DB_INSTANCE=MSSQLLocalDB
    ```

### Solution 2: Use SQL Server Express Instead

If you have SQL Server Express installed:

1. Create `.env` file:
    ```env
    DB_SERVER=localhost
    DB_NAME=MindBalanceDB
    DB_INSTANCE=SQLEXPRESS
    ```

2. Make sure SQL Server Express is running:
   - Open **Services** (services.msc)
   - Find **SQL Server (SQLEXPRESS)**
   - Start it if not running

### Solution 3: Use Default SQL Server Instance

If you have a default SQL Server instance:

1. Create `.env` file:
    ```env
    DB_SERVER=localhost
    DB_NAME=MindBalanceDB
    DB_INSTANCE=
    ```

### Solution 4: Use Connection String with Different Format

Try creating `.env` file with:
```env
DB_CONNECTION_STRING=Server=localhost,1433;Database=MindBalanceDB;Trusted_Connection=true;TrustServerCertificate=true;Encrypt=false;Connection Timeout=60;
```

But this requires TCP/IP to be enabled (Solution 1).

## Quick Test

After applying a solution, test the connection:

```bash
node server.js
```

You should see:
```
✅ Connected to SQL Server LocalDB: MindBalanceDB
✅ Server running on http://localhost:3000
```

## Which Solution Should You Use?

- **If you only have LocalDB:** Use Solution 1 (Enable TCP/IP)
- **If you have SQL Server Express:** Use Solution 2 (easier)
- **If you have full SQL Server:** Use Solution 3

Let me know which SQL Server you have available, and I'll help you configure it!

