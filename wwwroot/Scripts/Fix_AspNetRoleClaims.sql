-- Script đơn giản: Chỉ tạo bảng AspNetRoleClaims (bảng bị thiếu)
-- Các bảng Identity khác đã tồn tại, chỉ cần tạo bảng này thôi

USE [FindJob]
GO

-- Tạo bảng AspNetRoleClaims nếu chưa có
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
    
    PRINT 'AspNetRoleClaims table created successfully!';
END
ELSE
BEGIN
    PRINT 'AspNetRoleClaims table already exists.';
END
GO
