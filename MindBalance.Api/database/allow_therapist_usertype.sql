-- Allow Therapist accounts in Users.UserType
-- Original DB check only permitted Patient and Content Helper.

USE MindBalanceDB;
GO

DECLARE @constraintName NVARCHAR(200);

SELECT @constraintName = cc.name
FROM sys.check_constraints cc
WHERE cc.parent_object_id = OBJECT_ID('dbo.Users')
  AND cc.definition LIKE '%UserType%';

IF @constraintName IS NOT NULL
BEGIN
    EXEC('ALTER TABLE dbo.Users DROP CONSTRAINT [' + @constraintName + ']');
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.check_constraints
    WHERE parent_object_id = OBJECT_ID('dbo.Users')
      AND name = 'CK_Users_UserType'
)
BEGIN
    ALTER TABLE dbo.Users
    ADD CONSTRAINT CK_Users_UserType
    CHECK ([UserType] IN (N'Patient', N'Content Helper', N'Therapist', N'Admin'));
END
GO
