-- MindBalance: Therapist registration support
-- Run this against MindBalanceDB in SSMS / sqlcmd

USE MindBalanceDB;
GO

IF COL_LENGTH('dbo.Users', 'PhoneNumber') IS NULL
    ALTER TABLE dbo.Users ADD PhoneNumber NVARCHAR(30) NULL;

IF COL_LENGTH('dbo.Users', 'Specialization') IS NULL
    ALTER TABLE dbo.Users ADD Specialization NVARCHAR(150) NULL;

IF COL_LENGTH('dbo.Users', 'Bio') IS NULL
    ALTER TABLE dbo.Users ADD Bio NVARCHAR(1000) NULL;

IF COL_LENGTH('dbo.Users', 'YearsOfExperience') IS NULL
    ALTER TABLE dbo.Users ADD YearsOfExperience INT NULL;

IF COL_LENGTH('dbo.Users', 'LicenseNumber') IS NULL
    ALTER TABLE dbo.Users ADD LicenseNumber NVARCHAR(100) NULL;

IF COL_LENGTH('dbo.Users', 'DegreeDocument') IS NULL
    ALTER TABLE dbo.Users ADD DegreeDocument NVARCHAR(255) NULL;

IF COL_LENGTH('dbo.Users', 'ApprovalStatus') IS NULL
    ALTER TABLE dbo.Users ADD ApprovalStatus NVARCHAR(20) NOT NULL CONSTRAINT DF_Users_ApprovalStatus DEFAULT ('Approved');

IF COL_LENGTH('dbo.Users', 'RejectionReason') IS NULL
    ALTER TABLE dbo.Users ADD RejectionReason NVARCHAR(500) NULL;
GO

-- Existing non-therapist accounts stay approved (separate batch so new columns are visible)
UPDATE dbo.Users
SET ApprovalStatus = 'Approved'
WHERE ApprovalStatus IS NULL OR LTRIM(RTRIM(ApprovalStatus)) = '';
GO

-- Allow longer user type labels if needed
IF EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.Users') AND name = 'UserType' AND max_length < 80
)
BEGIN
    ALTER TABLE dbo.Users ALTER COLUMN UserType NVARCHAR(40) NOT NULL;
END
GO
