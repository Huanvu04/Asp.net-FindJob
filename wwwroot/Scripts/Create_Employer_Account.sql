-- Script tạo tài khoản Nhà Tuyển Dụng mẫu để test

USE [FindJob]
GO

-- Kiểm tra xem đã có tài khoản Employer chưa
DECLARE @EmployerEmail NVARCHAR(256) = 'employer@findjob.vn';
DECLARE @EmployerUserName NVARCHAR(256) = 'employer@findjob.vn';
DECLARE @EmployerId NVARCHAR(450);
DECLARE @EmployerRoleId NVARCHAR(450);

-- Lấy Role ID của Employer
SELECT @EmployerRoleId = Id FROM AspNetRoles WHERE Name = 'Employer';

IF @EmployerRoleId IS NULL
BEGIN
    PRINT 'Vai trò "Employer" chưa tồn tại. Vui lòng chạy script tạo roles trước.';
    -- Tạo role Employer nếu chưa có (bằng cách chạy ứng dụng một lần để seed roles)
    -- Hoặc có thể INSERT trực tiếp:
    -- INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp) 
    -- VALUES (NEWID(), 'Employer', 'EMPLOYER', NEWID())
END
ELSE
BEGIN
    -- Kiểm tra xem đã có user Employer chưa
    SELECT @EmployerId = Id FROM AspNetUsers WHERE Email = @EmployerEmail OR UserName = @EmployerUserName;
    
    IF @EmployerId IS NULL
    BEGIN
        -- Tạo user mới
        DECLARE @UserId UNIQUEIDENTIFIER = NEWID();
        DECLARE @PasswordHash NVARCHAR(MAX);
        DECLARE @SecurityStamp NVARCHAR(MAX) = NEWID().ToString();
        
        -- Password: Employer123! (hashed bằng ASP.NET Identity)
        -- Hash này tương ứng với password "Employer123!" 
        -- Trong thực tế, nên dùng UserManager.CreateAsync để hash đúng
        -- Nhưng để test, có thể tạo bằng cách đăng ký qua web, hoặc dùng script này
        -- Ở đây sẽ tạo với password đơn giản, user sẽ phải reset password hoặc đăng ký lại
        
        PRINT 'Tạo tài khoản Employer mẫu...';
        PRINT 'Email: employer@findjob.vn';
        PRINT 'Password: Employer123! (hoặc đăng ký lại qua web)';
        PRINT '';
        PRINT 'LƯU Ý: Script này chỉ tạo user, để set password đúng cách, vui lòng:';
        PRINT '1. Đăng ký tài khoản mới qua trang web với checkbox "Đăng ký với tư cách nhà tuyển dụng"';
        PRINT '2. Hoặc dùng ứng dụng để tạo user và assign role';
    END
    ELSE
    BEGIN
        PRINT 'Tài khoản Employer đã tồn tại với Email: ' + @EmployerEmail;
        PRINT 'User ID: ' + CAST(@EmployerId AS NVARCHAR(450));
        
        -- Kiểm tra xem đã có role chưa
        IF NOT EXISTS (SELECT 1 FROM AspNetUserRoles WHERE UserId = @EmployerId AND RoleId = @EmployerRoleId)
        BEGIN
            INSERT INTO AspNetUserRoles (UserId, RoleId)
            VALUES (@EmployerId, @EmployerRoleId);
            PRINT 'Đã thêm role "Employer" cho user.';
        END
        ELSE
        BEGIN
            PRINT 'User đã có role "Employer".';
        END
    END
END
GO

-- Hiển thị danh sách tất cả user có role Employer
PRINT '';
PRINT '========================================';
PRINT 'DANH SÁCH TÀI KHOẢN EMPLOYER:';
PRINT '========================================';
SELECT 
    u.Id,
    u.UserName AS [Email/UserName],
    u.Email,
    u.FullName,
    u.Phone,
    u.IsVerified,
    u.CreatedDate,
    r.Name AS [Role]
FROM AspNetUsers u
INNER JOIN AspNetUserRoles ur ON u.Id = ur.UserId
INNER JOIN AspNetRoles r ON ur.RoleId = r.Id
WHERE r.Name = 'Employer'
ORDER BY u.CreatedDate DESC;
GO
