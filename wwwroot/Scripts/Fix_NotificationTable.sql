-- Script đơn giản: Tạo bảng tb_Notification (bảng bị thiếu)

USE [FindJob]
GO

-- Tạo bảng tb_Notification nếu chưa có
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

    -- Tạo Foreign Key với AspNetUsers (nếu bảng tồn tại)
    IF EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetUsers' AND schema_id = SCHEMA_ID('dbo'))
    BEGIN
        ALTER TABLE [dbo].[tb_Notification]
        ADD CONSTRAINT [FK_tb_Notification_AspNetUsers_UserId] 
        FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE;
    END

    CREATE INDEX [IX_tb_Notification_UserId] ON [dbo].[tb_Notification] ([UserId]);
    CREATE INDEX [IX_tb_Notification_IsRead] ON [dbo].[tb_Notification] ([IsRead]);
    
    PRINT 'tb_Notification table created successfully!';
END
ELSE
BEGIN
    PRINT 'tb_Notification table already exists.';
END
GO
