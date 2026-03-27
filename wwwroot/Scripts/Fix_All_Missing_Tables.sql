-- Script tổng hợp: Tạo TẤT CẢ các bảng còn thiếu
-- Chạy script này để fix hết lỗi database một lần

USE [FindJob]
GO

PRINT '========================================='
PRINT 'Bắt đầu tạo các bảng còn thiếu...'
PRINT '========================================='
GO

-- 1. Tạo bảng AspNetRoleClaims (nếu thiếu)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetRoleClaims' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE [dbo].[AspNetRoleClaims] (
        [Id] INT IDENTITY(1,1) NOT NULL,
        [RoleId] NVARCHAR(450) NOT NULL,
        [ClaimType] NVARCHAR(MAX) NULL,
        [ClaimValue] NVARCHAR(MAX) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[AspNetRoles] ([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [dbo].[AspNetRoleClaims] ([RoleId]);
    PRINT '✓ AspNetRoleClaims table created!';
END
ELSE
BEGIN
    PRINT '✓ AspNetRoleClaims table already exists.';
END
GO

-- 2. Tạo bảng tb_Notification (nếu thiếu)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'tb_Notification' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE [dbo].[tb_Notification] (
        [NotificationID] INT IDENTITY(1,1) NOT NULL,
        [UserId] NVARCHAR(450) NULL,
        [Title] NVARCHAR(500) NOT NULL,
        [Message] NVARCHAR(2000) NULL,
        [Type] NVARCHAR(200) NULL,
        [IsRead] BIT NOT NULL DEFAULT 0,
        [RelatedId] INT NULL,
        [RelatedType] NVARCHAR(50) NULL,
        [CreatedBy] NVARCHAR(255) NULL,
        [CreatedDate] DATETIME NULL,
        [ModifiedBy] NVARCHAR(255) NULL,
        [ModifiedDate] DATETIME NULL,
        CONSTRAINT [PK_tb_Notification] PRIMARY KEY CLUSTERED ([NotificationID] ASC)
    );

    IF EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetUsers' AND schema_id = SCHEMA_ID('dbo'))
    BEGIN
        ALTER TABLE [dbo].[tb_Notification]
        ADD CONSTRAINT [FK_tb_Notification_AspNetUsers_UserId] 
        FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE;
    END

    CREATE INDEX [IX_tb_Notification_UserId] ON [dbo].[tb_Notification] ([UserId]);
    CREATE INDEX [IX_tb_Notification_IsRead] ON [dbo].[tb_Notification] ([IsRead]);
    
    PRINT '✓ tb_Notification table created!';
END
ELSE
BEGIN
    PRINT '✓ tb_Notification table already exists.';
END
GO

-- 3. Tạo bảng tb_SavedJob (nếu thiếu)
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

    IF EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetUsers' AND schema_id = SCHEMA_ID('dbo'))
    BEGIN
        ALTER TABLE [dbo].[tb_SavedJob]
        ADD CONSTRAINT [FK_tb_SavedJob_AspNetUsers_UserId] 
        FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE;
    END

    IF EXISTS (SELECT * FROM sys.tables WHERE name = 'tb_Job' AND schema_id = SCHEMA_ID('dbo'))
    BEGIN
        ALTER TABLE [dbo].[tb_SavedJob]
        ADD CONSTRAINT [FK_tb_SavedJob_tb_Job_JobID] 
        FOREIGN KEY ([JobID]) REFERENCES [dbo].[tb_Job] ([JobID]) ON DELETE CASCADE;
    END

    CREATE UNIQUE INDEX [IX_tb_SavedJob_UserId_JobID] ON [dbo].[tb_SavedJob] ([UserId], [JobID]);
    
    PRINT '✓ tb_SavedJob table created!';
END
ELSE
BEGIN
    PRINT '✓ tb_SavedJob table already exists.';
END
GO

-- 4. Tạo bảng tb_Applicant (nếu thiếu)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'tb_Applicant' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE [dbo].[tb_Applicant] (
        [ApplicantID] INT IDENTITY(1,1) NOT NULL,
        [FullName] NVARCHAR(255) NULL,
        [Email] NVARCHAR(255) NULL,
        [PhoneNumber] NVARCHAR(50) NULL,
        [CVFilePath] NVARCHAR(MAX) NULL,
        [CoverLetter] NVARCHAR(MAX) NULL,
        [ViewStatus] INT NOT NULL DEFAULT 0,
        [UserId] NVARCHAR(450) NULL,
        [FeebBack] NVARCHAR(1000) NULL,
        [IsActive] BIT NOT NULL DEFAULT 1,
        [CreatedBy] NVARCHAR(255) NULL,
        [CreatedDate] DATETIME NULL,
        [ModifiedBy] NVARCHAR(255) NULL,
        [ModifiedDate] DATETIME NULL,
        CONSTRAINT [PK_tb_Applicant] PRIMARY KEY CLUSTERED ([ApplicantID] ASC)
    );

    IF EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetUsers' AND schema_id = SCHEMA_ID('dbo'))
    BEGIN
        ALTER TABLE [dbo].[tb_Applicant]
        ADD CONSTRAINT [FK_tb_Applicant_AspNetUsers_UserId] 
        FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE SET NULL;
    END

    CREATE INDEX [IX_tb_Applicant_UserId] ON [dbo].[tb_Applicant] ([UserId]);
    CREATE INDEX [IX_tb_Applicant_Email] ON [dbo].[tb_Applicant] ([Email]);
    
    PRINT '✓ tb_Applicant table created!';
END
ELSE
BEGIN
    PRINT '✓ tb_Applicant table already exists.';
END
GO

PRINT '========================================='
PRINT 'Hoàn thành! Vui lòng restart ứng dụng.'
PRINT '========================================='
GO
