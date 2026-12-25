USE MindBalanceDB;
GO

SET NOCOUNT ON;

DECLARE @Expected TABLE (TableName SYSNAME);
INSERT INTO @Expected (TableName) VALUES
    (N'Users'), (N'UserSessions'), (N'PasswordResetTokens'),
    (N'BreathingTechniques'), (N'BreathingTechniquePhases'), (N'YogaLevels'),
    (N'IntakeProfiles'), (N'TherapistReviews'), (N'AvailabilitySlots'),
    (N'Appointments'), (N'Payments'), (N'MoodEntries'), (N'JournalEntries'),
    (N'HomeworkAssignments'), (N'LibraryItems'), (N'ChatThreads'),
    (N'ChatMessages'), (N'CommunityRooms'), (N'CommunityMessages'),
    (N'UserBlocks'), (N'ChatReports'), (N'SessionNotes'),
    (N'Notifications'), (N'AiCheckInReports');

DECLARE @Missing NVARCHAR(MAX) = N'';
SELECT @Missing = @Missing + e.TableName + N', '
FROM @Expected e
WHERE OBJECT_ID(N'dbo.' + e.TableName, N'U') IS NULL;

IF LEN(@Missing) > 0
BEGIN
    RAISERROR(N'Missing tables: %s', 16, 1, @Missing);
    RETURN;
END

PRINT N'PASS: all 24 expected tables exist.';

DECLARE @PatientID INT, @TherapistID INT, @SlotID INT, @AppointmentID INT, @ThreadID INT, @RoomID INT, @TechniqueID INT;

BEGIN TRANSACTION;

INSERT INTO dbo.Users (FullName, Email, PasswordHash, UserType, DisplayName, ApprovalStatus)
VALUES (N'Schema Test Patient', N'schema.test.patient@mindbalance.local', N'test-hash', N'Patient', N'SchemaPatient', N'Approved');
SET @PatientID = SCOPE_IDENTITY();

INSERT INTO dbo.Users (FullName, Email, PasswordHash, UserType, DisplayName, ApprovalStatus, Specialization, SessionPrice)
VALUES (N'Schema Test Therapist', N'schema.test.therapist@mindbalance.local', N'test-hash', N'Therapist', N'SchemaTherapist', N'Approved', N'Anxiety', 40.00);
SET @TherapistID = SCOPE_IDENTITY();

INSERT INTO dbo.UserSessions (UserID, TokenHash, ExpiresAt)
VALUES (@PatientID, N'test-token-hash', DATEADD(HOUR, 1, GETDATE()));

INSERT INTO dbo.PasswordResetTokens (UserID, CodeHash, ExpiresAt)
VALUES (@PatientID, N'0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef', DATEADD(MINUTE, 20, SYSUTCDATETIME()));

INSERT INTO dbo.IntakeProfiles (UserID, Goals, Concerns, PreferredLanguage, Budget)
VALUES (@PatientID, N'Reduce anxiety', N'Sleep', N'English', 50.00);

INSERT INTO dbo.AvailabilitySlots (TherapistID, StartsAt, EndsAt)
VALUES (@TherapistID, DATEADD(DAY, 1, SYSUTCDATETIME()), DATEADD(HOUR, 25, SYSUTCDATETIME()));
SET @SlotID = SCOPE_IDENTITY();

INSERT INTO dbo.Appointments (ClientID, TherapistID, SlotID, StartsAt, EndsAt, SessionType, Price)
VALUES (@PatientID, @TherapistID, @SlotID, DATEADD(DAY, 1, SYSUTCDATETIME()), DATEADD(HOUR, 25, SYSUTCDATETIME()), N'video', 40.00);
SET @AppointmentID = SCOPE_IDENTITY();

INSERT INTO dbo.Payments (ClientID, TherapistID, AppointmentID, Amount, PackageType)
VALUES (@PatientID, @TherapistID, @AppointmentID, 40.00, N'single');

INSERT INTO dbo.TherapistReviews (TherapistID, ClientID, Rating, Comment)
VALUES (@TherapistID, @PatientID, 5, N'Helpful session');

INSERT INTO dbo.MoodEntries (UserID, Score, Note)
VALUES (@PatientID, 7, N'Feeling steadier');

INSERT INTO dbo.JournalEntries (UserID, Title, Body)
VALUES (@PatientID, N'Test journal', N'Tested journal insert.');

INSERT INTO dbo.HomeworkAssignments (TherapistID, ClientID, Title, Instructions)
VALUES (@TherapistID, @PatientID, N'Breathing practice', N'Practice box breathing for 5 minutes.');

INSERT INTO dbo.ChatThreads (ClientID, TherapistID)
VALUES (@PatientID, @TherapistID);
SET @ThreadID = SCOPE_IDENTITY();

INSERT INTO dbo.ChatMessages (ThreadID, SenderID, CipherText)
VALUES (@ThreadID, @PatientID, N'encrypted-test-message');

SELECT TOP (1) @RoomID = RoomID FROM dbo.CommunityRooms ORDER BY RoomID;
INSERT INTO dbo.CommunityMessages (RoomID, SenderID, Body)
VALUES (@RoomID, @PatientID, N'Test community message');

INSERT INTO dbo.UserBlocks (BlockerID, BlockedID)
VALUES (@PatientID, @TherapistID);

INSERT INTO dbo.ChatReports (ReporterID, ReportedUserID, ContextType, ContextID, Reason)
VALUES (@PatientID, @TherapistID, N'private', @ThreadID, N'Test report');

INSERT INTO dbo.SessionNotes (TherapistID, ClientID, AppointmentID, Body)
VALUES (@TherapistID, @PatientID, @AppointmentID, N'Test session note');

INSERT INTO dbo.Notifications (UserID, Title, Body, Channel)
VALUES (@PatientID, N'Test notification', N'Schema test', N'inapp');

INSERT INTO dbo.AiCheckInReports (PatientID, SessionNumber, RiskLevel, ReportJson)
VALUES (@PatientID, 1, N'low', N'{"ok":true}');

SELECT TOP (1) @TechniqueID = TechniqueID FROM dbo.BreathingTechniques ORDER BY TechniqueID;
IF @TechniqueID IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.BreathingTechniquePhases WHERE TechniqueID = @TechniqueID)
BEGIN
    RAISERROR(N'Breathing techniques or phases were not seeded.', 16, 1);
    ROLLBACK TRANSACTION;
    RETURN;
END

PRINT N'PASS: insert path succeeded for core and care tables.';

-- Constraint tests
DECLARE @ConstraintFailures INT = 0;

BEGIN TRY
    INSERT INTO dbo.Users (FullName, Email, PasswordHash, UserType)
    VALUES (N'Bad Type', N'bad.type@mindbalance.local', N'x', N'Visitor');
    SET @ConstraintFailures += 1;
    PRINT N'FAIL: UserType check allowed an invalid role.';
END TRY
BEGIN CATCH
    PRINT N'PASS: UserType check rejected invalid role.';
END CATCH

BEGIN TRY
    INSERT INTO dbo.Users (FullName, Email, PasswordHash, UserType)
    VALUES (N'Duplicate Email', N'schema.test.patient@mindbalance.local', N'x', N'Patient');
    SET @ConstraintFailures += 1;
    PRINT N'FAIL: duplicate email was allowed.';
END TRY
BEGIN CATCH
    PRINT N'PASS: unique email constraint rejected duplicate.';
END CATCH

BEGIN TRY
    INSERT INTO dbo.MoodEntries (UserID, Score) VALUES (@PatientID, 11);
    SET @ConstraintFailures += 1;
    PRINT N'FAIL: mood score check allowed 11.';
END TRY
BEGIN CATCH
    PRINT N'PASS: mood score check rejected 11.';
END CATCH

BEGIN TRY
    INSERT INTO dbo.TherapistReviews (TherapistID, ClientID, Rating) VALUES (@TherapistID, @PatientID, 0);
    SET @ConstraintFailures += 1;
    PRINT N'FAIL: review rating check allowed 0.';
END TRY
BEGIN CATCH
    PRINT N'PASS: review rating check rejected 0.';
END CATCH

BEGIN TRY
    INSERT INTO dbo.UserSessions (UserID, TokenHash, ExpiresAt)
    VALUES (999999, N'orphan', DATEADD(HOUR, 1, GETDATE()));
    SET @ConstraintFailures += 1;
    PRINT N'FAIL: session FK allowed missing user.';
END TRY
BEGIN CATCH
    PRINT N'PASS: session FK rejected missing user.';
END CATCH

IF @ConstraintFailures > 0
BEGIN
    ROLLBACK TRANSACTION;
    RAISERROR(N'One or more constraint tests failed.', 16, 1);
    RETURN;
END

ROLLBACK TRANSACTION;
PRINT N'PASS: test rows rolled back; seed data left intact.';

SELECT t.name AS TableName, SUM(p.rows) AS [RowCount]
FROM sys.tables t
JOIN sys.partitions p ON p.object_id = t.object_id AND p.index_id IN (0, 1)
GROUP BY t.name
ORDER BY t.name;
GO
