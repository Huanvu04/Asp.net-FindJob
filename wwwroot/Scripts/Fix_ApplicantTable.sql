-- Script đơn giản: Tạo bảng tb_Applicant (bảng hồ sơ ứng viên)

USE [FindJob]
GO

-- Tạo bảng tb_Applicant nếu chưa có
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

    -- Tạo Foreign Key với AspNetUsers (nếu bảng tồn tại)
    IF EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetUsers' AND schema_id = SCHEMA_ID('dbo'))
    BEGIN
        ALTER TABLE [dbo].[tb_Applicant]
        ADD CONSTRAINT [FK_tb_Applicant_AspNetUsers_UserId] 
        FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE SET NULL;
    END

    CREATE INDEX [IX_tb_Applicant_UserId] ON [dbo].[tb_Applicant] ([UserId]);
    CREATE INDEX [IX_tb_Applicant_Email] ON [dbo].[tb_Applicant] ([Email]);
    
    PRINT 'tb_Applicant table created successfully!';
END
ELSE
BEGIN
    PRINT 'tb_Applicant table already exists.';
END
GO
