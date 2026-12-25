-- MindBalance: Admin + clinic fields for therapists
-- Run against MindBalanceDB after add_therapist_fields.sql

USE MindBalanceDB;
GO

IF COL_LENGTH('dbo.Users', 'HasClinic') IS NULL
    ALTER TABLE dbo.Users ADD HasClinic BIT NOT NULL CONSTRAINT DF_Users_HasClinic DEFAULT (0);

IF COL_LENGTH('dbo.Users', 'ClinicName') IS NULL
    ALTER TABLE dbo.Users ADD ClinicName NVARCHAR(150) NULL;

IF COL_LENGTH('dbo.Users', 'ClinicAddress') IS NULL
    ALTER TABLE dbo.Users ADD ClinicAddress NVARCHAR(300) NULL;

IF COL_LENGTH('dbo.Users', 'IsBanned') IS NULL
    ALTER TABLE dbo.Users ADD IsBanned BIT NOT NULL CONSTRAINT DF_Users_IsBanned DEFAULT (0);

IF COL_LENGTH('dbo.Users', 'BanReason') IS NULL
    ALTER TABLE dbo.Users ADD BanReason NVARCHAR(500) NULL;
GO
