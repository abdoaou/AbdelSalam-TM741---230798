USE MindBalanceDB;
GO

IF OBJECT_ID('dbo.PasswordResetTokens', 'U') IS NULL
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
