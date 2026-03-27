-- Script kiểm tra cấu trúc bảng tb_Applicant

USE [FindJob]
GO

-- Kiểm tra bảng có tồn tại không
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'tb_Applicant' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    PRINT 'Bảng tb_Applicant TỒN TẠI';
    
    -- Kiểm tra cấu trúc các cột
    SELECT 
        c.name AS ColumnName,
        t.name AS DataType,
        c.max_length AS MaxLength,
        c.is_nullable AS IsNullable,
        c.is_identity AS IsIdentity
    FROM sys.columns c
    INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
    WHERE c.object_id = OBJECT_ID('dbo.tb_Applicant')
    ORDER BY c.column_id;
    
    -- Kiểm tra Foreign Key
    SELECT 
        fk.name AS ForeignKeyName,
        OBJECT_NAME(fk.parent_object_id) AS TableName,
        COL_NAME(fc.parent_object_id, fc.parent_column_id) AS ColumnName,
        OBJECT_NAME(fk.referenced_object_id) AS ReferencedTableName,
        COL_NAME(fc.referenced_object_id, fc.referenced_column_id) AS ReferencedColumnName
    FROM sys.foreign_keys fk
    INNER JOIN sys.foreign_key_columns fc ON fk.object_id = fc.constraint_object_id
    WHERE fk.parent_object_id = OBJECT_ID('dbo.tb_Applicant');
    
    -- Kiểm tra Indexes
    SELECT 
        i.name AS IndexName,
        STRING_AGG(c.name, ', ') WITHIN GROUP (ORDER BY ic.key_ordinal) AS Columns
    FROM sys.indexes i
    INNER JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
    INNER JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
    WHERE i.object_id = OBJECT_ID('dbo.tb_Applicant')
    GROUP BY i.name, i.type_desc;
    
    -- Đếm số lượng records
    DECLARE @Count INT;
    SELECT @Count = COUNT(*) FROM [dbo].[tb_Applicant];
    PRINT 'Số lượng records trong bảng: ' + CAST(@Count AS VARCHAR(10));
END
ELSE
BEGIN
    PRINT 'Bảng tb_Applicant KHÔNG TỒN TẠI';
    PRINT 'Vui lòng chạy script: Fix_ApplicantTable.sql';
END
GO
