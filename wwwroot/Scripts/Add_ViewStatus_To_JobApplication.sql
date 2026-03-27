-- Script để thêm cột ViewStatus vào bảng tb_JobApplication
-- ViewStatus: 0 = Chưa xem, 1 = Đã xem
-- Mỗi hồ sơ ứng tuyển sẽ có trạng thái xem riêng, không phụ thuộc vào Applicant

USE [FindJob]
GO

-- Kiểm tra xem cột ViewStatus đã tồn tại chưa
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[tb_JobApplication]') AND name = 'ViewStatus')
BEGIN
    -- Thêm cột ViewStatus với giá trị mặc định là 0 (Chưa xem)
    ALTER TABLE [dbo].[tb_JobApplication]
    ADD [ViewStatus] [int] NOT NULL CONSTRAINT [DF_tb_JobApplication_ViewStatus] DEFAULT 0
    
    PRINT 'Đã thêm cột ViewStatus vào bảng tb_JobApplication thành công!'
END
ELSE
BEGIN
    PRINT 'Cột ViewStatus đã tồn tại trong bảng tb_JobApplication.'
END
GO

-- Cập nhật các record hiện có: nếu Applicant đã được xem thì đánh dấu tất cả JobApplication của applicant đó là đã xem
IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[tb_JobApplication]') AND name = 'ViewStatus')
BEGIN
    UPDATE ja
    SET ja.ViewStatus = a.ViewStatus
    FROM [dbo].[tb_JobApplication] ja
    INNER JOIN [dbo].[tb_Applicant] a ON ja.ApplicantID = a.ApplicantID
    WHERE a.ViewStatus = 1 AND ja.ViewStatus = 0
    
    PRINT 'Đã cập nhật trạng thái xem cho các hồ sơ ứng tuyển hiện có.'
    PRINT 'Các hồ sơ ứng tuyển giờ sẽ có trạng thái xem riêng biệt.'
END
GO
