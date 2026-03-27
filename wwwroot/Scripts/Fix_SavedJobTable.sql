-- Script đơn giản: Tạo bảng tb_SavedJob (bảng lưu việc làm)

USE [FindJob]
GO

-- Tạo bảng tb_SavedJob nếu chưa có
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'tb_SavedJob' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE [dbo].[tb_SavedJob] (
        [SavedJobID] INT IDENTITY(1,1) NOT NULL,
        [UserId] NVARCHAR(450) NOT NULL,
        [JobID] INT NOT NULL,
        [CreatedBy] NVARCHAR(255) NULL,
        [CreatedDate] DATETIME NULL,
        [ModifiedBy] NVARCHAR(255) NULL,
        [ModifiedDate] DATETIME NULL,
        CONSTRAINT [PK_tb_SavedJob] PRIMARY KEY CLUSTERED ([SavedJobID] ASC)
    );

    -- Tạo Foreign Key với AspNetUsers (nếu bảng tồn tại)
    IF EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetUsers' AND schema_id = SCHEMA_ID('dbo'))
    BEGIN
        ALTER TABLE [dbo].[tb_SavedJob]
        ADD CONSTRAINT [FK_tb_SavedJob_AspNetUsers_UserId] 
        FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE;
    END

    -- Tạo Foreign Key với tb_Job (nếu bảng tồn tại)
    IF EXISTS (SELECT * FROM sys.tables WHERE name = 'tb_Job' AND schema_id = SCHEMA_ID('dbo'))
    BEGIN
        ALTER TABLE [dbo].[tb_SavedJob]
        ADD CONSTRAINT [FK_tb_SavedJob_tb_Job_JobID] 
        FOREIGN KEY ([JobID]) REFERENCES [dbo].[tb_Job] ([JobID]) ON DELETE CASCADE;
    END

    -- Tạo unique index để tránh lưu trùng
    CREATE UNIQUE INDEX [IX_tb_SavedJob_UserId_JobID] ON [dbo].[tb_SavedJob] ([UserId], [JobID]);
    
    PRINT 'tb_SavedJob table created successfully!';
END
ELSE
BEGIN
    PRINT 'tb_SavedJob table already exists.';
END
GO
