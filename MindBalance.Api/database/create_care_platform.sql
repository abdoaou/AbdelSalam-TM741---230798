USE MindBalanceDB;
GO

/* ---- Users extras ---- */
IF COL_LENGTH('dbo.Users', 'DisplayName') IS NULL
    ALTER TABLE dbo.Users ADD DisplayName NVARCHAR(80) NULL;
IF COL_LENGTH('dbo.Users', 'IsAnonymous') IS NULL
    ALTER TABLE dbo.Users ADD IsAnonymous BIT NOT NULL CONSTRAINT DF_Users_IsAnonymous DEFAULT (0);
IF COL_LENGTH('dbo.Users', 'Languages') IS NULL
    ALTER TABLE dbo.Users ADD Languages NVARCHAR(200) NULL;
IF COL_LENGTH('dbo.Users', 'Gender') IS NULL
    ALTER TABLE dbo.Users ADD Gender NVARCHAR(30) NULL;
IF COL_LENGTH('dbo.Users', 'SessionPrice') IS NULL
    ALTER TABLE dbo.Users ADD SessionPrice DECIMAL(10,2) NULL;
IF COL_LENGTH('dbo.Users', 'SlidingScaleMin') IS NULL
    ALTER TABLE dbo.Users ADD SlidingScaleMin DECIMAL(10,2) NULL;
IF COL_LENGTH('dbo.Users', 'ReminderChannel') IS NULL
    ALTER TABLE dbo.Users ADD ReminderChannel NVARCHAR(20) NOT NULL CONSTRAINT DF_Users_ReminderChannel DEFAULT ('email');
IF COL_LENGTH('dbo.Users', 'LicenseDocument') IS NULL
    ALTER TABLE dbo.Users ADD LicenseDocument NVARCHAR(255) NULL;
GO

IF OBJECT_ID('dbo.IntakeProfiles', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.IntakeProfiles (
        IntakeID INT IDENTITY(1,1) PRIMARY KEY,
        UserID INT NOT NULL UNIQUE,
        Goals NVARCHAR(500) NULL,
        Concerns NVARCHAR(500) NULL,
        PreferredLanguage NVARCHAR(50) NULL,
        PreferredTherapistGender NVARCHAR(30) NULL,
        Budget DECIMAL(10,2) NULL,
        UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_Intake_Users FOREIGN KEY (UserID) REFERENCES dbo.Users(UserID)
    );
END
GO

IF OBJECT_ID('dbo.TherapistReviews', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.TherapistReviews (
        ReviewID INT IDENTITY(1,1) PRIMARY KEY,
        TherapistID INT NOT NULL,
        ClientID INT NOT NULL,
        Rating INT NOT NULL,
        Comment NVARCHAR(1000) NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_Reviews_Therapist FOREIGN KEY (TherapistID) REFERENCES dbo.Users(UserID),
        CONSTRAINT FK_Reviews_Client FOREIGN KEY (ClientID) REFERENCES dbo.Users(UserID),
        CONSTRAINT CK_Reviews_Rating CHECK (Rating BETWEEN 1 AND 5)
    );
END
GO

IF OBJECT_ID('dbo.AvailabilitySlots', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.AvailabilitySlots (
        SlotID INT IDENTITY(1,1) PRIMARY KEY,
        TherapistID INT NOT NULL,
        StartsAt DATETIME2 NOT NULL,
        EndsAt DATETIME2 NOT NULL,
        IsBooked BIT NOT NULL DEFAULT 0,
        CONSTRAINT FK_Slots_Therapist FOREIGN KEY (TherapistID) REFERENCES dbo.Users(UserID)
    );
END
GO

IF OBJECT_ID('dbo.Appointments', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Appointments (
        AppointmentID INT IDENTITY(1,1) PRIMARY KEY,
        ClientID INT NOT NULL,
        TherapistID INT NOT NULL,
        SlotID INT NULL,
        StartsAt DATETIME2 NOT NULL,
        EndsAt DATETIME2 NOT NULL,
        SessionType NVARCHAR(20) NOT NULL, -- video | voice | chat
        Status NVARCHAR(20) NOT NULL DEFAULT 'scheduled', -- scheduled | completed | cancelled
        MeetingRoom NVARCHAR(80) NULL,
        ReminderSent BIT NOT NULL DEFAULT 0,
        Price DECIMAL(10,2) NOT NULL DEFAULT 0,
        PaymentStatus NVARCHAR(20) NOT NULL DEFAULT 'unpaid',
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_Appt_Client FOREIGN KEY (ClientID) REFERENCES dbo.Users(UserID),
        CONSTRAINT FK_Appt_Therapist FOREIGN KEY (TherapistID) REFERENCES dbo.Users(UserID)
    );
END
GO

IF OBJECT_ID('dbo.Payments', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Payments (
        PaymentID INT IDENTITY(1,1) PRIMARY KEY,
        ClientID INT NOT NULL,
        TherapistID INT NOT NULL,
        AppointmentID INT NULL,
        Amount DECIMAL(10,2) NOT NULL,
        PackageType NVARCHAR(30) NOT NULL, -- single | pack4 | pack8 | sliding
        Status NVARCHAR(20) NOT NULL DEFAULT 'paid',
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_Pay_Client FOREIGN KEY (ClientID) REFERENCES dbo.Users(UserID)
    );
END
GO

IF OBJECT_ID('dbo.MoodEntries', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.MoodEntries (
        MoodID INT IDENTITY(1,1) PRIMARY KEY,
        UserID INT NOT NULL,
        Score INT NOT NULL,
        Note NVARCHAR(500) NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_Mood_Users FOREIGN KEY (UserID) REFERENCES dbo.Users(UserID),
        CONSTRAINT CK_Mood_Score CHECK (Score BETWEEN 1 AND 10)
    );
END
GO

IF OBJECT_ID('dbo.JournalEntries', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.JournalEntries (
        JournalID INT IDENTITY(1,1) PRIMARY KEY,
        UserID INT NOT NULL,
        Title NVARCHAR(120) NOT NULL,
        Body NVARCHAR(MAX) NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_Journal_Users FOREIGN KEY (UserID) REFERENCES dbo.Users(UserID)
    );
END
GO

IF OBJECT_ID('dbo.HomeworkAssignments', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.HomeworkAssignments (
        HomeworkID INT IDENTITY(1,1) PRIMARY KEY,
        TherapistID INT NOT NULL,
        ClientID INT NOT NULL,
        Title NVARCHAR(150) NOT NULL,
        Instructions NVARCHAR(2000) NOT NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'assigned',
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_Hw_Therapist FOREIGN KEY (TherapistID) REFERENCES dbo.Users(UserID),
        CONSTRAINT FK_Hw_Client FOREIGN KEY (ClientID) REFERENCES dbo.Users(UserID)
    );
END
GO

IF OBJECT_ID('dbo.LibraryItems', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.LibraryItems (
        ItemID INT IDENTITY(1,1) PRIMARY KEY,
        Title NVARCHAR(150) NOT NULL,
        Category NVARCHAR(40) NOT NULL, -- breathing | meditation | article | video
        Summary NVARCHAR(500) NULL,
        ContentUrl NVARCHAR(400) NULL,
        Body NVARCHAR(MAX) NULL,
        IsPublished BIT NOT NULL DEFAULT 1
    );
END
GO

IF OBJECT_ID('dbo.ChatThreads', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ChatThreads (
        ThreadID INT IDENTITY(1,1) PRIMARY KEY,
        ClientID INT NOT NULL,
        TherapistID INT NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT UQ_ChatThread UNIQUE (ClientID, TherapistID)
    );
END
GO

IF OBJECT_ID('dbo.ChatMessages', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ChatMessages (
        MessageID INT IDENTITY(1,1) PRIMARY KEY,
        ThreadID INT NOT NULL,
        SenderID INT NOT NULL,
        CipherText NVARCHAR(MAX) NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_Msg_Thread FOREIGN KEY (ThreadID) REFERENCES dbo.ChatThreads(ThreadID)
    );
END
GO

IF OBJECT_ID('dbo.CommunityRooms', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CommunityRooms (
        RoomID INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(80) NOT NULL,
        Topic NVARCHAR(80) NOT NULL,
        IsSupportGroup BIT NOT NULL DEFAULT 0,
        LeaderTherapistID INT NULL
    );
END
GO

IF OBJECT_ID('dbo.CommunityMessages', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CommunityMessages (
        MessageID INT IDENTITY(1,1) PRIMARY KEY,
        RoomID INT NOT NULL,
        SenderID INT NOT NULL,
        Body NVARCHAR(2000) NOT NULL,
        IsHidden BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_CMsg_Room FOREIGN KEY (RoomID) REFERENCES dbo.CommunityRooms(RoomID)
    );
END
GO

IF OBJECT_ID('dbo.UserBlocks', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserBlocks (
        BlockID INT IDENTITY(1,1) PRIMARY KEY,
        BlockerID INT NOT NULL,
        BlockedID INT NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT UQ_Block UNIQUE (BlockerID, BlockedID)
    );
END
GO

IF OBJECT_ID('dbo.ChatReports', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ChatReports (
        ReportID INT IDENTITY(1,1) PRIMARY KEY,
        ReporterID INT NOT NULL,
        ReportedUserID INT NULL,
        ContextType NVARCHAR(30) NOT NULL, -- private | community | group
        ContextID INT NULL,
        Reason NVARCHAR(500) NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );
END
GO

IF OBJECT_ID('dbo.SessionNotes', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SessionNotes (
        NoteID INT IDENTITY(1,1) PRIMARY KEY,
        TherapistID INT NOT NULL,
        ClientID INT NOT NULL,
        AppointmentID INT NULL,
        Body NVARCHAR(MAX) NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );
END
GO

IF OBJECT_ID('dbo.Notifications', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Notifications (
        NotificationID INT IDENTITY(1,1) PRIMARY KEY,
        UserID INT NOT NULL,
        Title NVARCHAR(120) NOT NULL,
        Body NVARCHAR(500) NOT NULL,
        Channel NVARCHAR(20) NOT NULL, -- email | sms | inapp
        IsRead BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );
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
