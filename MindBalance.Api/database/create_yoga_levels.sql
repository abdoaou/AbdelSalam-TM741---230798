-- MindBalance: YogaLevels table for admin CRUD
USE MindBalanceDB;
GO

IF OBJECT_ID('dbo.YogaLevels', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.YogaLevels
    (
        LevelID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Name NVARCHAR(150) NOT NULL,
        Description NVARCHAR(1000) NULL,
        Difficulty NVARCHAR(30) NOT NULL DEFAULT ('Beginner'),
        Category NVARCHAR(30) NOT NULL DEFAULT ('Yoga'),
        VideoUrl NVARCHAR(500) NULL,
        ImageUrl NVARCHAR(500) NULL,
        Duration INT NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_YogaLevels_IsActive DEFAULT (1),
        CreatedAt DATETIME NOT NULL CONSTRAINT DF_YogaLevels_CreatedAt DEFAULT (GETDATE()),
        UpdatedAt DATETIME NOT NULL CONSTRAINT DF_YogaLevels_UpdatedAt DEFAULT (GETDATE())
    );
END
GO

-- Seed a few defaults if empty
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
