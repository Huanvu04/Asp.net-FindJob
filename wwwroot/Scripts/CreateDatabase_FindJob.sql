-- =============================================
-- Script tạo database FindJob với đầy đủ schema và dữ liệu mẫu
-- Database: FindJob
-- Tạo bởi: FindJob Project
-- =============================================

USE [master]
GO

-- Tìm đường dẫn mặc định của SQL Server
DECLARE @DefaultDataPath NVARCHAR(500)
DECLARE @DefaultLogPath NVARCHAR(500)
SELECT @DefaultDataPath = CAST(SERVERPROPERTY('InstanceDefaultDataPath') AS NVARCHAR(500))
SELECT @DefaultLogPath = CAST(SERVERPROPERTY('InstanceDefaultLogPath') AS NVARCHAR(500))

-- Nếu không tìm thấy, dùng đường dẫn mặc định
IF @DefaultDataPath IS NULL OR @DefaultDataPath = ''
BEGIN
    SET @DefaultDataPath = N'C:\Program Files\Microsoft SQL Server\MSSQL15.MSSQLSERVER\MSSQL\DATA\'
END
IF @DefaultLogPath IS NULL OR @DefaultLogPath = ''
BEGIN
    SET @DefaultLogPath = N'C:\Program Files\Microsoft SQL Server\MSSQL15.MSSQLSERVER\MSSQL\DATA\'
END

-- Đảm bảo có dấu \ ở cuối
IF RIGHT(@DefaultDataPath, 1) <> '\'
    SET @DefaultDataPath = @DefaultDataPath + '\'
IF RIGHT(@DefaultLogPath, 1) <> '\'
    SET @DefaultLogPath = @DefaultLogPath + '\'

DECLARE @SQL NVARCHAR(MAX)

-- Tạo database FindJob
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'FindJob')
BEGIN
    ALTER DATABASE [FindJob] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [FindJob];
END
GO

-- Tạo database với đường dẫn động
DECLARE @DefaultDataPath2 NVARCHAR(500)
DECLARE @DefaultLogPath2 NVARCHAR(500)
SELECT @DefaultDataPath2 = CAST(SERVERPROPERTY('InstanceDefaultDataPath') AS NVARCHAR(500))
SELECT @DefaultLogPath2 = CAST(SERVERPROPERTY('InstanceDefaultLogPath') AS NVARCHAR(500))

IF @DefaultDataPath2 IS NULL OR @DefaultDataPath2 = ''
    SET @DefaultDataPath2 = N'C:\Program Files\Microsoft SQL Server\MSSQL15.MSSQLSERVER\MSSQL\DATA\'
IF @DefaultLogPath2 IS NULL OR @DefaultLogPath2 = ''
    SET @DefaultLogPath2 = N'C:\Program Files\Microsoft SQL Server\MSSQL15.MSSQLSERVER\MSSQL\DATA\'

IF RIGHT(@DefaultDataPath2, 1) <> '\'
    SET @DefaultDataPath2 = @DefaultDataPath2 + '\'
IF RIGHT(@DefaultLogPath2, 1) <> '\'
    SET @DefaultLogPath2 = @DefaultLogPath2 + '\'

SET @SQL = N'CREATE DATABASE [FindJob]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N''FindJob'', FILENAME = N''' + @DefaultDataPath2 + N'FindJob.mdf'' , SIZE = 5120KB , MAXSIZE = UNLIMITED, FILEGROWTH = 1024KB )
 LOG ON 
( NAME = N''FindJob_log'', FILENAME = N''' + @DefaultLogPath2 + N'FindJob_log.ldf'' , SIZE = 2048KB , MAXSIZE = 2048GB , FILEGROWTH = 10%)'

EXEC sp_executesql @SQL
GO

USE [FindJob]
GO

-- Xóa tất cả tables nếu đã tồn tại (để tránh conflicts)
IF OBJECT_ID('dbo.tb_JobApplication', 'U') IS NOT NULL DROP TABLE dbo.tb_JobApplication
IF OBJECT_ID('dbo.tb_JobSkill', 'U') IS NOT NULL DROP TABLE dbo.tb_JobSkill
IF OBJECT_ID('dbo.tb_CompanyImage', 'U') IS NOT NULL DROP TABLE dbo.tb_CompanyImage
IF OBJECT_ID('dbo.tb_Applicant', 'U') IS NOT NULL DROP TABLE dbo.tb_Applicant
IF OBJECT_ID('dbo.tb_Job', 'U') IS NOT NULL DROP TABLE dbo.tb_Job
IF OBJECT_ID('dbo.tb_Category', 'U') IS NOT NULL DROP TABLE dbo.tb_Category
IF OBJECT_ID('dbo.EmployerVerifications', 'U') IS NOT NULL DROP TABLE dbo.EmployerVerifications
IF OBJECT_ID('dbo.tb_Company', 'U') IS NOT NULL DROP TABLE dbo.tb_Company
IF OBJECT_ID('dbo.tb_JobCategory', 'U') IS NOT NULL DROP TABLE dbo.tb_JobCategory
IF OBJECT_ID('dbo.tb_Salary', 'U') IS NOT NULL DROP TABLE dbo.tb_Salary
IF OBJECT_ID('dbo.tb_Level', 'U') IS NOT NULL DROP TABLE dbo.tb_Level
IF OBJECT_ID('dbo.tb_Experience', 'U') IS NOT NULL DROP TABLE dbo.tb_Experience
IF OBJECT_ID('dbo.tb_Position', 'U') IS NOT NULL DROP TABLE dbo.tb_Position
IF OBJECT_ID('dbo.tb_Location', 'U') IS NOT NULL DROP TABLE dbo.tb_Location
IF OBJECT_ID('dbo.AspNetUserTokens', 'U') IS NOT NULL DROP TABLE dbo.AspNetUserTokens
IF OBJECT_ID('dbo.AspNetUserLogins', 'U') IS NOT NULL DROP TABLE dbo.AspNetUserLogins
IF OBJECT_ID('dbo.AspNetUserClaims', 'U') IS NOT NULL DROP TABLE dbo.AspNetUserClaims
IF OBJECT_ID('dbo.AspNetUserRoles', 'U') IS NOT NULL DROP TABLE dbo.AspNetUserRoles
IF OBJECT_ID('dbo.AspNetUsers', 'U') IS NOT NULL DROP TABLE dbo.AspNetUsers
IF OBJECT_ID('dbo.AspNetRoles', 'U') IS NOT NULL DROP TABLE dbo.AspNetRoles
GO

-- =============================================
-- TẠO TABLES CHO ASP.NET CORE IDENTITY
-- =============================================

-- AspNetRoles
CREATE TABLE [dbo].[AspNetRoles](
    [Id] [nvarchar](450) NOT NULL,
    [Name] [nvarchar](256) NULL,
    [NormalizedName] [nvarchar](256) NULL,
    [ConcurrencyStamp] [nvarchar](max) NULL,
 CONSTRAINT [PK_AspNetRoles] PRIMARY KEY CLUSTERED ([Id] ASC)
)
GO

CREATE UNIQUE NONCLUSTERED INDEX [RoleNameIndex] ON [dbo].[AspNetRoles]
(
    [NormalizedName] ASC
)
WHERE ([NormalizedName] IS NOT NULL)
GO

-- AspNetUsers
CREATE TABLE [dbo].[AspNetUsers](
    [Id] [nvarchar](450) NOT NULL,
    [UserName] [nvarchar](256) NULL,
    [NormalizedUserName] [nvarchar](256) NULL,
    [Email] [nvarchar](256) NULL,
    [NormalizedEmail] [nvarchar](256) NULL,
    [EmailConfirmed] [bit] NOT NULL,
    [PasswordHash] [nvarchar](max) NULL,
    [SecurityStamp] [nvarchar](max) NULL,
    [ConcurrencyStamp] [nvarchar](max) NULL,
    [PhoneNumber] [nvarchar](max) NULL,
    [PhoneNumberConfirmed] [bit] NOT NULL,
    [TwoFactorEnabled] [bit] NOT NULL,
    [LockoutEnd] [datetimeoffset](7) NULL,
    [LockoutEnabled] [bit] NOT NULL,
    [AccessFailedCount] [int] NOT NULL,
    [FullName] [nvarchar](max) NULL,
    [Phone] [nvarchar](max) NULL,
    [IsVerified] [bit] NOT NULL,
    [CreatedDate] [datetime] NULL,
 CONSTRAINT [PK_AspNetUsers] PRIMARY KEY CLUSTERED ([Id] ASC)
)
GO

CREATE UNIQUE NONCLUSTERED INDEX [UserNameIndex] ON [dbo].[AspNetUsers]
(
    [NormalizedUserName] ASC
)
WHERE ([NormalizedUserName] IS NOT NULL)
GO

CREATE INDEX [EmailIndex] ON [dbo].[AspNetUsers]([NormalizedEmail])
GO

-- AspNetUserRoles
CREATE TABLE [dbo].[AspNetUserRoles](
    [UserId] [nvarchar](450) NOT NULL,
    [RoleId] [nvarchar](450) NOT NULL,
 CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY CLUSTERED ([UserId] ASC, [RoleId] ASC)
)
GO

ALTER TABLE [dbo].[AspNetUserRoles] WITH CHECK ADD CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] 
    FOREIGN KEY([RoleId]) REFERENCES [dbo].[AspNetRoles] ([Id]) ON DELETE NO ACTION
GO

ALTER TABLE [dbo].[AspNetUserRoles] CHECK CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId]
GO

ALTER TABLE [dbo].[AspNetUserRoles] WITH CHECK ADD CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] 
    FOREIGN KEY([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE NO ACTION
GO

ALTER TABLE [dbo].[AspNetUserRoles] CHECK CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId]
GO

-- AspNetUserClaims
CREATE TABLE [dbo].[AspNetUserClaims](
    [Id] [int] IDENTITY(1,1) NOT NULL,
    [UserId] [nvarchar](450) NOT NULL,
    [ClaimType] [nvarchar](max) NULL,
    [ClaimValue] [nvarchar](max) NULL,
 CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY CLUSTERED ([Id] ASC)
)
GO

ALTER TABLE [dbo].[AspNetUserClaims] WITH CHECK ADD CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] 
    FOREIGN KEY([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE NO ACTION
GO

ALTER TABLE [dbo].[AspNetUserClaims] CHECK CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId]
GO

CREATE INDEX [IX_AspNetUserClaims_UserId] ON [dbo].[AspNetUserClaims]([UserId])
GO

-- AspNetUserLogins
CREATE TABLE [dbo].[AspNetUserLogins](
    [LoginProvider] [nvarchar](450) NOT NULL,
    [ProviderKey] [nvarchar](450) NOT NULL,
    [ProviderDisplayName] [nvarchar](max) NULL,
    [UserId] [nvarchar](450) NOT NULL,
 CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY CLUSTERED ([LoginProvider] ASC, [ProviderKey] ASC)
)
GO

ALTER TABLE [dbo].[AspNetUserLogins] WITH CHECK ADD CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] 
    FOREIGN KEY([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE NO ACTION
GO

ALTER TABLE [dbo].[AspNetUserLogins] CHECK CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId]
GO

CREATE INDEX [IX_AspNetUserLogins_UserId] ON [dbo].[AspNetUserLogins]([UserId])
GO

-- AspNetUserTokens
CREATE TABLE [dbo].[AspNetUserTokens](
    [UserId] [nvarchar](450) NOT NULL,
    [LoginProvider] [nvarchar](128) NOT NULL,
    [Name] [nvarchar](128) NOT NULL,
    [Value] [nvarchar](max) NULL,
 CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY CLUSTERED ([UserId] ASC, [LoginProvider] ASC, [Name] ASC)
)
GO

ALTER TABLE [dbo].[AspNetUserTokens] WITH CHECK ADD CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] 
    FOREIGN KEY([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE NO ACTION
GO

ALTER TABLE [dbo].[AspNetUserTokens] CHECK CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId]
GO

-- =============================================
-- TẠO TABLES CHO ỨNG DỤNG
-- =============================================

-- tb_Location
CREATE TABLE [dbo].[tb_Location](
    [LocationID] [int] IDENTITY(1,1) NOT NULL,
    [LocationName] [nvarchar](255) NOT NULL,
    [IsActive] [bit] NOT NULL,
 CONSTRAINT [PK_tb_Location] PRIMARY KEY CLUSTERED ([LocationID] ASC)
)
GO

-- tb_Position
CREATE TABLE [dbo].[tb_Position](
    [PositionID] [int] IDENTITY(1,1) NOT NULL,
    [PositionName] [nvarchar](255) NULL,
    [IsActive] [bit] NOT NULL,
 CONSTRAINT [PK_tb_Position] PRIMARY KEY CLUSTERED ([PositionID] ASC)
)
GO

-- tb_Experience
CREATE TABLE [dbo].[tb_Experience](
    [ExperienceID] [int] IDENTITY(1,1) NOT NULL,
    [ExperienceLevel] [nvarchar](255) NULL,
 CONSTRAINT [PK_tb_Experience] PRIMARY KEY CLUSTERED ([ExperienceID] ASC)
)
GO

-- tb_Level
CREATE TABLE [dbo].[tb_Level](
    [LevelID] [int] IDENTITY(1,1) NOT NULL,
    [LevelName] [nvarchar](255) NULL,
 CONSTRAINT [PK_tb_Level] PRIMARY KEY CLUSTERED ([LevelID] ASC)
)
GO

-- tb_Salary
CREATE TABLE [dbo].[tb_Salary](
    [SalaryID] [int] IDENTITY(1,1) NOT NULL,
    [SalaryRange] [nvarchar](50) NULL,
    [SalaryMin] [int] NOT NULL,
    [SalaryMax] [int] NOT NULL,
 CONSTRAINT [PK_tb_Salary] PRIMARY KEY CLUSTERED ([SalaryID] ASC)
)
GO

-- tb_JobCategory
CREATE TABLE [dbo].[tb_JobCategory](
    [JobCategoryID] [int] IDENTITY(1,1) NOT NULL,
    [CategoryName] [nvarchar](255) NOT NULL,
    [Alias] [nvarchar](255) NULL,
    [Icon] [nvarchar](255) NULL,
    [IsActive] [bit] NOT NULL,
    [CreatedBy] [nvarchar](max) NULL,
    [CreatedDate] [datetime] NULL,
    [ModifiedDate] [datetime] NULL,
    [ModifiedBy] [nvarchar](max) NULL,
 CONSTRAINT [PK_tb_JobCategory] PRIMARY KEY CLUSTERED ([JobCategoryID] ASC)
)
GO

-- tb_Company
CREATE TABLE [dbo].[tb_Company](
    [CompanyID] [int] IDENTITY(1,1) NOT NULL,
    [CompanyName] [nvarchar](255) NULL,
    [CompanyDescription] [nvarchar](max) NULL,
    [CompanyEmail] [nvarchar](max) NULL,
    [CompanyAddress] [nvarchar](max) NULL,
    [Alias] [nvarchar](max) NULL,
    [IsActive] [bit] NOT NULL,
    [CreatedBy] [nvarchar](max) NULL,
    [CreatedDate] [datetime] NULL,
    [ModifiedDate] [datetime] NULL,
    [ModifiedBy] [nvarchar](max) NULL,
 CONSTRAINT [PK_tb_Company] PRIMARY KEY CLUSTERED ([CompanyID] ASC)
)
GO

-- EmployerVerifications
CREATE TABLE [dbo].[EmployerVerifications](
    [Id] [int] IDENTITY(1,1) NOT NULL,
    [CompanyName] [nvarchar](max) NOT NULL,
    [PhoneNumber] [nvarchar](max) NOT NULL,
    [Email] [nvarchar](max) NOT NULL,
    [BusinessLicenseNumber] [nvarchar](max) NOT NULL,
    [VerificationDocumentPath] [nvarchar](max) NULL,
    [AccountId] [nvarchar](450) NULL,
    [IsVerified] [bit] NOT NULL,
    [CreatedDate] [datetime] NOT NULL,
 CONSTRAINT [PK_EmployerVerifications] PRIMARY KEY CLUSTERED ([Id] ASC)
)
GO

CREATE INDEX [IX_EmployerVerifications_AccountId] ON [dbo].[EmployerVerifications]([AccountId])
GO

ALTER TABLE [dbo].[EmployerVerifications] WITH CHECK ADD CONSTRAINT [FK_EmployerVerifications_AspNetUsers_AccountId] 
    FOREIGN KEY([AccountId]) REFERENCES [dbo].[AspNetUsers] ([Id])
GO

ALTER TABLE [dbo].[EmployerVerifications] CHECK CONSTRAINT [FK_EmployerVerifications_AspNetUsers_AccountId]
GO

-- tb_Job
CREATE TABLE [dbo].[tb_Job](
    [JobID] [int] IDENTITY(1,1) NOT NULL,
    [JobTitle] [nvarchar](255) NOT NULL,
    [CompanyID] [int] NULL,
    [SalaryID] [int] NULL,
    [PositionID] [int] NULL,
    [ExperienceID] [int] NULL,
    [LocationID] [int] NULL,
    [IndustryID] [int] NULL,
    [LevelID] [int] NULL,
    [JobCategoryID] [int] NULL,
    [ViewCount] [int] NOT NULL,
    [EmployerVerificationId] [int] NULL,
    [Alias] [nvarchar](max) NULL,
    [JobDescription] [nvarchar](max) NULL,
    [JobBenefits] [nvarchar](max) NULL,
    [JobRequirements] [nvarchar](max) NULL,
    [IsActive] [bit] NOT NULL,
    [IsNow] [bit] NOT NULL,
    [UserId] [nvarchar](max) NULL,
    [EndDate] [datetime] NOT NULL,
    [Category_Id] [int] NULL,
    [CreatedBy] [nvarchar](max) NULL,
    [CreatedDate] [datetime] NULL,
    [ModifiedDate] [datetime] NULL,
    [ModifiedBy] [nvarchar](max) NULL,
 CONSTRAINT [PK_tb_Job] PRIMARY KEY CLUSTERED ([JobID] ASC)
)
GO

CREATE INDEX [IX_tb_Job_CompanyID] ON [dbo].[tb_Job]([CompanyID])
GO
CREATE INDEX [IX_tb_Job_LocationID] ON [dbo].[tb_Job]([LocationID])
GO
CREATE INDEX [IX_tb_Job_PositionID] ON [dbo].[tb_Job]([PositionID])
GO
CREATE INDEX [IX_tb_Job_SalaryID] ON [dbo].[tb_Job]([SalaryID])
GO
CREATE INDEX [IX_tb_Job_ExperienceID] ON [dbo].[tb_Job]([ExperienceID])
GO
CREATE INDEX [IX_tb_Job_LevelID] ON [dbo].[tb_Job]([LevelID])
GO
CREATE INDEX [IX_tb_Job_JobCategoryID] ON [dbo].[tb_Job]([JobCategoryID])
GO
CREATE INDEX [IX_tb_Job_EmployerVerificationId] ON [dbo].[tb_Job]([EmployerVerificationId])
GO

ALTER TABLE [dbo].[tb_Job] WITH CHECK ADD CONSTRAINT [FK_tb_Job_tb_Company_CompanyID] 
    FOREIGN KEY([CompanyID]) REFERENCES [dbo].[tb_Company] ([CompanyID])
GO
ALTER TABLE [dbo].[tb_Job] CHECK CONSTRAINT [FK_tb_Job_tb_Company_CompanyID]
GO

ALTER TABLE [dbo].[tb_Job] WITH CHECK ADD CONSTRAINT [FK_tb_Job_tb_Location_LocationID] 
    FOREIGN KEY([LocationID]) REFERENCES [dbo].[tb_Location] ([LocationID])
GO
ALTER TABLE [dbo].[tb_Job] CHECK CONSTRAINT [FK_tb_Job_tb_Location_LocationID]
GO

ALTER TABLE [dbo].[tb_Job] WITH CHECK ADD CONSTRAINT [FK_tb_Job_tb_Position_PositionID] 
    FOREIGN KEY([PositionID]) REFERENCES [dbo].[tb_Position] ([PositionID])
GO
ALTER TABLE [dbo].[tb_Job] CHECK CONSTRAINT [FK_tb_Job_tb_Position_PositionID]
GO

ALTER TABLE [dbo].[tb_Job] WITH CHECK ADD CONSTRAINT [FK_tb_Job_tb_Salary_SalaryID] 
    FOREIGN KEY([SalaryID]) REFERENCES [dbo].[tb_Salary] ([SalaryID])
GO
ALTER TABLE [dbo].[tb_Job] CHECK CONSTRAINT [FK_tb_Job_tb_Salary_SalaryID]
GO

ALTER TABLE [dbo].[tb_Job] WITH CHECK ADD CONSTRAINT [FK_tb_Job_tb_Experience_ExperienceID] 
    FOREIGN KEY([ExperienceID]) REFERENCES [dbo].[tb_Experience] ([ExperienceID])
GO
ALTER TABLE [dbo].[tb_Job] CHECK CONSTRAINT [FK_tb_Job_tb_Experience_ExperienceID]
GO

ALTER TABLE [dbo].[tb_Job] WITH CHECK ADD CONSTRAINT [FK_tb_Job_tb_Level_LevelID] 
    FOREIGN KEY([LevelID]) REFERENCES [dbo].[tb_Level] ([LevelID])
GO
ALTER TABLE [dbo].[tb_Job] CHECK CONSTRAINT [FK_tb_Job_tb_Level_LevelID]
GO

ALTER TABLE [dbo].[tb_Job] WITH CHECK ADD CONSTRAINT [FK_tb_Job_tb_JobCategory_JobCategoryID] 
    FOREIGN KEY([JobCategoryID]) REFERENCES [dbo].[tb_JobCategory] ([JobCategoryID])
GO
ALTER TABLE [dbo].[tb_Job] CHECK CONSTRAINT [FK_tb_Job_tb_JobCategory_JobCategoryID]
GO

ALTER TABLE [dbo].[tb_Job] WITH CHECK ADD CONSTRAINT [FK_tb_Job_EmployerVerifications_EmployerVerificationId] 
    FOREIGN KEY([EmployerVerificationId]) REFERENCES [dbo].[EmployerVerifications] ([Id])
GO
ALTER TABLE [dbo].[tb_Job] CHECK CONSTRAINT [FK_tb_Job_EmployerVerifications_EmployerVerificationId]
GO

-- tb_JobSkill
CREATE TABLE [dbo].[tb_JobSkill](
    [JobSkillID] [int] IDENTITY(1,1) NOT NULL,
    [JobID] [int] NOT NULL,
    [JobSkillName] [nvarchar](max) NULL,
 CONSTRAINT [PK_tb_JobSkill] PRIMARY KEY CLUSTERED ([JobSkillID] ASC)
)
GO

CREATE INDEX [IX_tb_JobSkill_JobID] ON [dbo].[tb_JobSkill]([JobID])
GO

ALTER TABLE [dbo].[tb_JobSkill] WITH CHECK ADD CONSTRAINT [FK_tb_JobSkill_tb_Job_JobID] 
    FOREIGN KEY([JobID]) REFERENCES [dbo].[tb_Job] ([JobID]) ON DELETE NO ACTION
GO
ALTER TABLE [dbo].[tb_JobSkill] CHECK CONSTRAINT [FK_tb_JobSkill_tb_Job_JobID]
GO

-- tb_CompanyImage
CREATE TABLE [dbo].[tb_CompanyImage](
    [CompanyImageID] [int] IDENTITY(1,1) NOT NULL,
    [CompanyID] [int] NOT NULL,
    [JobID] [int] NOT NULL,
    [ImageURL] [nvarchar](255) NULL,
    [IsDefault] [bit] NOT NULL,
    [CreatedBy] [nvarchar](max) NULL,
    [CreatedDate] [datetime] NULL,
    [ModifiedDate] [datetime] NULL,
    [ModifiedBy] [nvarchar](max) NULL,
 CONSTRAINT [PK_tb_CompanyImage] PRIMARY KEY CLUSTERED ([CompanyImageID] ASC)
)
GO

CREATE INDEX [IX_tb_CompanyImage_CompanyID] ON [dbo].[tb_CompanyImage]([CompanyID])
GO
CREATE INDEX [IX_tb_CompanyImage_JobID] ON [dbo].[tb_CompanyImage]([JobID])
GO

ALTER TABLE [dbo].[tb_CompanyImage] WITH CHECK ADD CONSTRAINT [FK_tb_CompanyImage_tb_Company_CompanyID] 
    FOREIGN KEY([CompanyID]) REFERENCES [dbo].[tb_Company] ([CompanyID]) ON DELETE NO ACTION
GO
ALTER TABLE [dbo].[tb_CompanyImage] CHECK CONSTRAINT [FK_tb_CompanyImage_tb_Company_CompanyID]
GO

ALTER TABLE [dbo].[tb_CompanyImage] WITH CHECK ADD CONSTRAINT [FK_tb_CompanyImage_tb_Job_JobID] 
    FOREIGN KEY([JobID]) REFERENCES [dbo].[tb_Job] ([JobID]) ON DELETE NO ACTION
GO
ALTER TABLE [dbo].[tb_CompanyImage] CHECK CONSTRAINT [FK_tb_CompanyImage_tb_Job_JobID]
GO

-- tb_Applicant
CREATE TABLE [dbo].[tb_Applicant](
    [ApplicantID] [int] IDENTITY(1,1) NOT NULL,
    [FullName] [nvarchar](255) NULL,
    [Email] [nvarchar](255) NULL,
    [PhoneNumber] [nvarchar](50) NULL,
    [CVFilePath] [nvarchar](max) NULL,
    [CoverLetter] [nvarchar](max) NULL,
    [ViewStatus] [int] NOT NULL,
    [UserId] [nvarchar](450) NULL,
    [FeebBack] [nvarchar](1000) NULL,
    [IsActive] [bit] NOT NULL,
    [CreatedBy] [nvarchar](max) NULL,
    [CreatedDate] [datetime] NULL,
    [ModifiedDate] [datetime] NULL,
    [ModifiedBy] [nvarchar](max) NULL,
 CONSTRAINT [PK_tb_Applicant] PRIMARY KEY CLUSTERED ([ApplicantID] ASC)
)
GO

CREATE INDEX [IX_tb_Applicant_UserId] ON [dbo].[tb_Applicant]([UserId])
GO

ALTER TABLE [dbo].[tb_Applicant] WITH CHECK ADD CONSTRAINT [FK_tb_Applicant_AspNetUsers_UserId] 
    FOREIGN KEY([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[tb_Applicant] CHECK CONSTRAINT [FK_tb_Applicant_AspNetUsers_UserId]
GO

-- tb_JobApplication
CREATE TABLE [dbo].[tb_JobApplication](
    [JobApplicationID] [int] IDENTITY(1,1) NOT NULL,
    [JobID] [int] NOT NULL,
    [ApplicantID] [int] NOT NULL,
    [CoverLetter] [nvarchar](max) NULL,
    [Note] [nvarchar](max) NULL,
    [CreatedBy] [nvarchar](max) NULL,
    [CreatedDate] [datetime] NULL,
    [ModifiedDate] [datetime] NULL,
    [ModifiedBy] [nvarchar](max) NULL,
 CONSTRAINT [PK_tb_JobApplication] PRIMARY KEY CLUSTERED ([JobApplicationID] ASC)
)
GO

CREATE INDEX [IX_tb_JobApplication_JobID] ON [dbo].[tb_JobApplication]([JobID])
GO
CREATE INDEX [IX_tb_JobApplication_ApplicantID] ON [dbo].[tb_JobApplication]([ApplicantID])
GO

ALTER TABLE [dbo].[tb_JobApplication] WITH CHECK ADD CONSTRAINT [FK_tb_JobApplication_tb_Job_JobID] 
    FOREIGN KEY([JobID]) REFERENCES [dbo].[tb_Job] ([JobID]) ON DELETE NO ACTION
GO
ALTER TABLE [dbo].[tb_JobApplication] CHECK CONSTRAINT [FK_tb_JobApplication_tb_Job_JobID]
GO

ALTER TABLE [dbo].[tb_JobApplication] WITH CHECK ADD CONSTRAINT [FK_tb_JobApplication_tb_Applicant_ApplicantID] 
    FOREIGN KEY([ApplicantID]) REFERENCES [dbo].[tb_Applicant] ([ApplicantID]) ON DELETE NO ACTION
GO
ALTER TABLE [dbo].[tb_JobApplication] CHECK CONSTRAINT [FK_tb_JobApplication_tb_Applicant_ApplicantID]
GO

-- tb_Category (nếu cần)
CREATE TABLE [dbo].[tb_Category](
    [Id] [int] IDENTITY(1,1) NOT NULL,
    [Title] [nvarchar](150) NOT NULL,
    [CategoryType] [int] NOT NULL,
    [Alias] [nvarchar](max) NULL,
    [Description] [nvarchar](250) NULL,
    [Position] [int] NOT NULL,
    [SeoTitle] [nvarchar](max) NULL,
    [SeoDescription] [nvarchar](max) NULL,
    [SeoKeywords] [nvarchar](max) NULL,
    [IsActive] [bit] NOT NULL,
    [CreatedBy] [nvarchar](max) NULL,
    [CreatedDate] [datetime] NULL,
    [ModifiedDate] [datetime] NULL,
    [ModifiedBy] [nvarchar](max) NULL,
 CONSTRAINT [PK_tb_Category] PRIMARY KEY CLUSTERED ([Id] ASC)
)
GO

ALTER TABLE [dbo].[tb_Job] WITH CHECK ADD CONSTRAINT [FK_tb_Job_tb_Category_Category_Id] 
    FOREIGN KEY([Category_Id]) REFERENCES [dbo].[tb_Category] ([Id])
GO
ALTER TABLE [dbo].[tb_Job] CHECK CONSTRAINT [FK_tb_Job_tb_Category_Category_Id]
GO

CREATE INDEX [IX_tb_Job_Category_Id] ON [dbo].[tb_Job]([Category_Id])
GO

-- =============================================
-- SEED DATA - THÊM DỮ LIỆU MẪU
-- =============================================

-- Seed Locations
INSERT INTO tb_Location (LocationName, IsActive) VALUES
(N'Hồ Chí Minh', 1),
(N'Hà Nội', 1),
(N'Đà Nẵng', 1),
(N'Cần Thơ', 1),
(N'Hải Phòng', 1),
(N'An Giang', 1),
(N'Bà Rịa - Vũng Tàu', 1),
(N'Bắc Giang', 1),
(N'Bắc Ninh', 1),
(N'Bến Tre', 1)
GO

-- Seed Positions
INSERT INTO tb_Position (PositionName, IsActive) VALUES
(N'Nhân viên', 1),
(N'Chuyên viên', 1),
(N'Trưởng phòng', 1),
(N'Lập trình viên', 1),
(N'Quản lý', 1),
(N'Giám đốc', 1)
GO

-- Seed Experience
INSERT INTO tb_Experience (ExperienceLevel) VALUES
(N'Không yêu cầu'),
(N'Dưới 1 năm'),
(N'1-2 năm'),
(N'2-5 năm'),
(N'5-10 năm'),
(N'Trên 10 năm')
GO

-- Seed Level
INSERT INTO tb_Level (LevelName) VALUES
(N'Fresher'),
(N'Junior'),
(N'Middle'),
(N'Senior'),
(N'Lead'),
(N'Manager')
GO

-- Seed Salary
INSERT INTO tb_Salary (SalaryRange, SalaryMin, SalaryMax) VALUES
(N'Dưới 5 triệu', 3000000, 5000000),
(N'5-10 triệu', 5000000, 10000000),
(N'10-15 triệu', 10000000, 15000000),
(N'15-20 triệu', 15000000, 20000000),
(N'20-25 triệu', 20000000, 25000000),
(N'25-30 triệu', 25000000, 30000000),
(N'30-40 triệu', 30000000, 40000000),
(N'Trên 40 triệu', 40000000, 100000000)
GO

-- Seed JobCategory
INSERT INTO tb_JobCategory (CategoryName, Alias, Icon, IsActive, CreatedDate) VALUES
(N'Công nghệ thông tin', N'cong-nghe-thong-tin', N'fas fa-laptop-code', 1, GETDATE()),
(N'Kinh doanh / Bán hàng', N'kinh-doanh-ban-hang', N'fas fa-chart-line', 1, GETDATE()),
(N'Marketing / Truyền thông', N'marketing-truyen-thong', N'fas fa-bullhorn', 1, GETDATE()),
(N'Kế toán / Tài chính', N'ke-toan-tai-chinh', N'fas fa-calculator', 1, GETDATE()),
(N'Nhân sự', N'nhan-su', N'fas fa-users', 1, GETDATE()),
(N'Du lịch', N'du-lich', N'fas fa-plane', 1, GETDATE()),
(N'Giáo dục / Đào tạo', N'giao-duc-dao-tao', N'fas fa-graduation-cap', 1, GETDATE()),
(N'Y tế / Sức khỏe', N'y-te-suc-khoe', N'fas fa-heartbeat', 1, GETDATE()),
(N'Xây dựng', N'xay-dung', N'fas fa-hard-hat', 1, GETDATE()),
(N'Bất động sản', N'bat-dong-san', N'fas fa-building', 1, GETDATE())
GO

-- Seed Companies
INSERT INTO tb_Company (CompanyName, CompanyDescription, CompanyEmail, CompanyAddress, Alias, IsActive, CreatedDate) VALUES
(N'FPT Software', N'Công ty phần mềm hàng đầu Việt Nam với hơn 20,000 nhân viên', N'hr@fptsoftware.com', N'17 Duy Tân, Cầu Giấy, Hà Nội', N'fpt-software', 1, GETDATE()),
(N'PTravel', N'Công ty du lịch và lữ hành chuyên nghiệp', N'info@ptravel.com', N'123 Nguyễn Huệ, Q1, TP.HCM', N'ptravel', 1, GETDATE()),
(N'Viettel Solutions', N'Giải pháp công nghệ thông tin và viễn thông', N'career@viettel.vn', N'1 Giang Văn Minh, Ba Đình, Hà Nội', N'viettel-solutions', 1, GETDATE()),
(N'VinGroup', N'Tập đoàn đa ngành hàng đầu Việt Nam', N'hr@vingroup.net', N'7 Đại lộ Thăng Long, Hà Nội', N'vingroup', 1, GETDATE()),
(N'Techcombank', N'Ngân hàng thương mại hàng đầu', N'hr@techcombank.com', N'191 Bà Triệu, Hà Nội', N'techcombank', 1, GETDATE()),
(N'Vietcombank', N'Ngân hàng Ngoại thương Việt Nam', N'hr@vietcombank.com.vn', N'198 Trần Quang Khải, Hà Nội', N'vietcombank', 1, GETDATE()),
(N'VNG Corporation', N'Công ty công nghệ hàng đầu Việt Nam', N'careers@vng.com.vn', N'182 Lê Đại Hành, Q11, TP.HCM', N'vng-corporation', 1, GETDATE()),
(N'Grab Vietnam', N'Ứng dụng công nghệ đa dịch vụ', N'jobs@grab.com', N'18 Phạm Hùng, Nam Từ Liêm, Hà Nội', N'grab-vietnam', 1, GETDATE())
GO

-- Seed Roles
DECLARE @AdminRoleId NVARCHAR(450) = NEWID()
DECLARE @EmployerRoleId NVARCHAR(450) = NEWID()
DECLARE @CandidateRoleId NVARCHAR(450) = NEWID()

INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp) VALUES
(@AdminRoleId, N'Admin', N'ADMIN', NEWID()),
(@EmployerRoleId, N'Employer', N'EMPLOYER', NEWID()),
(@CandidateRoleId, N'Candidate', N'CANDIDATE', NEWID())
GO

-- Seed Jobs với dữ liệu mẫu
DECLARE @Company1 INT, @Company2 INT, @Company3 INT, @Company4 INT, @Company5 INT, @Company6 INT, @Company7 INT, @Company8 INT
DECLARE @Location1 INT, @Location2 INT, @Location3 INT
DECLARE @Salary1 INT, @Salary2 INT, @Salary3 INT, @Salary4 INT
DECLARE @Position1 INT, @Position2 INT, @Position3 INT
DECLARE @Experience1 INT, @Experience2 INT, @Experience3 INT
DECLARE @Level1 INT, @Level2 INT, @Level3 INT
DECLARE @Category1 INT, @Category2 INT, @Category3 INT, @Category4 INT, @Category5 INT, @Category6 INT

-- Lấy IDs
SELECT @Company1 = CompanyID FROM tb_Company WHERE CompanyName = N'FPT Software'
SELECT @Company2 = CompanyID FROM tb_Company WHERE CompanyName = N'PTravel'
SELECT @Company3 = CompanyID FROM tb_Company WHERE CompanyName = N'Viettel Solutions'
SELECT @Company4 = CompanyID FROM tb_Company WHERE CompanyName = N'VinGroup'
SELECT @Company5 = CompanyID FROM tb_Company WHERE CompanyName = N'Techcombank'
SELECT @Company6 = CompanyID FROM tb_Company WHERE CompanyName = N'Vietcombank'
SELECT @Company7 = CompanyID FROM tb_Company WHERE CompanyName = N'VNG Corporation'
SELECT @Company8 = CompanyID FROM tb_Company WHERE CompanyName = N'Grab Vietnam'

SELECT @Location1 = LocationID FROM tb_Location WHERE LocationName = N'Hồ Chí Minh'
SELECT @Location2 = LocationID FROM tb_Location WHERE LocationName = N'Hà Nội'
SELECT @Location3 = LocationID FROM tb_Location WHERE LocationName = N'Đà Nẵng'

SELECT @Salary1 = SalaryID FROM tb_Salary WHERE SalaryRange = N'15-20 triệu'
SELECT @Salary2 = SalaryID FROM tb_Salary WHERE SalaryRange = N'20-25 triệu'
SELECT @Salary3 = SalaryID FROM tb_Salary WHERE SalaryRange = N'25-30 triệu'
SELECT @Salary4 = SalaryID FROM tb_Salary WHERE SalaryRange = N'30-40 triệu'

SELECT @Position1 = PositionID FROM tb_Position WHERE PositionName = N'Lập trình viên'
SELECT @Position2 = PositionID FROM tb_Position WHERE PositionName = N'Chuyên viên'
SELECT @Position3 = PositionID FROM tb_Position WHERE PositionName = N'Trưởng phòng'

SELECT @Experience1 = ExperienceID FROM tb_Experience WHERE ExperienceLevel = N'1-2 năm'
SELECT @Experience2 = ExperienceID FROM tb_Experience WHERE ExperienceLevel = N'2-5 năm'
SELECT @Experience3 = ExperienceID FROM tb_Experience WHERE ExperienceLevel = N'5-10 năm'

SELECT @Level1 = LevelID FROM tb_Level WHERE LevelName = N'Junior'
SELECT @Level2 = LevelID FROM tb_Level WHERE LevelName = N'Middle'
SELECT @Level3 = LevelID FROM tb_Level WHERE LevelName = N'Senior'

SELECT @Category1 = JobCategoryID FROM tb_JobCategory WHERE CategoryName = N'Công nghệ thông tin'
SELECT @Category2 = JobCategoryID FROM tb_JobCategory WHERE CategoryName = N'Kinh doanh / Bán hàng'
SELECT @Category3 = JobCategoryID FROM tb_JobCategory WHERE CategoryName = N'Marketing / Truyền thông'
SELECT @Category4 = JobCategoryID FROM tb_JobCategory WHERE CategoryName = N'Kế toán / Tài chính'
SELECT @Category5 = JobCategoryID FROM tb_JobCategory WHERE CategoryName = N'Du lịch'
SELECT @Category6 = JobCategoryID FROM tb_JobCategory WHERE CategoryName = N'Nhân sự'

-- Job 1: Lập trình viên di động
INSERT INTO tb_Job (JobTitle, CompanyID, SalaryID, PositionID, ExperienceID, LocationID, LevelID, JobCategoryID, 
                   Alias, JobDescription, JobRequirements, JobBenefits, IsActive, IsNow, EndDate, CreatedDate, ViewCount)
VALUES (N'Lập trình viên di động', @Company1, @Salary1, @Position1, @Experience1, @Location1, @Level1, @Category1,
        N'lap-trinh-vien-di-dong',
        N'<p>Chúng tôi đang tìm kiếm Lập trình viên di động có kinh nghiệm phát triển ứng dụng mobile trên nền tảng iOS và Android.</p><p><strong>Mô tả công việc:</strong></p><ul><li>Phát triển ứng dụng mobile sử dụng React Native hoặc Flutter</li><li>Tham gia vào quá trình thiết kế và phát triển sản phẩm</li><li>Làm việc với team để đảm bảo chất lượng code</li><li>Nghiên cứu và áp dụng công nghệ mới</li></ul>',
        N'<p><strong>Yêu cầu:</strong></p><ul><li>Kinh nghiệm 1-2 năm phát triển ứng dụng mobile</li><li>Thành thạo React Native hoặc Flutter</li><li>Hiểu biết về RESTful API</li><li>Kỹ năng làm việc nhóm tốt</li><li>Tiếng Anh giao tiếp tốt</li></ul>',
        N'<p><strong>Quyền lợi:</strong></p><ul><li>Lương cạnh tranh 15-20 triệu</li><li>Bảo hiểm đầy đủ</li><li>Môi trường làm việc năng động, trẻ trung</li><li>Cơ hội phát triển nghề nghiệp</li><li>Được đào tạo công nghệ mới</li></ul>',
        1, 1, DATEADD(day, 30, GETDATE()), GETDATE(), 0)

-- Job 2: Nhân viên Điều hành Tour
INSERT INTO tb_Job (JobTitle, CompanyID, SalaryID, PositionID, ExperienceID, LocationID, LevelID, JobCategoryID,
                   Alias, JobDescription, JobRequirements, JobBenefits, IsActive, IsNow, EndDate, CreatedDate, ViewCount)
VALUES (N'Nhân viên Điều hành Tour', @Company2, @Salary2, @Position2, @Experience1, @Location1, @Level1, @Category5,
        N'nhan-vien-dieu-hanh-tour',
        N'<p>Tuyển dụng Nhân viên Điều hành Tour có kinh nghiệm trong ngành du lịch.</p><p><strong>Mô tả công việc:</strong></p><ul><li>Điều hành và quản lý các tour du lịch</li><li>Liên hệ với đối tác, khách sạn, nhà hàng</li><li>Hỗ trợ khách hàng trong suốt chuyến đi</li><li>Xử lý các tình huống phát sinh</li></ul>',
        N'<p><strong>Yêu cầu:</strong></p><ul><li>Tốt nghiệp đại học chuyên ngành Du lịch hoặc liên quan</li><li>Có kinh nghiệm 1-2 năm trong ngành du lịch</li><li>Giao tiếp tốt, nhiệt tình, trách nhiệm</li><li>Biết ngoại ngữ (tiếng Anh, Trung)</li></ul>',
        N'<p><strong>Quyền lợi:</strong></p><ul><li>Lương 20-25 triệu</li><li>Thưởng theo tour</li><li>Bảo hiểm đầy đủ</li><li>Được đi du lịch miễn phí</li></ul>',
        1, 1, DATEADD(day, 15, GETDATE()), GETDATE(), 0)

-- Job 3: Chuyên viên Marketing
INSERT INTO tb_Job (JobTitle, CompanyID, SalaryID, PositionID, ExperienceID, LocationID, LevelID, JobCategoryID,
                   Alias, JobDescription, JobRequirements, JobBenefits, IsActive, IsNow, EndDate, CreatedDate, ViewCount)
VALUES (N'Chuyên viên Marketing', @Company3, @Salary2, @Position2, @Experience2, @Location2, @Level2, @Category3,
        N'chuyen-vien-marketing',
        N'<p>Tuyển dụng Chuyên viên Marketing có kinh nghiệm trong digital marketing và truyền thông.</p><p><strong>Mô tả công việc:</strong></p><ul><li>Xây dựng và thực hiện chiến lược marketing</li><li>Quản lý các kênh truyền thông xã hội</li><li>Tổ chức sự kiện và hoạt động marketing</li><li>Phân tích và báo cáo hiệu quả marketing</li></ul>',
        N'<p><strong>Yêu cầu:</strong></p><ul><li>Tốt nghiệp đại học chuyên ngành Marketing, Truyền thông</li><li>Kinh nghiệm 2-5 năm trong lĩnh vực marketing</li><li>Thành thạo các công cụ marketing online</li><li>Kỹ năng sáng tạo và phân tích tốt</li></ul>',
        N'<p><strong>Quyền lợi:</strong></p><ul><li>Lương 20-25 triệu</li><li>Thưởng theo KPI</li><li>Đào tạo liên tục</li><li>Môi trường làm việc chuyên nghiệp</li></ul>',
        1, 1, DATEADD(day, 25, GETDATE()), GETDATE(), 0)

-- Job 4: Kế toán trưởng
INSERT INTO tb_Job (JobTitle, CompanyID, SalaryID, PositionID, ExperienceID, LocationID, LevelID, JobCategoryID,
                   Alias, JobDescription, JobRequirements, JobBenefits, IsActive, IsNow, EndDate, CreatedDate, ViewCount)
VALUES (N'Kế toán trưởng', @Company5, @Salary3, @Position3, @Experience3, @Location2, @Level3,
        (SELECT JobCategoryID FROM tb_JobCategory WHERE CategoryName = N'Kế toán / Tài chính'),
        N'ke-toan-truong',
        N'<p>Tuyển dụng Kế toán trưởng có kinh nghiệm quản lý phòng kế toán.</p><p><strong>Mô tả công việc:</strong></p><ul><li>Quản lý và điều hành phòng kế toán</li><li>Lập và kiểm soát báo cáo tài chính</li><li>Tham mưu cho Ban Giám đốc về tài chính</li><li>Đảm bảo tuân thủ các quy định về kế toán, thuế</li></ul>',
        N'<p><strong>Yêu cầu:</strong></p><ul><li>Tốt nghiệp đại học chuyên ngành Kế toán, Tài chính</li><li>Trên 5 năm kinh nghiệm, có chứng chỉ kế toán trưởng</li><li>Thành thạo phần mềm kế toán</li><li>Kỹ năng quản lý và lãnh đạo tốt</li></ul>',
        N'<p><strong>Quyền lợi:</strong></p><ul><li>Lương 25-30 triệu</li><li>Thưởng cuối năm</li><li>Bảo hiểm cao cấp</li><li>Chế độ phúc lợi tốt</li></ul>',
        1, 1, DATEADD(day, 20, GETDATE()), GETDATE(), 0)

-- Job 5: Nhân viên Kinh doanh
INSERT INTO tb_Job (JobTitle, CompanyID, SalaryID, PositionID, ExperienceID, LocationID, LevelID, JobCategoryID,
                   Alias, JobDescription, JobRequirements, JobBenefits, IsActive, IsNow, EndDate, CreatedDate, ViewCount)
VALUES (N'Nhân viên Kinh doanh', @Company4, @Salary1, @Position2, @Experience1, @Location1, @Level1, @Category2,
        N'nhan-vien-kinh-doanh',
        N'<p>Tuyển dụng Nhân viên Kinh doanh năng động, có khả năng giao tiếp tốt.</p><p><strong>Mô tả công việc:</strong></p><ul><li>Tìm kiếm và phát triển khách hàng mới</li><li>Chăm sóc khách hàng hiện tại</li><li>Thực hiện các hoạt động bán hàng</li><li>Báo cáo kết quả kinh doanh</li></ul>',
        N'<p><strong>Yêu cầu:</strong></p><ul><li>Tốt nghiệp đại học</li><li>Kỹ năng giao tiếp tốt</li><li>Có kinh nghiệm bán hàng là lợi thế</li><li>Năng động, tự tin, chịu được áp lực</li></ul>',
        N'<p><strong>Quyền lợi:</strong></p><ul><li>Lương cơ bản 15-20 triệu + hoa hồng</li><li>Thưởng theo doanh số</li><li>Đào tạo kỹ năng bán hàng</li><li>Cơ hội thăng tiến cao</li></ul>',
        1, 1, DATEADD(day, 18, GETDATE()), GETDATE(), 0)

-- Job 6: Lập trình viên Backend
INSERT INTO tb_Job (JobTitle, CompanyID, SalaryID, PositionID, ExperienceID, LocationID, LevelID, JobCategoryID,
                   Alias, JobDescription, JobRequirements, JobBenefits, IsActive, IsNow, EndDate, CreatedDate, ViewCount)
VALUES (N'Lập trình viên Backend', @Company7, @Salary2, @Position1, @Experience2, @Location1, @Level2, @Category1,
        N'lap-trinh-vien-backend',
        N'<p>Tuyển dụng Lập trình viên Backend có kinh nghiệm phát triển API và hệ thống.</p><p><strong>Mô tả công việc:</strong></p><ul><li>Phát triển và bảo trì hệ thống backend</li><li>Thiết kế và phát triển RESTful API</li><li>Tối ưu hóa hiệu suất hệ thống</li><li>Làm việc với database và caching</li></ul>',
        N'<p><strong>Yêu cầu:</strong></p><ul><li>Kinh nghiệm 2-5 năm phát triển backend</li><li>Thành thạo .NET Core, Node.js hoặc Java</li><li>Hiểu biết về database (SQL Server, MySQL, MongoDB)</li><li>Kinh nghiệm với microservices là lợi thế</li></ul>',
        N'<p><strong>Quyền lợi:</strong></p><ul><li>Lương 20-25 triệu</li><li>Làm việc linh hoạt (remote/hybrid)</li><li>Đào tạo công nghệ mới</li><li>Môi trường startup năng động</li></ul>',
        1, 1, DATEADD(day, 28, GETDATE()), GETDATE(), 0)

-- Job 7: Nhân viên Tư vấn Du lịch
INSERT INTO tb_Job (JobTitle, CompanyID, SalaryID, PositionID, ExperienceID, LocationID, LevelID, JobCategoryID,
                   Alias, JobDescription, JobRequirements, JobBenefits, IsActive, IsNow, EndDate, CreatedDate, ViewCount)
VALUES (N'Nhân viên Tư vấn Du lịch', @Company2, 
        (SELECT SalaryID FROM tb_Salary WHERE SalaryRange = N'10-15 triệu'),
        @Position2, @Experience1, @Location1, @Level1, @Category5,
        N'nhan-vien-tu-van-du-lich',
        N'<p>Tuyển dụng Nhân viên Tư vấn Du lịch có đam mê với ngành du lịch.</p><p><strong>Mô tả công việc:</strong></p><ul><li>Tư vấn tour du lịch cho khách hàng</li><li>Thiết kế và báo giá tour</li><li>Chăm sóc khách hàng trước và sau tour</li><li>Hỗ trợ marketing du lịch</li></ul>',
        N'<p><strong>Yêu cầu:</strong></p><ul><li>Tốt nghiệp đại học</li><li>Giao tiếp tốt, nhiệt tình</li><li>Có kiến thức về du lịch</li><li>Biết sử dụng máy tính và phần mềm văn phòng</li></ul>',
        N'<p><strong>Quyền lợi:</strong></p><ul><li>Lương 10-15 triệu</li><li>Thưởng theo tour</li><li>Được đi du lịch miễn phí</li><li>Môi trường làm việc thân thiện</li></ul>',
        1, 1, DATEADD(day, 22, GETDATE()), GETDATE(), 0)

-- Job 8: Chuyên viên Nhân sự
INSERT INTO tb_Job (JobTitle, CompanyID, SalaryID, PositionID, ExperienceID, LocationID, LevelID, JobCategoryID,
                   Alias, JobDescription, JobRequirements, JobBenefits, IsActive, IsNow, EndDate, CreatedDate, ViewCount)
VALUES (N'Chuyên viên Nhân sự', @Company4, @Salary2, @Position2, @Experience2, @Location2, @Level2, @Category6,
        N'chuyen-vien-nhan-su',
        N'<p>Tuyển dụng Chuyên viên Nhân sự có kinh nghiệm tuyển dụng và quản lý nhân sự.</p><p><strong>Mô tả công việc:</strong></p><ul><li>Tuyển dụng và phỏng vấn ứng viên</li><li>Quản lý hồ sơ nhân viên</li><li>Xây dựng chính sách nhân sự</li><li>Xử lý các vấn đề về lao động</li></ul>',
        N'<p><strong>Yêu cầu:</strong></p><ul><li>Kinh nghiệm 2-5 năm trong lĩnh vực nhân sự</li><li>Kỹ năng phỏng vấn tốt</li><li>Hiểu biết về luật lao động</li><li>Kỹ năng giao tiếp và đàm phán tốt</li></ul>',
        N'<p><strong>Quyền lợi:</strong></p><ul><li>Lương 20-25 triệu</li><li>Môi trường làm việc chuyên nghiệp</li><li>Đào tạo kỹ năng quản lý</li><li>Cơ hội thăng tiến</li></ul>',
        1, 1, DATEADD(day, 30, GETDATE()), GETDATE(), 0)

-- Job 9: Frontend Developer
INSERT INTO tb_Job (JobTitle, CompanyID, SalaryID, PositionID, ExperienceID, LocationID, LevelID, JobCategoryID,
                   Alias, JobDescription, JobRequirements, JobBenefits, IsActive, IsNow, EndDate, CreatedDate, ViewCount)
VALUES (N'Frontend Developer', @Company1, @Salary2, @Position1, @Experience2, @Location1, @Level2, @Category1,
        N'frontend-developer',
        N'<p>Tuyển dụng Frontend Developer có kinh nghiệm phát triển giao diện web.</p><p><strong>Mô tả công việc:</strong></p><ul><li>Phát triển giao diện web responsive</li><li>Làm việc với React, Vue.js hoặc Angular</li><li>Tối ưu hóa hiệu suất frontend</li><li>Phối hợp với team backend</li></ul>',
        N'<p><strong>Yêu cầu:</strong></p><ul><li>Kinh nghiệm 2-5 năm phát triển frontend</li><li>Thành thạo HTML, CSS, JavaScript</li><li>Kinh nghiệm với React, Vue.js hoặc Angular</li><li>Hiểu biết về UI/UX</li></ul>',
        N'<p><strong>Quyền lợi:</strong></p><ul><li>Lương 20-25 triệu</li><li>Làm việc linh hoạt</li><li>Đào tạo công nghệ mới</li><li>Môi trường làm việc hiện đại</li></ul>',
        1, 1, DATEADD(day, 25, GETDATE()), GETDATE(), 0)

-- Job 10: Data Analyst
INSERT INTO tb_Job (JobTitle, CompanyID, SalaryID, PositionID, ExperienceID, LocationID, LevelID, JobCategoryID,
                   Alias, JobDescription, JobRequirements, JobBenefits, IsActive, IsNow, EndDate, CreatedDate, ViewCount)
VALUES (N'Data Analyst', @Company8, @Salary3, @Position2, @Experience2, @Location1, @Level2, @Category1,
        N'data-analyst',
        N'<p>Tuyển dụng Data Analyst có kinh nghiệm phân tích dữ liệu.</p><p><strong>Mô tả công việc:</strong></p><ul><li>Phân tích và xử lý dữ liệu</li><li>Xây dựng báo cáo và dashboard</li><li>Hỗ trợ ra quyết định dựa trên dữ liệu</li><li>Làm việc với SQL, Python, R</li></ul>',
        N'<p><strong>Yêu cầu:</strong></p><ul><li>Kinh nghiệm 2-5 năm phân tích dữ liệu</li><li>Thành thạo SQL, Python hoặc R</li><li>Kinh nghiệm với BI tools (Power BI, Tableau)</li><li>Kỹ năng thống kê và phân tích tốt</li></ul>',
        N'<p><strong>Quyền lợi:</strong></p><ul><li>Lương 25-30 triệu</li><li>Làm việc với dữ liệu lớn</li><li>Đào tạo công nghệ mới</li><li>Cơ hội phát triển nghề nghiệp</li></ul>',
        1, 1, DATEADD(day, 27, GETDATE()), GETDATE(), 0)

-- Thêm JobSkills cho một số jobs
DECLARE @Job1 INT, @Job6 INT
SELECT @Job1 = JobID FROM tb_Job WHERE JobTitle = N'Lập trình viên di động'
SELECT @Job6 = JobID FROM tb_Job WHERE JobTitle = N'Lập trình viên Backend'

INSERT INTO tb_JobSkill (JobID, JobSkillName) VALUES
(@Job1, N'React Native'),
(@Job1, N'Flutter'),
(@Job1, N'JavaScript'),
(@Job1, N'RESTful API'),
(@Job6, N'.NET Core'),
(@Job6, N'C#'),
(@Job6, N'SQL Server'),
(@Job6, N'Microservices')
GO

PRINT '========================================'
PRINT 'Database FindJob đã được tạo thành công!'
PRINT '========================================'
PRINT 'Đã thêm:'
PRINT '- 10 Locations'
PRINT '- 6 Positions'
PRINT '- 6 Experience levels'
PRINT '- 6 Levels'
PRINT '- 8 Salary ranges'
PRINT '- 10 Job Categories'
PRINT '- 8 Companies'
PRINT '- 3 Roles (Admin, Employer, Candidate)'
PRINT '- 10 Jobs với đầy đủ thông tin'
PRINT '========================================'
GO
