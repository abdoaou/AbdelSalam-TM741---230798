USE MindBalanceDB;
GO

IF OBJECT_ID('dbo.AiCheckInReports', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.AiCheckInReports (
        ReportID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        PatientID INT NOT NULL,
        SessionNumber INT NOT NULL,
        RiskLevel NVARCHAR(20) NOT NULL CONSTRAINT DF_AiCheckInReports_RiskLevel DEFAULT ('low'),
        ReportJson NVARCHAR(MAX) NOT NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_AiCheckInReports_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_AiCheckInReports_Users FOREIGN KEY (PatientID) REFERENCES dbo.Users(UserID)
    );

    CREATE INDEX IX_AiCheckInReports_PatientID ON dbo.AiCheckInReports(PatientID, CreatedAt DESC);
END
GO
