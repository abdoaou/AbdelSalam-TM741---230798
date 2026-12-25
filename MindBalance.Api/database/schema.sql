-- MindBalanceDB full schema for SQL Server Express
-- Server: localhost\SQLEXPRESS
-- Run in SSMS or: sqlcmd -S localhost\SQLEXPRESS -E -C -i schema.sql

IF DB_ID(N'MindBalanceDB') IS NULL
BEGIN
    CREATE DATABASE MindBalanceDB;
END
GO

USE MindBalanceDB;
GO

/* ============================================================
   Core identity
   ============================================================ */

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        UserID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(150) NOT NULL,
        PasswordHash NVARCHAR(255) NOT NULL,
        UserType NVARCHAR(40) NOT NULL,
        ProfilePhoto NVARCHAR(MAX) NULL,
        PhoneNumber NVARCHAR(30) NULL,
        Specialization NVARCHAR(150) NULL,
        Bio NVARCHAR(1000) NULL,
        YearsOfExperience INT NULL,
        LicenseNumber NVARCHAR(100) NULL,
        DegreeDocument NVARCHAR(255) NULL,
        LicenseDocument NVARCHAR(255) NULL,
        ApprovalStatus NVARCHAR(20) NOT NULL CONSTRAINT DF_Users_ApprovalStatus DEFAULT (N'Approved'),
        RejectionReason NVARCHAR(500) NULL,
        HasClinic BIT NOT NULL CONSTRAINT DF_Users_HasClinic DEFAULT (0),
        ClinicName NVARCHAR(150) NULL,
        ClinicAddress NVARCHAR(300) NULL,
        IsBanned BIT NOT NULL CONSTRAINT DF_Users_IsBanned DEFAULT (0),
        BanReason NVARCHAR(500) NULL,
        CreatedAt DATETIME NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (GETDATE()),
        UpdatedAt DATETIME NOT NULL CONSTRAINT DF_Users_UpdatedAt DEFAULT (GETDATE()),
        LastLoginAt DATETIME NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT (1),
        DisplayName NVARCHAR(80) NULL,
        IsAnonymous BIT NOT NULL CONSTRAINT DF_Users_IsAnonymous DEFAULT (0),
        Languages NVARCHAR(200) NULL,
        Gender NVARCHAR(30) NULL,
        SessionPrice DECIMAL(10,2) NULL,
        SlidingScaleMin DECIMAL(10,2) NULL,
        ReminderChannel NVARCHAR(20) NOT NULL CONSTRAINT DF_Users_ReminderChannel DEFAULT (N'email'),
        CONSTRAINT UQ_Users_Email UNIQUE (Email),
        CONSTRAINT CK_Users_UserType CHECK (UserType IN (N'Patient', N'Content Helper', N'Therapist', N'Admin')),
        CONSTRAINT CK_Users_ApprovalStatus CHECK (ApprovalStatus IN (N'Approved', N'Pending', N'Rejected'))
    );

    CREATE UNIQUE INDEX IX_Users_Email ON dbo.Users(Email);
END
GO

IF OBJECT_ID(N'dbo.UserSessions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserSessions (
        SessionID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        UserID INT NOT NULL,
        TokenHash NVARCHAR(255) NOT NULL,
        ExpiresAt DATETIME NOT NULL,
        CreatedAt DATETIME NOT NULL CONSTRAINT DF_UserSessions_CreatedAt DEFAULT (GETDATE()),
        IsRevoked BIT NOT NULL CONSTRAINT DF_UserSessions_IsRevoked DEFAULT (0),
        CONSTRAINT FK_UserSessions_Users FOREIGN KEY (UserID) REFERENCES dbo.Users(UserID) ON DELETE CASCADE
    );

    CREATE INDEX IX_UserSessions_UserID ON dbo.UserSessions(UserID);
    CREATE INDEX IX_UserSessions_TokenHash ON dbo.UserSessions(TokenHash);
END
GO

IF OBJECT_ID(N'dbo.PasswordResetTokens', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PasswordResetTokens (
        ResetID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        UserID INT NOT NULL,
        CodeHash NVARCHAR(64) NOT NULL,
        ExpiresAt DATETIME2 NOT NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_PasswordResetTokens_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UsedAt DATETIME2 NULL,
        AttemptCount INT NOT NULL CONSTRAINT DF_PasswordResetTokens_AttemptCount DEFAULT (0),
        CONSTRAINT FK_PasswordResetTokens_Users FOREIGN KEY (UserID) REFERENCES dbo.Users(UserID)
    );

    CREATE INDEX IX_PasswordResetTokens_UserID ON dbo.PasswordResetTokens(UserID);
END
GO

/* ============================================================
   Wellness content
   ============================================================ */

IF OBJECT_ID(N'dbo.BreathingTechniques', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BreathingTechniques (
        TechniqueID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Description NVARCHAR(500) NULL,
        Purpose NVARCHAR(200) NULL,
        DefaultSessionDuration INT NOT NULL CONSTRAINT DF_BreathingTechniques_DefaultSessionDuration DEFAULT (5),
        Level NVARCHAR(20) NULL,
        CycleDuration DECIMAL(10,2) NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_BreathingTechniques_IsActive DEFAULT (1),
        CreatedAt DATETIME2 NULL CONSTRAINT DF_BreathingTechniques_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedAt DATETIME2 NULL CONSTRAINT DF_BreathingTechniques_UpdatedAt DEFAULT (SYSUTCDATETIME())
    );
END
GO

IF OBJECT_ID(N'dbo.BreathingTechniquePhases', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BreathingTechniquePhases (
        PhaseID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        TechniqueID INT NOT NULL,
        PhaseName NVARCHAR(50) NOT NULL,
        Duration DECIMAL(10,2) NOT NULL,
        PhaseOrder INT NOT NULL,
        CONSTRAINT FK_BreathingTechniquePhases_Techniques FOREIGN KEY (TechniqueID)
            REFERENCES dbo.BreathingTechniques(TechniqueID) ON DELETE CASCADE
    );

    CREATE INDEX IX_BreathingTechniquePhases_TechniqueID_PhaseOrder
        ON dbo.BreathingTechniquePhases(TechniqueID, PhaseOrder);
END
GO

IF OBJECT_ID(N'dbo.YogaLevels', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.YogaLevels (
        LevelID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Name NVARCHAR(150) NOT NULL,
        Description NVARCHAR(1000) NULL,
        Difficulty NVARCHAR(30) NOT NULL CONSTRAINT DF_YogaLevels_Difficulty DEFAULT (N'Beginner'),
        Category NVARCHAR(30) NOT NULL CONSTRAINT DF_YogaLevels_Category DEFAULT (N'Yoga'),
        VideoUrl NVARCHAR(500) NULL,
        ImageUrl NVARCHAR(500) NULL,
        Duration INT NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_YogaLevels_IsActive DEFAULT (1),
        CreatedAt DATETIME NOT NULL CONSTRAINT DF_YogaLevels_CreatedAt DEFAULT (GETDATE()),
        UpdatedAt DATETIME NOT NULL CONSTRAINT DF_YogaLevels_UpdatedAt DEFAULT (GETDATE())
    );
END
GO

/* ============================================================
   Care platform
   ============================================================ */

IF OBJECT_ID(N'dbo.IntakeProfiles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.IntakeProfiles (
        IntakeID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        UserID INT NOT NULL UNIQUE,
        Goals NVARCHAR(500) NULL,
        Concerns NVARCHAR(500) NULL,
        PreferredLanguage NVARCHAR(50) NULL,
        PreferredTherapistGender NVARCHAR(30) NULL,
        Budget DECIMAL(10,2) NULL,
        UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_IntakeProfiles_UpdatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_Intake_Users FOREIGN KEY (UserID) REFERENCES dbo.Users(UserID)
    );
END
GO

IF OBJECT_ID(N'dbo.TherapistReviews', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TherapistReviews (
        ReviewID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        TherapistID INT NOT NULL,
        ClientID INT NOT NULL,
        Rating INT NOT NULL,
        Comment NVARCHAR(1000) NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_TherapistReviews_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_Reviews_Therapist FOREIGN KEY (TherapistID) REFERENCES dbo.Users(UserID),
        CONSTRAINT FK_Reviews_Client FOREIGN KEY (ClientID) REFERENCES dbo.Users(UserID),
        CONSTRAINT CK_Reviews_Rating CHECK (Rating BETWEEN 1 AND 5)
    );
END
GO

IF OBJECT_ID(N'dbo.AvailabilitySlots', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AvailabilitySlots (
        SlotID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        TherapistID INT NOT NULL,
        StartsAt DATETIME2 NOT NULL,
        EndsAt DATETIME2 NOT NULL,
        IsBooked BIT NOT NULL CONSTRAINT DF_AvailabilitySlots_IsBooked DEFAULT (0),
        CONSTRAINT FK_Slots_Therapist FOREIGN KEY (TherapistID) REFERENCES dbo.Users(UserID)
    );
END
GO

IF OBJECT_ID(N'dbo.Appointments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Appointments (
        AppointmentID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        ClientID INT NOT NULL,
        TherapistID INT NOT NULL,
        SlotID INT NULL,
        StartsAt DATETIME2 NOT NULL,
        EndsAt DATETIME2 NOT NULL,
        SessionType NVARCHAR(20) NOT NULL,
        Status NVARCHAR(20) NOT NULL CONSTRAINT DF_Appointments_Status DEFAULT (N'scheduled'),
        MeetingRoom NVARCHAR(80) NULL,
        ReminderSent BIT NOT NULL CONSTRAINT DF_Appointments_ReminderSent DEFAULT (0),
        Price DECIMAL(10,2) NOT NULL CONSTRAINT DF_Appointments_Price DEFAULT (0),
        PaymentStatus NVARCHAR(20) NOT NULL CONSTRAINT DF_Appointments_PaymentStatus DEFAULT (N'unpaid'),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Appointments_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_Appt_Client FOREIGN KEY (ClientID) REFERENCES dbo.Users(UserID),
        CONSTRAINT FK_Appt_Therapist FOREIGN KEY (TherapistID) REFERENCES dbo.Users(UserID)
    );
END
GO

IF OBJECT_ID(N'dbo.Payments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Payments (
        PaymentID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        ClientID INT NOT NULL,
        TherapistID INT NOT NULL,
        AppointmentID INT NULL,
        Amount DECIMAL(10,2) NOT NULL,
        PackageType NVARCHAR(30) NOT NULL,
        Status NVARCHAR(20) NOT NULL CONSTRAINT DF_Payments_Status DEFAULT (N'paid'),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Payments_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_Pay_Client FOREIGN KEY (ClientID) REFERENCES dbo.Users(UserID)
    );
END
GO

IF OBJECT_ID(N'dbo.MoodEntries', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MoodEntries (
        MoodID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        UserID INT NOT NULL,
        Score INT NOT NULL,
        Note NVARCHAR(500) NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_MoodEntries_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_Mood_Users FOREIGN KEY (UserID) REFERENCES dbo.Users(UserID),
        CONSTRAINT CK_Mood_Score CHECK (Score BETWEEN 1 AND 10)
    );
END
GO

IF OBJECT_ID(N'dbo.JournalEntries', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.JournalEntries (
        JournalID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        UserID INT NOT NULL,
        Title NVARCHAR(120) NOT NULL,
        Body NVARCHAR(MAX) NOT NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_JournalEntries_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_Journal_Users FOREIGN KEY (UserID) REFERENCES dbo.Users(UserID)
    );
END
GO

IF OBJECT_ID(N'dbo.HomeworkAssignments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HomeworkAssignments (
        HomeworkID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        TherapistID INT NOT NULL,
        ClientID INT NOT NULL,
        Title NVARCHAR(150) NOT NULL,
        Instructions NVARCHAR(2000) NOT NULL,
        Status NVARCHAR(20) NOT NULL CONSTRAINT DF_HomeworkAssignments_Status DEFAULT (N'assigned'),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_HomeworkAssignments_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_Hw_Therapist FOREIGN KEY (TherapistID) REFERENCES dbo.Users(UserID),
        CONSTRAINT FK_Hw_Client FOREIGN KEY (ClientID) REFERENCES dbo.Users(UserID)
    );
END
GO

IF OBJECT_ID(N'dbo.LibraryItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LibraryItems (
        ItemID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Title NVARCHAR(150) NOT NULL,
        Category NVARCHAR(40) NOT NULL,
        Summary NVARCHAR(500) NULL,
        ContentUrl NVARCHAR(400) NULL,
        Body NVARCHAR(MAX) NULL,
        IsPublished BIT NOT NULL CONSTRAINT DF_LibraryItems_IsPublished DEFAULT (1)
    );
END
GO

IF OBJECT_ID(N'dbo.ChatThreads', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ChatThreads (
        ThreadID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        ClientID INT NOT NULL,
        TherapistID INT NOT NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_ChatThreads_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT UQ_ChatThread UNIQUE (ClientID, TherapistID)
    );
END
GO

IF OBJECT_ID(N'dbo.ChatMessages', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ChatMessages (
        MessageID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        ThreadID INT NOT NULL,
        SenderID INT NOT NULL,
        CipherText NVARCHAR(MAX) NOT NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_ChatMessages_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_Msg_Thread FOREIGN KEY (ThreadID) REFERENCES dbo.ChatThreads(ThreadID)
    );
END
GO

IF OBJECT_ID(N'dbo.CommunityRooms', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CommunityRooms (
        RoomID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Name NVARCHAR(80) NOT NULL,
        Topic NVARCHAR(80) NOT NULL,
        IsSupportGroup BIT NOT NULL CONSTRAINT DF_CommunityRooms_IsSupportGroup DEFAULT (0),
        LeaderTherapistID INT NULL
    );
END
GO

IF OBJECT_ID(N'dbo.CommunityMessages', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CommunityMessages (
        MessageID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        RoomID INT NOT NULL,
        SenderID INT NOT NULL,
        Body NVARCHAR(2000) NOT NULL,
        IsHidden BIT NOT NULL CONSTRAINT DF_CommunityMessages_IsHidden DEFAULT (0),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_CommunityMessages_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_CMsg_Room FOREIGN KEY (RoomID) REFERENCES dbo.CommunityRooms(RoomID)
    );
END
GO

IF OBJECT_ID(N'dbo.UserBlocks', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserBlocks (
        BlockID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        BlockerID INT NOT NULL,
        BlockedID INT NOT NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_UserBlocks_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT UQ_Block UNIQUE (BlockerID, BlockedID)
    );
END
GO

IF OBJECT_ID(N'dbo.ChatReports', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ChatReports (
        ReportID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        ReporterID INT NOT NULL,
        ReportedUserID INT NULL,
        ContextType NVARCHAR(30) NOT NULL,
        ContextID INT NULL,
        Reason NVARCHAR(500) NOT NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_ChatReports_CreatedAt DEFAULT (SYSUTCDATETIME())
    );
END
GO

IF OBJECT_ID(N'dbo.SessionNotes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SessionNotes (
        NoteID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        TherapistID INT NOT NULL,
        ClientID INT NOT NULL,
        AppointmentID INT NULL,
        Body NVARCHAR(MAX) NOT NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_SessionNotes_CreatedAt DEFAULT (SYSUTCDATETIME())
    );
END
GO

IF OBJECT_ID(N'dbo.Notifications', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Notifications (
        NotificationID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        UserID INT NOT NULL,
        Title NVARCHAR(120) NOT NULL,
        Body NVARCHAR(500) NOT NULL,
        Channel NVARCHAR(20) NOT NULL,
        IsRead BIT NOT NULL CONSTRAINT DF_Notifications_IsRead DEFAULT (0),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Notifications_CreatedAt DEFAULT (SYSUTCDATETIME())
    );
END
GO

IF OBJECT_ID(N'dbo.AiCheckInReports', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AiCheckInReports (
        ReportID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        PatientID INT NOT NULL,
        SessionNumber INT NOT NULL,
        RiskLevel NVARCHAR(20) NOT NULL CONSTRAINT DF_AiCheckInReports_RiskLevel DEFAULT (N'low'),
        ReportJson NVARCHAR(MAX) NOT NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_AiCheckInReports_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_AiCheckInReports_Users FOREIGN KEY (PatientID) REFERENCES dbo.Users(UserID)
    );

    CREATE INDEX IX_AiCheckInReports_PatientID ON dbo.AiCheckInReports(PatientID, CreatedAt DESC);
END
GO

/* ============================================================
   Seed data
   ============================================================ */

IF NOT EXISTS (SELECT 1 FROM dbo.YogaLevels)
BEGIN
    INSERT INTO dbo.YogaLevels (Name, Description, Difficulty, Category, VideoUrl, ImageUrl, Duration)
    VALUES
    (N'Beginner Flow', N'Gentle poses to build flexibility and calm.', N'Beginner', N'Yoga', NULL, N'Images/Yoga-Squared.jpg', 15),
    (N'Strength Flow', N'Build stability and focus with steady movement.', N'Intermediate', N'Yoga', NULL, N'Images/i want a photo about strenghth flow.jpg', 25),
    (N'Relaxation Breath', N'Soft breathing practice to release tension.', N'Beginner', N'Breathing', NULL, N'Images/i want a photo about relaxtion and breath.jpg', 10),
    (N'Stretch & Flexibility', N'Lengthen the body and settle the mind.', N'Intermediate', N'Yoga', NULL, N'Images/i want a photo about stretch and flexibility.jpg', 20);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.LibraryItems)
BEGIN
    INSERT INTO dbo.LibraryItems (Title, Category, Summary, ContentUrl, Body) VALUES
    (N'Box Breathing', N'breathing', N'A 4-4-4-4 calm practice.', N'breathing.html', N'Inhale 4, hold 4, exhale 4, hold 4.'),
    (N'Body Scan Meditation', N'meditation', N'Gentle awareness from head to toe.', NULL, N'Sit comfortably. Move attention slowly through the body, noticing sensation without judgment.'),
    (N'Understanding Anxiety', N'article', N'Short guide to anxious thoughts and grounding.', NULL, N'Anxiety is a body alarm. Name 5 things you see, 4 you feel, 3 you hear, 2 you smell, 1 you taste.'),
    (N'Evening Wind-Down', N'video', N'Short relaxation video.', N'https://www.youtube.com/embed/bJJWArRfKa0', NULL);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.CommunityRooms)
BEGIN
    INSERT INTO dbo.CommunityRooms (Name, Topic, IsSupportGroup) VALUES
    (N'Anxiety Circle', N'anxiety', 0),
    (N'Grief Support', N'grief', 0),
    (N'Stress Reset', N'stress', 0);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.BreathingTechniques)
BEGIN
    DECLARE @TechniqueID INT;

    INSERT INTO dbo.BreathingTechniques (Name, Description, Purpose, DefaultSessionDuration, Level, CycleDuration, IsActive)
    VALUES (N'Box Breathing', N'Equal inhale, hold, exhale, and hold to settle the nervous system.', N'Stress reduction, focus', 5, N'Beginner', 16.00, 1);
    SET @TechniqueID = SCOPE_IDENTITY();
    INSERT INTO dbo.BreathingTechniquePhases (TechniqueID, PhaseName, PhaseOrder, Duration) VALUES
        (@TechniqueID, N'Inhale', 1, 4.00),
        (@TechniqueID, N'Hold', 2, 4.00),
        (@TechniqueID, N'Exhale', 3, 4.00),
        (@TechniqueID, N'Hold', 4, 4.00);

    INSERT INTO dbo.BreathingTechniques (Name, Description, Purpose, DefaultSessionDuration, Level, CycleDuration, IsActive)
    VALUES (N'4-7-8 Breathing', N'Longer exhale pattern used to ease anxiety and prepare for sleep.', N'Anxiety relief, sleep preparation', 4, N'Beginner', 19.00, 1);
    SET @TechniqueID = SCOPE_IDENTITY();
    INSERT INTO dbo.BreathingTechniquePhases (TechniqueID, PhaseName, PhaseOrder, Duration) VALUES
        (@TechniqueID, N'Inhale', 1, 4.00),
        (@TechniqueID, N'Hold', 2, 7.00),
        (@TechniqueID, N'Exhale', 3, 8.00);

    INSERT INTO dbo.BreathingTechniques (Name, Description, Purpose, DefaultSessionDuration, Level, CycleDuration, IsActive)
    VALUES (N'Diaphragmatic Breathing', N'Slow belly breathing that activates the parasympathetic response.', N'Relaxation, parasympathetic activation', 6, N'Beginner', 10.00, 1);
    SET @TechniqueID = SCOPE_IDENTITY();
    INSERT INTO dbo.BreathingTechniquePhases (TechniqueID, PhaseName, PhaseOrder, Duration) VALUES
        (@TechniqueID, N'Inhale', 1, 5.00),
        (@TechniqueID, N'Exhale', 2, 5.00);

    INSERT INTO dbo.BreathingTechniques (Name, Description, Purpose, DefaultSessionDuration, Level, CycleDuration, IsActive)
    VALUES (N'Alternate Nostril Breathing', N'Balanced left-right breathing for calm focus.', N'Balance, mental clarity', 6, N'Intermediate', 16.00, 1);
    SET @TechniqueID = SCOPE_IDENTITY();
    INSERT INTO dbo.BreathingTechniquePhases (TechniqueID, PhaseName, PhaseOrder, Duration) VALUES
        (@TechniqueID, N'Inhale Left', 1, 4.00),
        (@TechniqueID, N'Exhale Right', 2, 4.00),
        (@TechniqueID, N'Inhale Right', 3, 4.00),
        (@TechniqueID, N'Exhale Left', 4, 4.00);

    INSERT INTO dbo.BreathingTechniques (Name, Description, Purpose, DefaultSessionDuration, Level, CycleDuration, IsActive)
    VALUES (N'Resonant Breathing', N'Even 5.5 second inhale and exhale for heart-rate variability.', N'Heart-rate variability improvement', 10, N'Intermediate', 11.00, 1);
    SET @TechniqueID = SCOPE_IDENTITY();
    INSERT INTO dbo.BreathingTechniquePhases (TechniqueID, PhaseName, PhaseOrder, Duration) VALUES
        (@TechniqueID, N'Inhale', 1, 5.50),
        (@TechniqueID, N'Exhale', 2, 5.50);

    INSERT INTO dbo.BreathingTechniques (Name, Description, Purpose, DefaultSessionDuration, Level, CycleDuration, IsActive)
    VALUES (N'Energizing Breathing', N'Shorter, quicker cycles to increase alertness.', N'Wake-up, energy boost', 3, N'Beginner', 5.00, 1);
    SET @TechniqueID = SCOPE_IDENTITY();
    INSERT INTO dbo.BreathingTechniquePhases (TechniqueID, PhaseName, PhaseOrder, Duration) VALUES
        (@TechniqueID, N'Inhale', 1, 3.00),
        (@TechniqueID, N'Exhale', 2, 2.00);
END
GO

PRINT N'MindBalanceDB schema is ready.';
GO
