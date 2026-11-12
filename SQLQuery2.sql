SELECT
    e.employee_code,
    e.full_name,
    u.username,
    u.status,
    r.code AS role_code
FROM dbo.UserAccount u
JOIN dbo.Employee e ON e.employee_id = u.employee_id
JOIN dbo.Role r ON r.role_id = u.role_id
WHERE u.username = 'admin';
