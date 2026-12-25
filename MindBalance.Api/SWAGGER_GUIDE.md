# Swagger UI Guide

## ✅ Yes, Swagger is Fully Configured!

Swagger UI is enabled and ready to use. Here's how:

## Accessing Swagger

1. **Start the API:**
   ```bash
   cd MindBalance.Api
   dotnet run
   ```

2. **Open Swagger UI:**
   - Navigate to: `http://localhost:5000` (root URL)
   - Or: `https://localhost:5001` (if using HTTPS)

## Features in Swagger

### ✅ JWT Authentication Support
- Click the **"Authorize"** button (top right)
- Enter: `Bearer <your-token>`
- All protected endpoints will automatically include the token

### ✅ Interactive Testing
- Click on any endpoint
- Click **"Try it out"**
- Fill in the request body
- Click **"Execute"**
- See the response

## Testing Flow

### Step 1: Register a User
1. Find `POST /api/auth/register`
2. Click "Try it out"
3. Enter:
   ```json
   {
     "fullName": "John Doe",
     "email": "john@example.com",
     "password": "password123",
     "userType": "Patient"
   }
   ```
4. Click "Execute"
5. **Copy the token** from the response

### Step 2: Authorize
1. Click **"Authorize"** button (top right)
2. In the "Value" field, enter: `Bearer <paste-your-token>`
3. Click "Authorize"
4. Click "Close"

### Step 3: Test Protected Endpoint
1. Find `GET /api/users/me`
2. Click "Try it out"
3. Click "Execute"
4. You should see your user data!

## Available Endpoints in Swagger

### Authentication (Public)
- **POST** `/api/auth/register` - Register new user
- **POST** `/api/auth/login` - Login user

### Users (Protected)
- **GET** `/api/users/me` - Get current user profile

### Health Check
- **GET** `/api/health` - Server status

## Swagger Configuration

Swagger is configured with:
- ✅ JWT Bearer authentication support
- ✅ Request/response examples
- ✅ API documentation
- ✅ Interactive testing
- ✅ Available at root URL (no `/swagger` path needed)

## Troubleshooting

### Swagger Not Loading
- Make sure the API is running
- Check the console for errors
- Verify port 5000 is not in use

### Authentication Not Working
- Make sure you copied the **entire token** from register/login response
- Format: `Bearer <token>` (include "Bearer " prefix)
- Check token hasn't expired (30 minutes)

### CORS Errors
- Swagger runs on the same origin, so CORS shouldn't be an issue
- If testing from browser console, check CORS settings

## Example Swagger Usage

1. **Register:**
   ```
   POST /api/auth/register
   Body: { "fullName": "Test User", "email": "test@test.com", "password": "test123", "userType": "Patient" }
   ```

2. **Login:**
   ```
   POST /api/auth/login
   Body: { "email": "test@test.com", "password": "test123" }
   ```

3. **Get Profile (after authorizing):**
   ```
   GET /api/users/me
   Headers: Authorization: Bearer <token>
   ```

Swagger makes it easy to test all endpoints without writing any code!

