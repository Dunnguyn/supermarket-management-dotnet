USE [SupermarketManagement];
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- Run tools/GeneratePasswordHash.ps1, then replace this value with its output.
DECLARE @PasswordHash nvarchar(255) = N'REPLACE_WITH_GENERATED_PBKDF2_HASH';
IF @PasswordHash = N'REPLACE_WITH_GENERATED_PBKDF2_HASH'
    THROW 50005, 'Generate and paste the password hash first.', 1;

UPDATE dbo.UserAccount
SET password_hash = @PasswordHash,
    password_changed_at = SYSUTCDATETIME(),
    failed_login_count = 0,
    updated_at = SYSUTCDATETIME()
WHERE username = 'admin';

IF @@ROWCOUNT = 0
BEGIN
    ROLLBACK TRANSACTION;
    THROW 50003, 'Không tìm thấy tài khoản admin.', 1;
END;

UPDATE rt
SET revoked_at = SYSUTCDATETIME()
FROM dbo.RefreshToken rt
JOIN dbo.UserAccount ua ON ua.user_account_id = rt.user_account_id
WHERE ua.username = 'admin'
  AND rt.revoked_at IS NULL;

COMMIT TRANSACTION;
