-- Script to update Identity tables for ASP.NET Core Identity compatibility
-- Run this script on your QLJob database

USE [QLJob]
GO

-- Update AspNetRoles table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[AspNetRoles]') AND name = 'NormalizedName')
BEGIN
    ALTER TABLE [dbo].[AspNetRoles]
    ADD [NormalizedName] [nvarchar](256) NULL;
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[AspNetRoles]') AND name = 'ConcurrencyStamp')
BEGIN
    ALTER TABLE [dbo].[AspNetRoles]
    ADD [ConcurrencyStamp] [nvarchar](max) NULL;
END
GO

-- Drop old RoleNameIndex if exists (might be on Name column)
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'RoleNameIndex' AND object_id = OBJECT_ID('dbo.AspNetRoles'))
BEGIN
    DROP INDEX [RoleNameIndex] ON [dbo].[AspNetRoles];
END
GO

-- Create new index on NormalizedName
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'RoleNameIndex' AND object_id = OBJECT_ID('dbo.AspNetRoles'))
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [RoleNameIndex] ON [dbo].[AspNetRoles]
    (
        [NormalizedName] ASC
    )
    WHERE ([NormalizedName] IS NOT NULL);
END
GO

-- Update AspNetUsers table - check for missing columns
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[AspNetUsers]') AND name = 'NormalizedUserName')
BEGIN
    ALTER TABLE [dbo].[AspNetUsers]
    ADD [NormalizedUserName] [nvarchar](256) NULL;
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[AspNetUsers]') AND name = 'NormalizedEmail')
BEGIN
    ALTER TABLE [dbo].[AspNetUsers]
    ADD [NormalizedEmail] [nvarchar](256) NULL;
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[AspNetUsers]') AND name = 'ConcurrencyStamp')
BEGIN
    ALTER TABLE [dbo].[AspNetUsers]
    ADD [ConcurrencyStamp] [nvarchar](max) NULL;
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[AspNetUsers]') AND name = 'SecurityStamp')
BEGIN
    ALTER TABLE [dbo].[AspNetUsers]
    ADD [SecurityStamp] [nvarchar](max) NULL;
END
GO

-- Drop old UserNameIndex if exists (might be on UserName column)
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'UserNameIndex' AND object_id = OBJECT_ID('dbo.AspNetUsers'))
BEGIN
    DROP INDEX [UserNameIndex] ON [dbo].[AspNetUsers];
END
GO

-- Create new index on NormalizedUserName
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'UserNameIndex' AND object_id = OBJECT_ID('dbo.AspNetUsers'))
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UserNameIndex] ON [dbo].[AspNetUsers]
    (
        [NormalizedUserName] ASC
    )
    WHERE ([NormalizedUserName] IS NOT NULL);
END
GO

-- Update AspNetUserRoles if needed
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[AspNetUserRoles]') AND name = 'RoleId')
BEGIN
    -- Check if table exists and has correct structure
    IF EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetUserRoles')
    BEGIN
        -- Table might have different column names, check structure
        PRINT 'AspNetUserRoles table exists, checking structure...'
    END
END
GO

PRINT 'Identity schema update completed!'
GO
