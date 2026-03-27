-- Script tạo tài khoản Admin
-- Username: Admin123
-- Password: Admin123
-- 
-- LƯU Ý: Script này chỉ tạo user và gán role. 
-- Để set password đúng cách, vui lòng dùng action SeedAdmin trong HomeController
-- hoặc đăng ký qua web rồi gán role Admin sau.

USE [FindJob]
GO

-- Kiểm tra và tạo Role Admin nếu chưa có
IF NOT EXISTS (SELECT 1 FROM AspNetRoles WHERE Name = 'Admin')
BEGIN
    DECLARE @AdminRoleId NVARCHAR(450) = NEWID()
    INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp) 
    VALUES (@AdminRoleId, 'Admin', 'ADMIN', NEWID())
    PRINT 'Đã tạo role "Admin"'
END
GO

-- Lấy Role ID của Admin
DECLARE @AdminRoleId NVARCHAR(450)
SELECT @AdminRoleId = Id FROM AspNetRoles WHERE Name = 'Admin'

-- Kiểm tra xem đã có user Admin123 chưa
DECLARE @AdminUserName NVARCHAR(256) = 'Admin123'
DECLARE @AdminEmail NVARCHAR(256) = 'admin@findjob.vn'
DECLARE @AdminId NVARCHAR(450)

SELECT @AdminId = Id FROM AspNetUsers WHERE UserName = @AdminUserName OR Email = @AdminEmail

IF @AdminId IS NULL
BEGIN
    PRINT 'Tài khoản Admin123 chưa tồn tại.'
    PRINT 'Vui lòng:'
    PRINT '1. Đăng ký tài khoản với username "Admin123" qua trang web'
    PRINT '2. Sau đó chạy phần script dưới để gán role Admin'
    PRINT 'HOẶC'
    PRINT '3. Truy cập: /Home/SeedAdmin để tự động tạo tài khoản Admin với password Admin123'
END
ELSE
BEGIN
    PRINT 'Tài khoản Admin123 đã tồn tại. User ID: ' + @AdminId
    
    -- Kiểm tra xem đã có role Admin chưa
    IF NOT EXISTS (SELECT 1 FROM AspNetUserRoles WHERE UserId = @AdminId AND RoleId = @AdminRoleId)
    BEGIN
        INSERT INTO AspNetUserRoles (UserId, RoleId)
        VALUES (@AdminId, @AdminRoleId)
        PRINT 'Đã gán role "Admin" cho tài khoản Admin123'
    END
    ELSE
    BEGIN
        PRINT 'Tài khoản Admin123 đã có role "Admin"'
    END
    
    -- Set EmailConfirmed = true
    UPDATE AspNetUsers 
    SET EmailConfirmed = 1, 
        LockoutEnabled = 0,
        LockoutEnd = NULL
    WHERE Id = @AdminId
    PRINT 'Đã cập nhật thông tin tài khoản (EmailConfirmed = true)'
END
GO

-- Hiển thị danh sách tất cả user có role Admin
PRINT ''
PRINT '========================================'
PRINT 'DANH SÁCH TÀI KHOẢN ADMIN:'
PRINT '========================================'
SELECT 
    u.Id,
    u.UserName AS [Email/UserName],
    u.Email,
    u.FullName,
    u.Phone,
    u.EmailConfirmed,
    u.LockoutEnabled,
    u.CreatedDate,
    r.Name AS [Role]
FROM AspNetUsers u
INNER JOIN AspNetUserRoles ur ON u.Id = ur.UserId
INNER JOIN AspNetRoles r ON ur.RoleId = r.Id
WHERE r.Name = 'Admin'
ORDER BY u.CreatedDate DESC
GO
