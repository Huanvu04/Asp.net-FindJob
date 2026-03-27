-- Script để thêm dữ liệu mẫu vào database QLJob
-- Chạy script này sau khi đã chạy UpdateIdentitySchema.sql

USE [QLJob]
GO

-- Xóa dữ liệu cũ (tùy chọn - chỉ dùng khi muốn reset)
-- DELETE FROM tb_JobApplication
-- DELETE FROM tb_JobSkill
-- DELETE FROM tb_Job
-- DELETE FROM tb_Applicant
-- DELETE FROM tb_CompanyImage
-- DELETE FROM tb_Company

-- Thêm dữ liệu mẫu cho Locations
IF NOT EXISTS (SELECT * FROM tb_Location WHERE LocationName = N'Hồ Chí Minh')
BEGIN
    INSERT INTO tb_Location (LocationName, IsActive) VALUES (N'Hồ Chí Minh', 1)
END
IF NOT EXISTS (SELECT * FROM tb_Location WHERE LocationName = N'Hà Nội')
BEGIN
    INSERT INTO tb_Location (LocationName, IsActive) VALUES (N'Hà Nội', 1)
END
IF NOT EXISTS (SELECT * FROM tb_Location WHERE LocationName = N'Đà Nẵng')
BEGIN
    INSERT INTO tb_Location (LocationName, IsActive) VALUES (N'Đà Nẵng', 1)
END
IF NOT EXISTS (SELECT * FROM tb_Location WHERE LocationName = N'Cần Thơ')
BEGIN
    INSERT INTO tb_Location (LocationName, IsActive) VALUES (N'Cần Thơ', 1)
END
GO

-- Thêm dữ liệu mẫu cho Positions
IF NOT EXISTS (SELECT * FROM tb_Position WHERE PositionName = N'Nhân viên')
BEGIN
    INSERT INTO tb_Position (PositionName, IsActive) VALUES (N'Nhân viên', 1)
END
IF NOT EXISTS (SELECT * FROM tb_Position WHERE PositionName = N'Chuyên viên')
BEGIN
    INSERT INTO tb_Position (PositionName, IsActive) VALUES (N'Chuyên viên', 1)
END
IF NOT EXISTS (SELECT * FROM tb_Position WHERE PositionName = N'Trưởng phòng')
BEGIN
    INSERT INTO tb_Position (PositionName, IsActive) VALUES (N'Trưởng phòng', 1)
END
IF NOT EXISTS (SELECT * FROM tb_Position WHERE PositionName = N'Lập trình viên')
BEGIN
    INSERT INTO tb_Position (PositionName, IsActive) VALUES (N'Lập trình viên', 1)
END
GO

-- Thêm dữ liệu mẫu cho Experience
IF NOT EXISTS (SELECT * FROM tb_Experience WHERE ExperienceLevel = N'Không yêu cầu')
BEGIN
    INSERT INTO tb_Experience (ExperienceLevel) VALUES (N'Không yêu cầu')
END
IF NOT EXISTS (SELECT * FROM tb_Experience WHERE ExperienceLevel = N'1-2 năm')
BEGIN
    INSERT INTO tb_Experience (ExperienceLevel) VALUES (N'1-2 năm')
END
IF NOT EXISTS (SELECT * FROM tb_Experience WHERE ExperienceLevel = N'2-5 năm')
BEGIN
    INSERT INTO tb_Experience (ExperienceLevel) VALUES (N'2-5 năm')
END
IF NOT EXISTS (SELECT * FROM tb_Experience WHERE ExperienceLevel = N'Trên 5 năm')
BEGIN
    INSERT INTO tb_Experience (ExperienceLevel) VALUES (N'Trên 5 năm')
END
GO

-- Thêm dữ liệu mẫu cho Level
IF NOT EXISTS (SELECT * FROM tb_Level WHERE LevelName = N'Fresher')
BEGIN
    INSERT INTO tb_Level (LevelName) VALUES (N'Fresher')
END
IF NOT EXISTS (SELECT * FROM tb_Level WHERE LevelName = N'Junior')
BEGIN
    INSERT INTO tb_Level (LevelName) VALUES (N'Junior')
END
IF NOT EXISTS (SELECT * FROM tb_Level WHERE LevelName = N'Middle')
BEGIN
    INSERT INTO tb_Level (LevelName) VALUES (N'Middle')
END
IF NOT EXISTS (SELECT * FROM tb_Level WHERE LevelName = N'Senior')
BEGIN
    INSERT INTO tb_Level (LevelName) VALUES (N'Senior')
END
GO

-- Thêm dữ liệu mẫu cho Salary
IF NOT EXISTS (SELECT * FROM tb_Salary WHERE SalaryRange = N'5-10 triệu')
BEGIN
    INSERT INTO tb_Salary (SalaryRange, SalaryMin, SalaryMax) VALUES (N'5-10 triệu', 5000000, 10000000)
END
IF NOT EXISTS (SELECT * FROM tb_Salary WHERE SalaryRange = N'10-15 triệu')
BEGIN
    INSERT INTO tb_Salary (SalaryRange, SalaryMin, SalaryMax) VALUES (N'10-15 triệu', 10000000, 15000000)
END
IF NOT EXISTS (SELECT * FROM tb_Salary WHERE SalaryRange = N'15-20 triệu')
BEGIN
    INSERT INTO tb_Salary (SalaryRange, SalaryMin, SalaryMax) VALUES (N'15-20 triệu', 15000000, 20000000)
END
IF NOT EXISTS (SELECT * FROM tb_Salary WHERE SalaryRange = N'20-25 triệu')
BEGIN
    INSERT INTO tb_Salary (SalaryRange, SalaryMin, SalaryMax) VALUES (N'20-25 triệu', 20000000, 25000000)
END
IF NOT EXISTS (SELECT * FROM tb_Salary WHERE SalaryRange = N'25-30 triệu')
BEGIN
    INSERT INTO tb_Salary (SalaryRange, SalaryMin, SalaryMax) VALUES (N'25-30 triệu', 25000000, 30000000)
END
IF NOT EXISTS (SELECT * FROM tb_Salary WHERE SalaryRange = N'Trên 30 triệu')
BEGIN
    INSERT INTO tb_Salary (SalaryRange, SalaryMin, SalaryMax) VALUES (N'Trên 30 triệu', 30000000, 50000000)
END
GO

-- Thêm dữ liệu mẫu cho JobCategory
IF NOT EXISTS (SELECT * FROM tb_JobCategory WHERE CategoryName = N'Công nghệ thông tin')
BEGIN
    INSERT INTO tb_JobCategory (CategoryName, Alias, Icon, IsActive, CreatedDate) 
    VALUES (N'Công nghệ thông tin', N'cong-nghe-thong-tin', N'fas fa-laptop-code', 1, GETDATE())
END
IF NOT EXISTS (SELECT * FROM tb_JobCategory WHERE CategoryName = N'Kinh doanh / Bán hàng')
BEGIN
    INSERT INTO tb_JobCategory (CategoryName, Alias, Icon, IsActive, CreatedDate) 
    VALUES (N'Kinh doanh / Bán hàng', N'kinh-doanh-ban-hang', N'fas fa-chart-line', 1, GETDATE())
END
IF NOT EXISTS (SELECT * FROM tb_JobCategory WHERE CategoryName = N'Marketing / Truyền thông')
BEGIN
    INSERT INTO tb_JobCategory (CategoryName, Alias, Icon, IsActive, CreatedDate) 
    VALUES (N'Marketing / Truyền thông', N'marketing-truyen-thong', N'fas fa-bullhorn', 1, GETDATE())
END
IF NOT EXISTS (SELECT * FROM tb_JobCategory WHERE CategoryName = N'Kế toán / Tài chính')
BEGIN
    INSERT INTO tb_JobCategory (CategoryName, Alias, Icon, IsActive, CreatedDate) 
    VALUES (N'Kế toán / Tài chính', N'ke-toan-tai-chinh', N'fas fa-calculator', 1, GETDATE())
END
IF NOT EXISTS (SELECT * FROM tb_JobCategory WHERE CategoryName = N'Nhân sự')
BEGIN
    INSERT INTO tb_JobCategory (CategoryName, Alias, Icon, IsActive, CreatedDate) 
    VALUES (N'Nhân sự', N'nhan-su', N'fas fa-users', 1, GETDATE())
END
IF NOT EXISTS (SELECT * FROM tb_JobCategory WHERE CategoryName = N'Du lịch')
BEGIN
    INSERT INTO tb_JobCategory (CategoryName, Alias, Icon, IsActive, CreatedDate) 
    VALUES (N'Du lịch', N'du-lich', N'fas fa-plane', 1, GETDATE())
END
IF NOT EXISTS (SELECT * FROM tb_JobCategory WHERE CategoryName = N'Giáo dục / Đào tạo')
BEGIN
    INSERT INTO tb_JobCategory (CategoryName, Alias, Icon, IsActive, CreatedDate) 
    VALUES (N'Giáo dục / Đào tạo', N'giao-duc-dao-tao', N'fas fa-graduation-cap', 1, GETDATE())
END
IF NOT EXISTS (SELECT * FROM tb_JobCategory WHERE CategoryName = N'Y tế / Sức khỏe')
BEGIN
    INSERT INTO tb_JobCategory (CategoryName, Alias, Icon, IsActive, CreatedDate) 
    VALUES (N'Y tế / Sức khỏe', N'y-te-suc-khoe', N'fas fa-heartbeat', 1, GETDATE())
END
GO

-- Thêm dữ liệu mẫu cho Company
DECLARE @Company1 INT, @Company2 INT, @Company3 INT, @Company4 INT, @Company5 INT
DECLARE @Location1 INT, @Location2 INT
DECLARE @Salary1 INT, @Salary2 INT, @Salary3 INT
DECLARE @Position1 INT, @Position2 INT
DECLARE @Experience1 INT, @Experience2 INT
DECLARE @Level1 INT, @Level2 INT
DECLARE @Category1 INT, @Category2 INT

-- Lấy IDs
SELECT @Location1 = LocationID FROM tb_Location WHERE LocationName = N'Hồ Chí Minh'
SELECT @Location2 = LocationID FROM tb_Location WHERE LocationName = N'Hà Nội'
SELECT @Salary1 = SalaryID FROM tb_Salary WHERE SalaryRange = N'15-20 triệu'
SELECT @Salary2 = SalaryID FROM tb_Salary WHERE SalaryRange = N'20-25 triệu'
SELECT @Salary3 = SalaryID FROM tb_Salary WHERE SalaryRange = N'25-30 triệu'
SELECT @Position1 = PositionID FROM tb_Position WHERE PositionName = N'Lập trình viên'
SELECT @Position2 = PositionID FROM tb_Position WHERE PositionName = N'Chuyên viên'
SELECT @Experience1 = ExperienceID FROM tb_Experience WHERE ExperienceLevel = N'1-2 năm'
SELECT @Experience2 = ExperienceID FROM tb_Experience WHERE ExperienceLevel = N'2-5 năm'
SELECT @Level1 = LevelID FROM tb_Level WHERE LevelName = N'Junior'
SELECT @Level2 = LevelID FROM tb_Level WHERE LevelName = N'Middle'
SELECT @Category1 = JobCategoryID FROM tb_JobCategory WHERE CategoryName = N'Công nghệ thông tin'
SELECT @Category2 = JobCategoryID FROM tb_JobCategory WHERE CategoryName = N'Kinh doanh / Bán hàng'

-- Thêm Companies
IF NOT EXISTS (SELECT * FROM tb_Company WHERE CompanyName = N'FPT Software')
BEGIN
    INSERT INTO tb_Company (CompanyName, CompanyDescription, CompanyEmail, CompanyAddress, Alias, IsActive, CreatedDate)
    VALUES (N'FPT Software', N'Công ty phần mềm hàng đầu Việt Nam', N'hr@fptsoftware.com', N'17 Duy Tân, Cầu Giấy, Hà Nội', N'fpt-software', 1, GETDATE())
    SET @Company1 = SCOPE_IDENTITY()
END
ELSE
BEGIN
    SELECT @Company1 = CompanyID FROM tb_Company WHERE CompanyName = N'FPT Software'
END

IF NOT EXISTS (SELECT * FROM tb_Company WHERE CompanyName = N'PTravel')
BEGIN
    INSERT INTO tb_Company (CompanyName, CompanyDescription, CompanyEmail, CompanyAddress, Alias, IsActive, CreatedDate)
    VALUES (N'PTravel', N'Công ty du lịch và lữ hành', N'info@ptravel.com', N'123 Nguyễn Huệ, Q1, TP.HCM', N'ptravel', 1, GETDATE())
    SET @Company2 = SCOPE_IDENTITY()
END
ELSE
BEGIN
    SELECT @Company2 = CompanyID FROM tb_Company WHERE CompanyName = N'PTravel'
END

IF NOT EXISTS (SELECT * FROM tb_Company WHERE CompanyName = N'Viettel Solutions')
BEGIN
    INSERT INTO tb_Company (CompanyName, CompanyDescription, CompanyEmail, CompanyAddress, Alias, IsActive, CreatedDate)
    VALUES (N'Viettel Solutions', N'Giải pháp công nghệ thông tin', N'career@viettel.vn', N'1 Giang Văn Minh, Ba Đình, Hà Nội', N'viettel-solutions', 1, GETDATE())
    SET @Company3 = SCOPE_IDENTITY()
END
ELSE
BEGIN
    SELECT @Company3 = CompanyID FROM tb_Company WHERE CompanyName = N'Viettel Solutions'
END

IF NOT EXISTS (SELECT * FROM tb_Company WHERE CompanyName = N'VinGroup')
BEGIN
    INSERT INTO tb_Company (CompanyName, CompanyDescription, CompanyEmail, CompanyAddress, Alias, IsActive, CreatedDate)
    VALUES (N'VinGroup', N'Tập đoàn đa ngành hàng đầu Việt Nam', N'hr@vingroup.net', N'7 Đại lộ Thăng Long, Hà Nội', N'vingroup', 1, GETDATE())
    SET @Company4 = SCOPE_IDENTITY()
END
ELSE
BEGIN
    SELECT @Company4 = CompanyID FROM tb_Company WHERE CompanyName = N'VinGroup'
END

IF NOT EXISTS (SELECT * FROM tb_Company WHERE CompanyName = N'Techcombank')
BEGIN
    INSERT INTO tb_Company (CompanyName, CompanyDescription, CompanyEmail, CompanyAddress, Alias, IsActive, CreatedDate)
    VALUES (N'Techcombank', N'Ngân hàng thương mại', N'hr@techcombank.com', N'191 Bà Triệu, Hà Nội', N'techcombank', 1, GETDATE())
    SET @Company5 = SCOPE_IDENTITY()
END
ELSE
BEGIN
    SELECT @Company5 = CompanyID FROM tb_Company WHERE CompanyName = N'Techcombank'
END
GO

-- Thêm Jobs mẫu
DECLARE @Company1 INT, @Company2 INT, @Company3 INT, @Company4 INT, @Company5 INT
DECLARE @Location1 INT, @Location2 INT
DECLARE @Salary1 INT, @Salary2 INT, @Salary3 INT
DECLARE @Position1 INT, @Position2 INT
DECLARE @Experience1 INT, @Experience2 INT
DECLARE @Level1 INT, @Level2 INT
DECLARE @Category1 INT, @Category2 INT

SELECT @Company1 = CompanyID FROM tb_Company WHERE CompanyName = N'FPT Software'
SELECT @Company2 = CompanyID FROM tb_Company WHERE CompanyName = N'PTravel'
SELECT @Company3 = CompanyID FROM tb_Company WHERE CompanyName = N'Viettel Solutions'
SELECT @Company4 = CompanyID FROM tb_Company WHERE CompanyName = N'VinGroup'
SELECT @Company5 = CompanyID FROM tb_Company WHERE CompanyName = N'Techcombank'
SELECT @Location1 = LocationID FROM tb_Location WHERE LocationName = N'Hồ Chí Minh'
SELECT @Location2 = LocationID FROM tb_Location WHERE LocationName = N'Hà Nội'
SELECT @Salary1 = SalaryID FROM tb_Salary WHERE SalaryRange = N'15-20 triệu'
SELECT @Salary2 = SalaryID FROM tb_Salary WHERE SalaryRange = N'20-25 triệu'
SELECT @Salary3 = SalaryID FROM tb_Salary WHERE SalaryRange = N'25-30 triệu'
SELECT @Position1 = PositionID FROM tb_Position WHERE PositionName = N'Lập trình viên'
SELECT @Position2 = PositionID FROM tb_Position WHERE PositionName = N'Chuyên viên'
SELECT @Experience1 = ExperienceID FROM tb_Experience WHERE ExperienceLevel = N'1-2 năm'
SELECT @Experience2 = ExperienceID FROM tb_Experience WHERE ExperienceLevel = N'2-5 năm'
SELECT @Level1 = LevelID FROM tb_Level WHERE LevelName = N'Junior'
SELECT @Level2 = LevelID FROM tb_Level WHERE LevelName = N'Middle'
SELECT @Category1 = JobCategoryID FROM tb_JobCategory WHERE CategoryName = N'Công nghệ thông tin'
SELECT @Category2 = JobCategoryID FROM tb_JobCategory WHERE CategoryName = N'Kinh doanh / Bán hàng'

-- Job 1: Lập trình viên di động
IF NOT EXISTS (SELECT * FROM tb_Job WHERE JobTitle = N'Lập trình viên di động')
BEGIN
    INSERT INTO tb_Job (JobTitle, CompanyID, SalaryID, PositionID, ExperienceID, LocationID, LevelID, JobCategoryID, 
                       Alias, JobDescription, JobRequirements, JobBenefits, IsActive, IsNow, EndDate, CreatedDate, ViewCount)
    VALUES (N'Lập trình viên di động', @Company1, @Salary1, @Position1, @Experience1, @Location1, @Level1, @Category1,
            N'lap-trinh-vien-di-dong',
            N'<p>Chúng tôi đang tìm kiếm Lập trình viên di động có kinh nghiệm phát triển ứng dụng mobile trên nền tảng iOS và Android.</p><p><strong>Mô tả công việc:</strong></p><ul><li>Phát triển ứng dụng mobile sử dụng React Native hoặc Flutter</li><li>Tham gia vào quá trình thiết kế và phát triển sản phẩm</li><li>Làm việc với team để đảm bảo chất lượng code</li></ul>',
            N'<p><strong>Yêu cầu:</strong></p><ul><li>Kinh nghiệm 1-2 năm phát triển ứng dụng mobile</li><li>Thành thạo React Native hoặc Flutter</li><li>Hiểu biết về RESTful API</li><li>Kỹ năng làm việc nhóm tốt</li></ul>',
            N'<p><strong>Quyền lợi:</strong></p><ul><li>Lương cạnh tranh 15-20 triệu</li><li>Bảo hiểm đầy đủ</li><li>Môi trường làm việc năng động</li><li>Cơ hội phát triển nghề nghiệp</li></ul>',
            1, 1, DATEADD(day, 30, GETDATE()), GETDATE(), 0)
END

-- Job 2: Nhân viên Điều hành Tour
IF NOT EXISTS (SELECT * FROM tb_Job WHERE JobTitle = N'Nhân viên Điều hành Tour')
BEGIN
    INSERT INTO tb_Job (JobTitle, CompanyID, SalaryID, PositionID, ExperienceID, LocationID, LevelID, JobCategoryID,
                       Alias, JobDescription, JobRequirements, JobBenefits, IsActive, IsNow, EndDate, CreatedDate, ViewCount)
    VALUES (N'Nhân viên Điều hành Tour', @Company2, @Salary2, @Position2, @Experience1, @Location1, @Level1, 
            (SELECT JobCategoryID FROM tb_JobCategory WHERE CategoryName = N'Du lịch'),
            N'nhan-vien-dieu-hanh-tour',
            N'<p>Tuyển dụng Nhân viên Điều hành Tour có kinh nghiệm trong ngành du lịch.</p>',
            N'<p>Yêu cầu: Tốt nghiệp đại học, có kinh nghiệm 1-2 năm, giao tiếp tốt</p>',
            N'<p>Quyền lợi: Lương 20-25 triệu, thưởng theo tour, bảo hiểm</p>',
            1, 1, DATEADD(day, 15, GETDATE()), GETDATE(), 0)
END

-- Job 3: Chuyên viên Marketing
IF NOT EXISTS (SELECT * FROM tb_Job WHERE JobTitle = N'Chuyên viên Marketing')
BEGIN
    INSERT INTO tb_Job (JobTitle, CompanyID, SalaryID, PositionID, ExperienceID, LocationID, LevelID, JobCategoryID,
                       Alias, JobDescription, JobRequirements, JobBenefits, IsActive, IsNow, EndDate, CreatedDate, ViewCount)
    VALUES (N'Chuyên viên Marketing', @Company3, @Salary2, @Position2, @Experience2, @Location2, @Level2,
            (SELECT JobCategoryID FROM tb_JobCategory WHERE CategoryName = N'Marketing / Truyền thông'),
            N'chuyen-vien-marketing',
            N'<p>Tuyển dụng Chuyên viên Marketing có kinh nghiệm trong digital marketing và truyền thông.</p>',
            N'<p>Yêu cầu: Tốt nghiệp đại học, kinh nghiệm 2-5 năm, thành thạo các công cụ marketing</p>',
            N'<p>Quyền lợi: Lương 20-25 triệu, thưởng theo KPI, đào tạo liên tục</p>',
            1, 1, DATEADD(day, 25, GETDATE()), GETDATE(), 0)
END

-- Job 4: Kế toán trưởng
IF NOT EXISTS (SELECT * FROM tb_Job WHERE JobTitle = N'Kế toán trưởng')
BEGIN
    INSERT INTO tb_Job (JobTitle, CompanyID, SalaryID, PositionID, ExperienceID, LocationID, LevelID, JobCategoryID,
                       Alias, JobDescription, JobRequirements, JobBenefits, IsActive, IsNow, EndDate, CreatedDate, ViewCount)
    VALUES (N'Kế toán trưởng', @Company5, @Salary3, 
            (SELECT PositionID FROM tb_Position WHERE PositionName = N'Trưởng phòng'),
            (SELECT ExperienceID FROM tb_Experience WHERE ExperienceLevel = N'Trên 5 năm'),
            @Location2, (SELECT LevelID FROM tb_Level WHERE LevelName = N'Senior'),
            (SELECT JobCategoryID FROM tb_JobCategory WHERE CategoryName = N'Kế toán / Tài chính'),
            N'ke-toan-truong',
            N'<p>Tuyển dụng Kế toán trưởng có kinh nghiệm quản lý phòng kế toán.</p>',
            N'<p>Yêu cầu: Trên 5 năm kinh nghiệm, có chứng chỉ kế toán trưởng</p>',
            N'<p>Quyền lợi: Lương 25-30 triệu, thưởng cuối năm, bảo hiểm cao cấp</p>',
            1, 1, DATEADD(day, 20, GETDATE()), GETDATE(), 0)
END

-- Job 5: Nhân viên Kinh doanh
IF NOT EXISTS (SELECT * FROM tb_Job WHERE JobTitle = N'Nhân viên Kinh doanh')
BEGIN
    INSERT INTO tb_Job (JobTitle, CompanyID, SalaryID, PositionID, ExperienceID, LocationID, LevelID, JobCategoryID,
                       Alias, JobDescription, JobRequirements, JobBenefits, IsActive, IsNow, EndDate, CreatedDate, ViewCount)
    VALUES (N'Nhân viên Kinh doanh', @Company4, @Salary1, @Position2, @Experience1, @Location1, @Level1, @Category2,
            N'nhan-vien-kinh-doanh',
            N'<p>Tuyển dụng Nhân viên Kinh doanh năng động, có khả năng giao tiếp tốt.</p>',
            N'<p>Yêu cầu: Tốt nghiệp đại học, kỹ năng giao tiếp tốt, có kinh nghiệm bán hàng</p>',
            N'<p>Quyền lợi: Lương cơ bản 15-20 triệu + hoa hồng, thưởng theo doanh số</p>',
            1, 1, DATEADD(day, 18, GETDATE()), GETDATE(), 0)
END

-- Job 6: Lập trình viên Backend
IF NOT EXISTS (SELECT * FROM tb_Job WHERE JobTitle = N'Lập trình viên Backend')
BEGIN
    INSERT INTO tb_Job (JobTitle, CompanyID, SalaryID, PositionID, ExperienceID, LocationID, LevelID, JobCategoryID,
                       Alias, JobDescription, JobRequirements, JobBenefits, IsActive, IsNow, EndDate, CreatedDate, ViewCount)
    VALUES (N'Lập trình viên Backend', @Company1, @Salary2, @Position1, @Experience2, @Location1, @Level2, @Category1,
            N'lap-trinh-vien-backend',
            N'<p>Tuyển dụng Lập trình viên Backend có kinh nghiệm phát triển API và hệ thống.</p>',
            N'<p>Yêu cầu: Kinh nghiệm 2-5 năm, thành thạo .NET Core hoặc Node.js, hiểu biết về database</p>',
            N'<p>Quyền lợi: Lương 20-25 triệu, làm việc linh hoạt, đào tạo công nghệ mới</p>',
            1, 1, DATEADD(day, 28, GETDATE()), GETDATE(), 0)
END

-- Job 7: Nhân viên Tư vấn Du lịch
IF NOT EXISTS (SELECT * FROM tb_Job WHERE JobTitle = N'Nhân viên Tư vấn Du lịch')
BEGIN
    INSERT INTO tb_Job (JobTitle, CompanyID, SalaryID, PositionID, ExperienceID, LocationID, LevelID, JobCategoryID,
                       Alias, JobDescription, JobRequirements, JobBenefits, IsActive, IsNow, EndDate, CreatedDate, ViewCount)
    VALUES (N'Nhân viên Tư vấn Du lịch', @Company2, 
            (SELECT SalaryID FROM tb_Salary WHERE SalaryRange = N'10-15 triệu'),
            @Position2, @Experience1, @Location1, @Level1,
            (SELECT JobCategoryID FROM tb_JobCategory WHERE CategoryName = N'Du lịch'),
            N'nhan-vien-tu-van-du-lich',
            N'<p>Tuyển dụng Nhân viên Tư vấn Du lịch có đam mê với ngành du lịch.</p>',
            N'<p>Yêu cầu: Tốt nghiệp đại học, giao tiếp tốt, có kiến thức về du lịch</p>',
            N'<p>Quyền lợi: Lương 10-15 triệu, thưởng theo tour, được đi du lịch miễn phí</p>',
            1, 1, DATEADD(day, 22, GETDATE()), GETDATE(), 0)
END

-- Job 8: Chuyên viên Nhân sự
IF NOT EXISTS (SELECT * FROM tb_Job WHERE JobTitle = N'Chuyên viên Nhân sự')
BEGIN
    INSERT INTO tb_Job (JobTitle, CompanyID, SalaryID, PositionID, ExperienceID, LocationID, LevelID, JobCategoryID,
                       Alias, JobDescription, JobRequirements, JobBenefits, IsActive, IsNow, EndDate, CreatedDate, ViewCount)
    VALUES (N'Chuyên viên Nhân sự', @Company4, @Salary2, @Position2, @Experience2, @Location2, @Level2,
            (SELECT JobCategoryID FROM tb_JobCategory WHERE CategoryName = N'Nhân sự'),
            N'chuyen-vien-nhan-su',
            N'<p>Tuyển dụng Chuyên viên Nhân sự có kinh nghiệm tuyển dụng và quản lý nhân sự.</p>',
            N'<p>Yêu cầu: Kinh nghiệm 2-5 năm, kỹ năng phỏng vấn tốt, hiểu biết về luật lao động</p>',
            N'<p>Quyền lợi: Lương 20-25 triệu, môi trường làm việc chuyên nghiệp</p>',
            1, 1, DATEADD(day, 30, GETDATE()), GETDATE(), 0)
END

PRINT 'Dữ liệu mẫu đã được thêm thành công!'
PRINT 'Đã thêm: Locations, Positions, Experiences, Levels, Salaries, JobCategories, Companies, và Jobs mẫu'
GO
