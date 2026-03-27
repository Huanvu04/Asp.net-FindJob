-- Script kiểm tra và so sánh cấu trúc bảng tb_Applicant với Model

USE [FindJob]
GO

-- Kiểm tra bảng có tồn tại không
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'tb_Applicant' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    PRINT '========================================';
    PRINT 'KIỂM TRA CẤU TRÚC BẢNG tb_Applicant';
    PRINT '========================================';
    PRINT '';
    
    -- 1. Kiểm tra các cột và kiểu dữ liệu
    PRINT '1. CẤU TRÚC CÁC CỘT:';
    PRINT '----------------------------------------';
    SELECT 
        c.name AS ColumnName,
        t.name AS DataType,
        CASE 
            WHEN t.name IN ('nvarchar', 'varchar') THEN CAST(c.max_length/2 AS VARCHAR) + ' chars'
            WHEN t.name IN ('decimal', 'numeric') THEN t.name + '(' + CAST(c.precision AS VARCHAR) + ',' + CAST(c.scale AS VARCHAR) + ')'
            ELSE CAST(c.max_length AS VARCHAR)
        END AS MaxLength,
        CASE WHEN c.is_nullable = 1 THEN 'NULL' ELSE 'NOT NULL' END AS Nullable,
        CASE WHEN c.is_identity = 1 THEN 'IDENTITY' ELSE '' END AS Identity,
        CASE WHEN dc.definition IS NOT NULL THEN dc.definition ELSE '' END AS DefaultValue
    FROM sys.columns c
    INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
    LEFT JOIN sys.default_constraints dc ON c.default_object_id = dc.object_id
    WHERE c.object_id = OBJECT_ID('dbo.tb_Applicant')
    ORDER BY c.column_id;
    
    PRINT '';
    PRINT '2. KHÁC BIỆT VỚI MODEL C#:';
    PRINT '----------------------------------------';
    
    -- Kiểm tra các trường cần có
    DECLARE @MissingColumns NVARCHAR(MAX) = '';
    
    -- Kiểm tra từng cột quan trọng
    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tb_Applicant') AND name = 'ApplicantID')
        SET @MissingColumns = @MissingColumns + 'ApplicantID (INT IDENTITY), ';
    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tb_Applicant') AND name = 'FullName')
        SET @MissingColumns = @MissingColumns + 'FullName (NVARCHAR), ';
    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tb_Applicant') AND name = 'Email')
        SET @MissingColumns = @MissingColumns + 'Email (NVARCHAR), ';
    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tb_Applicant') AND name = 'PhoneNumber')
        SET @MissingColumns = @MissingColumns + 'PhoneNumber (NVARCHAR), ';
    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tb_Applicant') AND name = 'CVFilePath')
        SET @MissingColumns = @MissingColumns + 'CVFilePath (NVARCHAR(MAX)), ';
    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tb_Applicant') AND name = 'CoverLetter')
        SET @MissingColumns = @MissingColumns + 'CoverLetter (NVARCHAR(MAX)), ';
    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tb_Applicant') AND name = 'UserId')
        SET @MissingColumns = @MissingColumns + 'UserId (NVARCHAR(450)), ';
    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tb_Applicant') AND name = 'ViewStatus')
        SET @MissingColumns = @MissingColumns + 'ViewStatus (INT), ';
    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tb_Applicant') AND name = 'FeebBack')
        SET @MissingColumns = @MissingColumns + 'FeebBack (NVARCHAR), ';
    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tb_Applicant') AND name = 'IsActive')
        SET @MissingColumns = @MissingColumns + 'IsActive (BIT), ';
    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tb_Applicant') AND name = 'CreatedBy')
        SET @MissingColumns = @MissingColumns + 'CreatedBy (NVARCHAR), ';
    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tb_Applicant') AND name = 'CreatedDate')
        SET @MissingColumns = @MissingColumns + 'CreatedDate (DATETIME), ';
    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tb_Applicant') AND name = 'ModifiedBy')
        SET @MissingColumns = @MissingColumns + 'ModifiedBy (NVARCHAR), ';
    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tb_Applicant') AND name = 'ModifiedDate')
        SET @MissingColumns = @MissingColumns + 'ModifiedDate (DATETIME), ';
    
    IF @MissingColumns = ''
        PRINT 'TẤT CẢ CÁC CỘT ĐÃ ĐÚNG!';
    ELSE
        PRINT 'THIẾU CÁC CỘT: ' + LEFT(@MissingColumns, LEN(@MissingColumns) - 2);
    
    PRINT '';
    PRINT '3. KIỂM TRA KIỂU DỮ LIỆU QUAN TRỌNG:';
    PRINT '----------------------------------------';
    
    -- Kiểm tra CVFilePath có phải NVARCHAR(MAX) không
    IF EXISTS (
        SELECT 1 FROM sys.columns c
        INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
        WHERE c.object_id = OBJECT_ID('dbo.tb_Applicant') 
        AND c.name = 'CVFilePath' 
        AND t.name = 'nvarchar' 
        AND c.max_length = -1
    )
        PRINT 'CVFilePath: OK (NVARCHAR(MAX))';
    ELSE
        PRINT 'CVFilePath: CẦN SỬA thành NVARCHAR(MAX)';
    
    -- Kiểm tra CoverLetter có phải NVARCHAR(MAX) không
    IF EXISTS (
        SELECT 1 FROM sys.columns c
        INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
        WHERE c.object_id = OBJECT_ID('dbo.tb_Applicant') 
        AND c.name = 'CoverLetter' 
        AND t.name = 'nvarchar' 
        AND c.max_length = -1
    )
        PRINT 'CoverLetter: OK (NVARCHAR(MAX))';
    ELSE
        PRINT 'CoverLetter: CẦN SỬA thành NVARCHAR(MAX)';
    
    -- Kiểm tra UserId có phải NVARCHAR(450) không
    IF EXISTS (
        SELECT 1 FROM sys.columns c
        INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
        WHERE c.object_id = OBJECT_ID('dbo.tb_Applicant') 
        AND c.name = 'UserId' 
        AND t.name = 'nvarchar' 
        AND c.max_length = 900
    )
        PRINT 'UserId: OK (NVARCHAR(450))';
    ELSE
        PRINT 'UserId: CẦN KIỂM TRA (nên là NVARCHAR(450))';
    
    PRINT '';
    PRINT '4. KIỂM TRA FOREIGN KEY:';
    PRINT '----------------------------------------';
    IF EXISTS (
        SELECT 1 FROM sys.foreign_keys fk
        WHERE fk.parent_object_id = OBJECT_ID('dbo.tb_Applicant')
        AND fk.name LIKE '%AspNetUsers%'
    )
        PRINT 'Foreign Key tới AspNetUsers: OK';
    ELSE
        PRINT 'Foreign Key tới AspNetUsers: CHƯA CÓ (nên tạo để đảm bảo tính toàn vẹn dữ liệu)';
    
    PRINT '';
    PRINT '========================================';
    PRINT 'KẾT LUẬN: Bảng có cấu trúc cơ bản đúng.';
    PRINT 'Nếu CVFilePath và CoverLetter chưa phải NVARCHAR(MAX), cần chạy script sửa lại.';
    PRINT '========================================';
END
ELSE
BEGIN
    PRINT 'Bảng tb_Applicant KHÔNG TỒN TẠI';
    PRINT 'Vui lòng chạy script: Fix_ApplicantTable.sql';
END
GO
