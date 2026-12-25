# Breathing Techniques Module - Documentation

## 📋 Overview

A professional, data-driven breathing techniques module for the MindBalance wellness application. This module provides guided breathing exercises with high-precision timers, visual feedback, and session tracking.

## 🏗️ Architecture

### Data-Driven Design
All breathing techniques are stored in the database, not hardcoded. This allows:
- Adding new techniques without code changes
- Adjusting timings dynamically
- Easy content management

### Clean Architecture
```
Request → Route → Controller → Service → Repository → Database
Response ← Route ← Controller ← Service ← Repository ← Database
```

## 📊 Database Schema

### Tables

#### 1. `BreathingTechniques`
Stores technique definitions:
- `TechniqueID` - Primary key
- `Name` - Technique name (e.g., "Box Breathing")
- `Description` - Technique description
- `Purpose` - Intended benefit (e.g., "Stress reduction, focus")
- `DefaultSessionDuration` - Default duration in minutes
- `Level` - Beginner/Intermediate/Advanced
- `CycleDuration` - Total cycle duration in seconds
- `IsActive` - Active flag

#### 2. `BreathingTechniquePhases`
Stores phases for each technique (ordered sequence):
- `PhaseID` - Primary key
- `TechniqueID` - Foreign key to BreathingTechniques
- `PhaseName` - Phase name (e.g., "Inhale", "Hold", "Exhale")
- `PhaseOrder` - Order in cycle (1, 2, 3, 4...)
- `Duration` - Duration in seconds (supports decimals)

#### 3. `BreathingSessions`
Tracks user practice sessions:
- `SessionID` - Primary key
- `UserID` - Foreign key to Users
- `TechniqueID` - Foreign key to BreathingTechniques
- `SessionDuration` - Actual duration in seconds
- `PlannedDuration` - Planned duration in seconds
- `Completed` - Completion status
- `StartedAt` - Session start timestamp
- `CompletedAt` - Session completion timestamp

## 🎯 Implemented Techniques

### 1. Box Breathing (4-4-4-4)
- **Purpose:** Stress reduction, focus
- **Phases:** Inhale (4s) → Hold (4s) → Exhale (4s) → Hold (4s)
- **Cycle:** 16 seconds
- **Default Duration:** 5 minutes
- **Level:** Beginner

### 2. 4-7-8 Breathing
- **Purpose:** Anxiety relief, sleep preparation
- **Phases:** Inhale (4s) → Hold (7s) → Exhale (8s)
- **Cycle:** 19 seconds
- **Default Duration:** 4 minutes
- **Level:** Beginner

### 3. Diaphragmatic (Belly) Breathing
- **Purpose:** Relaxation, parasympathetic activation
- **Phases:** Inhale (5s) → Exhale (5s)
- **Cycle:** 10 seconds
- **Default Duration:** 6 minutes
- **Level:** Beginner

### 4. Alternate Nostril Breathing (Nadi Shodhana)
- **Purpose:** Balance, mental clarity
- **Phases:** Inhale Left (4s) → Exhale Right (4s) → Inhale Right (4s) → Exhale Left (4s)
- **Cycle:** 16 seconds
- **Default Duration:** 6 minutes
- **Level:** Intermediate

### 5. Resonant / Coherent Breathing
- **Purpose:** Heart-rate variability improvement
- **Phases:** Inhale (5.5s) → Exhale (5.5s)
- **Cycle:** 11 seconds
- **Default Duration:** 10 minutes
- **Level:** Intermediate

### 6. Energizing Breathing
- **Purpose:** Wake-up, energy boost
- **Phases:** Inhale (3s) → Exhale (2s)
- **Cycle:** 5 seconds
- **Default Duration:** 3 minutes
- **Level:** Beginner

## 🔧 API Endpoints

### Public Endpoints (No Authentication Required)

#### GET `/api/breathing/techniques`
Get all active breathing techniques with their phases.

**Response:**
```json
{
  "success": true,
  "data": [
    {
      "techniqueId": 1,
      "name": "Box Breathing",
      "description": "A simple breathing technique...",
      "purpose": "Stress reduction, focus",
      "defaultSessionDuration": 5,
      "level": "Beginner",
      "cycleDuration": 16.0,
      "phases": [
        {
          "phaseId": 1,
          "phaseName": "Inhale",
          "phaseOrder": 1,
          "duration": 4.0
        },
        ...
      ]
    }
  ]
}
```

#### GET `/api/breathing/techniques/:id`
Get a specific breathing technique by ID.

### Protected Endpoints (Authentication Required)

#### POST `/api/breathing/sessions`
Create a breathing session record.

**Request Body:**
```json
{
  "techniqueId": 1,
  "sessionDuration": 300,
  "plannedDuration": 300,
  "completed": true
}
```

#### GET `/api/breathing/sessions`
Get user's breathing session history.

**Query Parameters:**
- `limit` - Maximum number of records (default: 50)

#### GET `/api/breathing/statistics`
Get user's breathing statistics.

**Response:**
```json
{
  "success": true,
  "data": {
    "totalSessions": 15,
    "totalSeconds": 4500,
    "totalMinutes": 75,
    "totalHours": 1.25,
    "completedSessions": 12
  }
}
```

## ⏱️ Timer Implementation

### High-Precision Timer
- Updates every 100ms for smooth animations
- Phase-based countdown with accurate transitions
- Handles pause/resume correctly
- Tracks pause time separately

### Timer Features
1. **Phase Timer:** Counts down for current phase (Inhale/Hold/Exhale)
2. **Session Timer:** Tracks total session time
3. **Cycle Counter:** Tracks completed breathing cycles
4. **Progress Ring:** Visual progress indicator

### Timer States
- **Ready:** Initial state, not started
- **Running:** Timer is active
- **Paused:** Timer is paused (can resume)
- **Stopped:** Timer stopped (session saved)

### Timer Accuracy
- Uses `Date.now()` for high precision
- Accounts for pause time separately
- Maintains accuracy when tab is minimized (continues running)
- Smooth transitions between phases

## 🎨 UI Components

### Visual Breathing Guide
- **Expanding/Contracting Circle:** Animates based on current phase
  - Inhale: Expands (scale 0.8 → 1.2)
  - Exhale: Contracts (scale 1.2 → 0.8)
  - Hold: Subtle pulse (scale 1.0 → 1.05)
- **Progress Ring:** Circular progress indicator
- **Phase Label:** Current phase name (INHALE/EXHALE/HOLD)
- **Phase Timer:** Countdown for current phase

### Session Controls
- **Start:** Begin the breathing session
- **Pause:** Pause the session (can resume)
- **Resume:** Continue from pause
- **Stop:** End session and save

### Session Settings
- Adjustable session duration (1-60 minutes)
- Applied before starting session

### Statistics Display
- Total sessions completed
- Total practice time
- Completed sessions count

## 📱 User Experience

### Flow
1. User selects a breathing technique from the grid
2. Timer screen appears with technique details
3. User can adjust session duration
4. User clicks "Start" to begin
5. Visual guide animates with breathing phases
6. Timer tracks progress and cycles
7. User can pause/resume or stop at any time
8. Session is automatically saved when stopped

### Customization
- Choose from 6 different techniques
- Adjust session duration (1-60 minutes)
- View personal statistics
- Track practice history

## 🔒 Security & Best Practices

### Security
- Authentication required for session tracking
- Input validation on all endpoints
- SQL injection prevention (parameterized queries)
- Error handling without exposing sensitive info

### Code Quality
- Clean separation of concerns (Repository → Service → Controller)
- No magic numbers (all values from database)
- Fully documented code
- Scalable architecture
- Error handling at all layers

## 🚀 Adding New Techniques

To add a new breathing technique without code changes:

1. **Insert into `BreathingTechniques` table:**
```sql
INSERT INTO BreathingTechniques (Name, Description, Purpose, DefaultSessionDuration, Level, CycleDuration)
VALUES ('New Technique', 'Description', 'Purpose', 5, 'Beginner', 20.0);
```

2. **Insert phases:**
```sql
DECLARE @TechniqueID INT = SCOPE_IDENTITY();

INSERT INTO BreathingTechniquePhases (TechniqueID, PhaseName, PhaseOrder, Duration)
VALUES 
    (@TechniqueID, 'Inhale', 1, 5.0),
    (@TechniqueID, 'Hold', 2, 5.0),
    (@TechniqueID, 'Exhale', 3, 10.0);
```

The new technique will automatically appear in the UI!

## 📝 Session Tracking

### What Gets Tracked
- Technique used
- Actual session duration
- Planned duration
- Completion status
- Timestamps (start/end)

### Statistics Calculated
- Total sessions
- Total practice time (seconds, minutes, hours)
- Completed sessions count

## 🐛 Troubleshooting

### Timer Not Starting
- Check browser console for errors
- Verify API connection (check Network tab)
- Ensure technique is loaded correctly

### Animations Not Smooth
- Check browser performance
- Ensure CSS animations are supported
- Verify phase durations are valid numbers

### Sessions Not Saving
- Check if user is logged in
- Verify authentication token is valid
- Check browser console for API errors

## 🔮 Future Enhancements

### Planned Features
- Voice guidance support
- Sound cues for phase transitions
- Vibration support (mobile)
- Custom technique creation (for Content Helpers)
- Guided audio instructions
- Session reminders/notifications
- Progress charts and analytics
- Social sharing of achievements

## 📚 Files Structure

```
backend/
├── repositories/
│   └── BreathingTechniqueRepository.js  # Data access layer
├── services/
│   └── BreathingTechniqueService.js     # Business logic
├── controllers/
│   └── BreathingTechniqueController.js  # HTTP handling
└── routes/
    └── breathingRoutes.js               # API routes

frontend/
├── breathing.html                       # Main page
├── breathing.js                         # Timer logic & API
└── breathing.css                        # Styling & animations

database/
└── schema.sql                           # Database schema (updated)
```

## ✅ Testing Checklist

- [ ] All 6 techniques load correctly
- [ ] Timer starts and counts down accurately
- [ ] Phase transitions are smooth
- [ ] Pause/resume works correctly
- [ ] Stop saves session properly
- [ ] Statistics update after session
- [ ] Session duration can be adjusted
- [ ] Visual guide animates correctly
- [ ] Progress ring updates smoothly
- [ ] Works on mobile devices
- [ ] Works when tab is minimized
- [ ] Error handling works correctly

## 🎉 Summary

This breathing techniques module provides:
- ✅ 6 professional breathing techniques
- ✅ High-precision timer with phase transitions
- ✅ Visual breathing guide with animations
- ✅ Session tracking and statistics
- ✅ Data-driven architecture (no code changes needed)
- ✅ Professional UI/UX
- ✅ Scalable and maintainable code
- ✅ Full documentation

The module is production-ready and follows professional development standards!

