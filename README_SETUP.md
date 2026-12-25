# MindBalance Application - Setup Guide

## 🚀 Quick Start

### 1. Install Dependencies

```bash
npm install
```

This will install:
- `express` - Web server
- `sqlite3` - Database
- `bcryptjs` - Password hashing
- `jsonwebtoken` - JWT authentication
- `cors` - CORS middleware
- `dotenv` - Environment variables

### 2. Start the Server

```bash
node server.js
```

The server will start on `http://localhost:3000`

### 3. Open the Application

Open `Home.html` in your browser or navigate to:
```
http://localhost:3000/Home.html
```

## 📁 Project Structure

```
FinaleYearProject-V2/
├── server.js              # Backend API server
├── js/
│   ├── auth.js           # Authentication utilities
│   └── ui.js             # UI state management
├── Home.html              # Main page with login/register
├── Home.js                # Home page logic
├── yoga.html              # Dynamic yoga/breathing page
├── settings.html          # Settings page
├── Header.html            # Header component
└── mindbalance.db         # SQLite database (created automatically)
```

## 🔐 Features Implemented

### 1. Authentication
- ✅ User registration with user type selection
- ✅ User login
- ✅ JWT token-based authentication
- ✅ Secure password hashing (bcrypt)
- ✅ Local storage persistence

### 2. User Types
- ✅ **Patient (Normal User)** - Standard user access
- ✅ **Content Helper** - Can add new yoga/breathing levels

### 3. Dynamic Yoga & Breathing Page
- ✅ Levels loaded from database
- ✅ Filter by category (Yoga/Breathing) and difficulty
- ✅ Content Helpers can add new levels
- ✅ Video playback tracking

### 4. User Interface
- ✅ Profile photo in header when logged in
- ✅ Settings dropdown menu
- ✅ Dynamic header updates based on auth state

### 5. Settings Page
- ✅ Profile management (name, photo)
- ✅ Account details view
- ✅ Activity history (videos, pages, interactions)
- ✅ Privacy Policy

## 🗄️ Database Schema

### Users Table
- `id` - Primary key
- `fullName` - User's full name
- `email` - Unique email address
- `passwordHash` - Hashed password
- `userType` - "Content Helper" or "Patient"
- `profilePhoto` - Base64 encoded image
- `createdAt` - Registration timestamp
- `updatedAt` - Last update timestamp

### Yoga Levels Table
- `id` - Primary key
- `name` - Level name
- `description` - Level description
- `difficulty` - Beginner/Intermediate/Advanced
- `category` - Yoga/Breathing
- `videoUrl` - YouTube embed URL
- `duration` - Duration in minutes
- `createdAt` - Creation timestamp

### User History Table
- `id` - Primary key
- `userId` - Foreign key to users
- `type` - video/page/interaction
- `itemId` - Optional item identifier
- `itemName` - Item name
- `url` - URL visited
- `timestamp` - When it occurred

## 🔧 API Endpoints

### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login user
- `GET /api/auth/me` - Get current user (requires auth)

### User Management
- `PUT /api/user/profile` - Update profile (requires auth)

### Yoga Levels
- `GET /api/yoga-levels` - Get all levels (optional filters: category, difficulty)
- `POST /api/yoga-levels` - Create new level (requires auth, Content Helper only)

### History
- `POST /api/history` - Record history item (requires auth)
- `GET /api/history` - Get user history (requires auth, optional type filter)

## 🎨 User Flow

1. **Registration**
   - User fills form with name, email, password
   - Selects user type: "Patient" or "Content Helper"
   - Account created, JWT token stored in localStorage

2. **Login**
   - User enters email and password
   - Receives JWT token
   - Token stored in localStorage
   - Header updates to show profile photo

3. **Yoga/Breathing Page**
   - Levels loaded dynamically from database
   - Users can filter by category and difficulty
   - Content Helpers see "+" button to add levels
   - Video views are tracked in history

4. **Settings**
   - Profile: Update name and photo
   - Account: View account details
   - History: View activity history
   - Privacy: Read privacy policy

## 🔒 Security Features

- Passwords hashed with bcrypt (10 rounds)
- JWT tokens expire after 7 days
- Protected routes require authentication
- SQL injection prevention with parameterized queries
- CORS enabled for frontend

## 📝 Environment Variables

Create a `.env` file in the root directory:

```
JWT_SECRET=your-secret-key-change-in-production
OPENAI_API_KEY=your-openai-api-key-if-using-chat
```

## 🐛 Troubleshooting

### Database Issues
- The database is created automatically on first run
- If you need to reset, delete `mindbalance.db` and restart the server

### Module Import Errors
- Make sure you're using a modern browser that supports ES6 modules
- Or use a local server (the Express server serves files correctly)

### Port Already in Use
- Change the PORT in `server.js` if 3000 is taken
- Update `API_BASE` in `js/auth.js` to match

## 🚀 Next Steps

1. **Email Verification** - Add email verification flow
2. **Password Reset** - Implement forgot password functionality
3. **Profile Photos** - Store photos in cloud storage instead of base64
4. **Advanced History** - Add analytics and insights
5. **Notifications** - Add notification system
6. **Mobile App** - Convert to React Native or similar

## 📞 Support

For issues or questions, check the code comments or create an issue in your repository.

