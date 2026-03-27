-- Script đảm bảo cấu trúc bảng tb_Applicant đúng và đầy đủ

USE [FindJob]
GO

-- Kiểm tra và sửa các cột nếu cần
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'tb_Applicant' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    PRINT 'Đang kiểm tra và sửa cấu trúc bảng tb_Applicant...';
    PRINT '';
    
    -- 1. Đảm bảo CVFilePath là NVARCHAR(MAX)
    IF EXISTS (
        SELECT 1 FROM sys.columns c
        INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
        WHERE c.object_id = OBJECT_ID('dbo.tb_Applicant') 
        AND c.name = 'CVFilePath' 
        AND (t.name != 'nvarchar' OR c.max_length != -1)
    )
    BEGIN
        ALTER TABLE [dbo].[tb_Applicant]
        ALTER COLUMN [CVFilePath] NVARCHAR(MAX) NULL;
        PRINT 'Đã sửa CVFilePath thành NVARCHAR(MAX)';
    END
    ELSE
        PRINT 'CVFilePath: OK (NVARCHAR(MAX))';
    
    -- 2. Đảm bảo CoverLetter là NVARCHAR(MAX)
    IF EXISTS (
        SELECT 1 FROM sys.columns c
        INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
        WHERE c.object_id = OBJECT_ID('dbo.tb_Applicant') 
        AND c.name = 'CoverLetter' 
        AND (t.name != 'nvarchar' OR c.max_length != -1)
    )
    BEGIN
        ALTER TABLE [dbo].[tb_Applicant]
        ALTER COLUMN [CoverLetter] NVARCHAR(MAX) NULL;
        PRINT 'Đã sửa CoverLetter thành NVARCHAR(MAX)';
    END
    ELSE
        PRINT 'CoverLetter: OK (NVARCHAR(MAX))';
    
    -- 3. Đảm bảo UserId là NVARCHAR(450)
    IF EXISTS (
        SELECT 1 FROM sys.columns c
        INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
        WHERE c.object_id = OBJECT_ID('dbo.tb_Applicant') 
        AND c.name = 'UserId' 
        AND (t.name != 'nvarchar' OR c.max_length != 900)
    )
    BEGIN
        ALTER TABLE [dbo].[tb_Applicant]
        ALTER COLUMN [UserId] NVARCHAR(450) NULL;
        PRINT 'Đã sửa UserId thành NVARCHAR(450)';
    END
    ELSE
        PRINT 'UserId: OK (NVARCHAR(450))';
    
    -- 4. Tạo Foreign Key nếu chưa có
    IF NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys 
        WHERE parent_object_id = OBJECT_ID('dbo.tb_Applicant')
        AND name = 'FK_tb_Applicant_AspNetUsers_UserId'
    )
    BEGIN
        IF EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetUsers' AND schema_id = SCHEMA_ID('dbo'))
        BEGIN
            ALTER TABLE [dbo].[tb_Applicant]
            ADD CONSTRAINT [FK_tb_Applicant_AspNetUsers_UserId] 
            FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE SET NULL;
            PRINT 'Đã tạo Foreign Key tới AspNetUsers';
        END
        ELSE
            PRINT 'Không thể tạo Foreign Key: Bảng AspNetUsers chưa tồn tại';
    END
    ELSE
        PRINT 'Foreign Key: OK';
    
    -- 5. Tạo Indexes nếu chưa có
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.tb_Applicant') AND name = 'IX_tb_Applicant_UserId')
    BEGIN
        CREATE INDEX [IX_tb_Applicant_UserId] ON [dbo].[tb_Applicant] ([UserId]);
        PRINT 'Đã tạo Index IX_tb_Applicant_UserId';
    END
    ELSE
        PRINT 'Index IX_tb_Applicant_UserId: OK';
    
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.tb_Applicant') AND name = 'IX_tb_Applicant_Email')
    BEGIN
        CREATE INDEX [IX_tb_Applicant_Email] ON [dbo].[tb_Applicant] ([Email]);
        PRINT 'Đã tạo Index IX_tb_Applicant_Email';
    END
    ELSE
        PRINT 'Index IX_tb_Applicant_Email: OK';
    
    PRINT '';
    PRINT '========================================';
    PRINT 'Hoàn tất kiểm tra và sửa cấu trúc bảng';
    PRINT '========================================';
END
ELSE
BEGIN
    PRINT 'Bảng tb_Applicant KHÔNG TỒN TẠI';
    PRINT 'Vui lòng chạy script: Fix_ApplicantTable.sql trước';
END
GO
