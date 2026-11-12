USE [SupermarketManagement];
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- Run tools/GeneratePasswordHash.ps1, then replace this value with its output.
DECLARE @PasswordHash nvarchar(255) = N'REPLACE_WITH_GENERATED_PBKDF2_HASH';
IF @PasswordHash = N'REPLACE_WITH_GENERATED_PBKDF2_HASH'
    THROW 50004, 'Generate and paste the administrator password hash first.', 1;
DECLARE @RoleId int = (
    SELECT role_id
    FROM dbo.Role
    WHERE code = 'ADMIN'
);

IF @RoleId IS NULL
BEGIN
    ROLLBACK TRANSACTION;
    THROW 50001, 'Không tìm thấy role ADMIN. Hãy chạy 02_seed.sql trước.', 1;
END;

IF EXISTS (
    SELECT 1
    FROM dbo.UserAccount
    WHERE username = 'admin'
)
BEGIN
    ROLLBACK TRANSACTION;
    THROW 50002, 'Username admin đã tồn tại. Hãy chọn username khác.', 1;
END;

INSERT dbo.Employee
    (employee_code, full_name, created_at, updated_at)
VALUES
    ('E0001', N'Administrator', SYSUTCDATETIME(), SYSUTCDATETIME());

DECLARE @EmployeeId bigint = CONVERT(bigint, SCOPE_IDENTITY());

INSERT dbo.UserAccount
    (employee_id, role_id, username, password_hash,
     password_changed_at, created_at, updated_at)
VALUES
    (@EmployeeId, @RoleId, 'admin', @PasswordHash,
     SYSUTCDATETIME(), SYSUTCDATETIME(), SYSUTCDATETIME());

COMMIT TRANSACTION;
