-- Script để sửa cột JobID trong bảng tb_CompanyImage thành nullable
-- Logo công ty không cần JobID, nên cột này phải cho phép NULL
-- Chạy script này trong SQL Server Management Studio hoặc Azure Data Studio

USE [FindJob]
GO

-- Bước 1: Xóa foreign key constraint nếu có
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_tb_CompanyImage_tb_Job_JobID')
BEGIN
    ALTER TABLE [dbo].[tb_CompanyImage] DROP CONSTRAINT [FK_tb_CompanyImage_tb_Job_JobID]
    PRINT 'Đã xóa foreign key constraint FK_tb_CompanyImage_tb_Job_JobID'
END
GO

-- Bước 2: Cập nhật các record có JobID = 0 thành NULL (nếu có)
UPDATE [dbo].[tb_CompanyImage]
SET [JobID] = NULL
WHERE [JobID] = 0 OR [JobID] IS NULL
GO

-- Bước 3: Sửa cột JobID thành nullable
ALTER TABLE [dbo].[tb_CompanyImage]
ALTER COLUMN [JobID] [int] NULL
GO

PRINT 'Đã sửa cột JobID thành nullable thành công!'
PRINT 'Bây giờ bạn có thể upload logo công ty mà không cần JobID.'
GO
