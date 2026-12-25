# MindBalance Backend Setup Guide

## 📋 Overview

This guide explains how to set up the new SQL Server-based backend with clean architecture.

## 🗄️ Database Setup

### Step 1: Create Database in SQL Server

1. Open **SQL Server Management Studio (SSMS)**
2. Connect to your local SQL Server instance
3. Open a new query window
4. Run the SQL script: `database/schema.sql`

This will:
- Create the `MindBalanceDB` database
- Create all necessary tables (Users, YogaLevels, UserHistory, UserSessions)
- Insert default yoga levels
- Create indexes for performance

### Step 2: Verify Database Creation

Run these queries to verify:

```sql
USE MindBalanceDB;
SELECT * FROM Users;
SELECT * FROM YogaLevels;
SELECT * FROM UserHistory;
```

## 📍 Data Storage Locations

### Where User Data is Stored

**Database:** `MindBalanceDB` (SQL Server)  
**Table:** `Users`

**Key Columns:**
- `Email` - User's email (unique identifier for login)
- `PasswordHash` - **Hashed password** (bcrypt, 10 rounds)
- `UserType` - Role: 'Patient' or 'Content Helper'
- `CreatedAt` - Registration timestamp
- `UpdatedAt` - Last profile update timestamp

**Password Storage:**
- Passwords are **NEVER stored in plain text**
- They are hashed using **bcrypt** (10 salt rounds) in `AuthService.js`
- The hash is stored in the `PasswordHash` column
- Original passwords cannot be recovered (by design)

**Example User Record:**
```sql
UserID: 1
FullName: "John Doe"
Email: "john@example.com"
PasswordHash: "$2a$10$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy"
UserType: "Patient"
CreatedAt: 2025-01-15 10:30:00
```

### Where to Inspect Data

1. **SQL Server Management Studio:**
   ```sql
   USE MindBalanceDB;
   SELECT * FROM Users;
   ```

2. **Backend Logs:**
   - Check console output when server runs
   - Database connection status is logged

3. **API Responses:**
   - User data (without password) is returned in API responses
   - Check browser Network tab for API calls

## ⚙️ Backend Configuration

### Step 1: Install Dependencies

```bash
npm install
```

This installs:
- `express` - Web framework
- `mssql` - SQL Server driver
- `bcryptjs` - Password hashing
- `jsonwebtoken` - JWT tokens
- `cors` - CORS middleware
- `dotenv` - Environment variables

### Step 2: Configure Database Connection

Edit `backend/config/database.js` or create `.env` file:

```env
# Database Configuration
DB_SERVER=localhost
# OR for named instance: localhost\\SQLEXPRESS
DB_NAME=MindBalanceDB
DB_USER=sa
DB_PASSWORD=YourPassword123

# JWT Secret (change in production!)
JWT_SECRET=your-super-secret-key-change-in-production

# Server Port
PORT=3000
```

**Authentication Options:**

**Option 1: Windows Authentication (Recommended for local dev)**
```javascript
// In database.js, comment out user/password and use:
authentication: {
  type: 'default'  // Windows Authentication
}
```

**Option 2: SQL Server Authentication**
```javascript
// In database.js, set:
user: process.env.DB_USER || 'sa',
password: process.env.DB_PASSWORD || 'YourPassword123'
```

### Step 3: Start the Server

```bash
node server.js
```

You should see:
```
==================================================
🚀 MindBalance Backend Server
==================================================
✅ Server running on http://localhost:3000
✅ Database: Connected to SQL Server
✅ Environment: development
==================================================
```

## 🏗️ Architecture Overview

### Clean Architecture Layers

```
Request Flow:
┌─────────┐    ┌──────────┐    ┌─────────┐    ┌────────────┐    ┌──────────┐
│  Route  │ -> │Controller│ -> │ Service │ -> │Repository  │ -> │ Database │
└─────────┘    └──────────┘    └─────────┘    └────────────┘    └──────────┘
     ↑              ↑               ↑               ↑                 ↑
  HTTP Endpoint  Request/Response  Business Logic  Data Access    SQL Server
```

### Directory Structure

```
backend/
├── config/
│   └── database.js          # Database connection configuration
├── controllers/
│   └── AuthController.js     # HTTP request/response handling
├── services/
│   └── AuthService.js        # Business logic (password hashing, JWT)
├── repositories/
│   └── UserRepository.js     # Database queries
├── middleware/
│   └── auth.js               # JWT authentication middleware
└── routes/
    └── authRoutes.js         # API endpoint definitions
```

### Data Flow Example: User Registration

1. **Frontend** → POST `/api/auth/register` with user data
2. **Route** → `authRoutes.js` receives request
3. **Controller** → `AuthController.register()` validates input
4. **Service** → `AuthService.register()` hashes password, generates token
5. **Repository** → `UserRepository.create()` inserts into database
6. **Database** → SQL Server stores user record
7. **Response** → Returns user data + JWT token to frontend

## 🔐 Authentication Flow

### Registration Flow

```
User Input → Controller → Service (hash password) → Repository → Database
                                                                    ↓
Frontend ← Controller ← Service (generate token) ← Repository ← User Created
```

### Login Flow

```
User Input → Controller → Service → Repository (find by email) → Database
                                                                    ↓
Frontend ← Controller ← Service (verify password, generate token) ← Password Verified
```

### Token Storage

- **Backend:** Token is generated and returned in API response
- **Frontend:** Token stored in `localStorage` as `authToken`
- **Validation:** Middleware verifies token on protected routes

## 🧪 Testing the API

### Test Registration

```bash
curl -X POST http://localhost:3000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "fullName": "Test User",
    "email": "test@example.com",
    "password": "password123",
    "userType": "Patient"
  }'
```

### Test Login

```bash
curl -X POST http://localhost:3000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@example.com",
    "password": "password123"
  }'
```

### Test Protected Route

```bash
curl -X GET http://localhost:3000/api/auth/me \
  -H "Authorization: Bearer YOUR_JWT_TOKEN_HERE"
```

## 🐛 Troubleshooting

### Database Connection Issues

**Error:** "Cannot connect to SQL Server"

**Solutions:**
1. Verify SQL Server is running
2. Check server name in `database.js` (localhost vs localhost\\SQLEXPRESS)
3. Verify database exists: `SELECT * FROM sys.databases WHERE name = 'MindBalanceDB'`
4. Check authentication method (Windows vs SQL Auth)

### Port Already in Use

**Error:** "Port 3000 already in use"

**Solution:** Change PORT in `.env` or `server.js`

### Module Not Found

**Error:** "Cannot find module 'mssql'"

**Solution:** Run `npm install` to install dependencies

## 📝 Next Steps

1. ✅ Database created and verified
2. ✅ Backend server running
3. ✅ Test API endpoints
4. ✅ Frontend connected to backend
5. ✅ Authentication working end-to-end

## 🔒 Security Notes

- **JWT Secret:** Change `JWT_SECRET` in production
- **Password Hashing:** Using bcrypt with 10 rounds (secure)
- **SQL Injection:** Prevented by parameterized queries
- **CORS:** Configured for localhost (update for production)
- **Token Expiration:** 7 days (adjustable in `AuthService.js`)

## 📞 Support

If you encounter issues:
1. Check server console logs
2. Verify database connection
3. Test API endpoints with curl/Postman
4. Check browser console for frontend errors




