-- DVLD Database
-- Requires SQL Server 2016 or later.
-- SQL Server chooses the physical MDF/LDF file locations automatically.

CREATE DATABASE [DVLD_DBM]
GO

ALTER DATABASE [DVLD_DBM]
SET COMPATIBILITY_LEVEL = 130
GO

USE [DVLD_DBM]
GO

CREATE TABLE [dbo].[People](
	[PersonID] [int] IDENTITY(1,1) NOT NULL,
	[NationalID] [nvarchar](20) NOT NULL,
	[FirstName] [nvarchar](20) NOT NULL,
	[SecondName] [nvarchar](20) NOT NULL,
	[ThirdName] [nvarchar](20) NULL,
	[LastName] [nvarchar](20) NOT NULL,
	[DateOfBirth] [date] NOT NULL,
	[Gender] [tinyint] NOT NULL,
	[Phone] [nvarchar](20) NOT NULL,
	[Email] [nvarchar](50) NULL,
	[Address] [nvarchar](500) NOT NULL,
	[NationalityCountryID] [int] NOT NULL,
	[ImagePath] [nvarchar](250) NULL,
PRIMARY KEY CLUSTERED 
(
	[PersonID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Applications]    Script Date: 28/11/2026 10:15:23 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Applications](
	[ApplicationID] [int] IDENTITY(1,1) NOT NULL,
	[ApplicantPersonID] [int] NOT NULL,
	[ApplicationDate] [datetime] NOT NULL,
	[ApplicationTypeID] [int] NOT NULL,
	[ApplicationStatus] [tinyint] NOT NULL,
	[LastStatusDate] [datetime] NOT NULL,
	[PaidFees] [smallmoney] NOT NULL,
	[CreatedByUserID] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ApplicationID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[LicenseClasses]    Script Date: 28/11/2026 10:15:23 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LicenseClasses](
	[LicenseClassID] [int] IDENTITY(1,1) NOT NULL,
	[ClassName] [nvarchar](50) NOT NULL,
	[ClassDescription] [nvarchar](500) NOT NULL,
	[MinimumAllowedAge] [tinyint] NOT NULL,
	[DefaultValidityLength] [tinyint] NOT NULL,
	[ClassFees] [smallmoney] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[LicenseClassID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[LocalDrivingLicenseApplications]    Script Date: 28/11/2026 10:15:23 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LocalDrivingLicenseApplications](
	[LocalDrivingLicenseApplicationID] [int] IDENTITY(1,1) NOT NULL,
	[ApplicationID] [int] NOT NULL,
	[LicenseClassID] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[LocalDrivingLicenseApplicationID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TestAppointments]    Script Date: 28/11/2026 10:15:23 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TestAppointments](
	[TestAppointmentID] [int] IDENTITY(1,1) NOT NULL,
	[TestTypeID] [int] NOT NULL,
	[LocalDrivingLicenseApplicationID] [int] NOT NULL,
	[AppointmentDate] [datetime] NOT NULL,
	[PaidFees] [smallmoney] NOT NULL,
	[CreatedByUserID] [int] NOT NULL,
	[IsLocked] [bit] NOT NULL,
	[RetakeTestApplicationID] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[TestAppointmentID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Tests]    Script Date: 28/11/2026 10:15:23 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Tests](
	[TestID] [int] IDENTITY(1,1) NOT NULL,
	[TestAppointmentID] [int] NOT NULL,
	[TestResult] [bit] NOT NULL,
	[Notes] [nvarchar](500) NULL,
	[CreatedByUserID] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[TestID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[LocalDrivingLicenseApplications_View]    Script Date: 28/11/2026 10:15:23 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =========================================================
-- Views Creation
-- =========================================================

CREATE VIEW [dbo].[LocalDrivingLicenseApplications_View] AS 
SELECT 
    LD.LocalDrivingLicenseApplicationID,
    LC.ClassName,
    P.NationalID AS NationalNo,
    (P.FirstName + ' ' + P.SecondName + ' ' + ISNULL(P.ThirdName, '') + ' ' + P.LastName) AS FullName,
    A.ApplicationDate,
    (
       SELECT COUNT(TA.TestTypeID) 
       FROM Tests T
       INNER JOIN TestAppointments TA ON T.TestAppointmentID = TA.TestAppointmentID
       WHERE TA.LocalDrivingLicenseApplicationID = LD.LocalDrivingLicenseApplicationID
         AND T.TestResult = 1
    ) AS PassedTestCount, 
    CASE 
        WHEN A.ApplicationStatus = 1 THEN 'New'
        WHEN A.ApplicationStatus = 2 THEN 'Cancelled'
        WHEN A.ApplicationStatus = 3 THEN 'Completed'
    END AS Status
FROM LocalDrivingLicenseApplications LD
INNER JOIN Applications A ON LD.ApplicationID = A.ApplicationID
INNER JOIN LicenseClasses LC ON LD.LicenseClassID = LC.LicenseClassID
INNER JOIN People P ON A.ApplicantPersonID = P.PersonID;
GO
/****** Object:  Table [dbo].[TestTypes]    Script Date: 28/11/2026 10:15:23 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TestTypes](
	[TestTypeID] [int] IDENTITY(1,1) NOT NULL,
	[TestTypeTitle] [nvarchar](100) NOT NULL,
	[TestTypeDescription] [nvarchar](500) NOT NULL,
	[TestTypeFees] [smallmoney] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[TestTypeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[TestAppointments_View]    Script Date: 28/11/2026 10:15:23 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO




CREATE VIEW [dbo].[TestAppointments_View] AS 
SELECT 
    TA.TestAppointmentID,
    TT.TestTypeID,
    TT.TestTypeTitle,
    TA.LocalDrivingLicenseApplicationID,
    TA.AppointmentDate,
    TA.PaidFees,
    TA.IsLocked,
    TA.RetakeTestApplicationID
FROM TestAppointments TA
INNER JOIN TestTypes TT ON TA.TestTypeID = TT.TestTypeID;
GO
/****** Object:  Table [dbo].[Users]    Script Date: 28/11/2026 10:15:23 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Users](
	[UserID] [int] IDENTITY(1,1) NOT NULL,
	[PersonID] [int] NOT NULL,
	[UserName] [nvarchar](50) NOT NULL,
	[Password] [nvarchar](50) NOT NULL,
	[IsActive] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[UserID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Drivers]    Script Date: 28/11/2026 10:15:23 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Drivers](
	[DriverID] [int] IDENTITY(1,1) NOT NULL,
	[PersonID] [int] NOT NULL,
	[CreatedByUserID] [int] NOT NULL,
	[CreatedDate] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[DriverID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Licenses]    Script Date: 28/11/2026 10:15:23 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Licenses](
	[LicenseID] [int] IDENTITY(1,1) NOT NULL,
	[ApplicationID] [int] NOT NULL,
	[DriverID] [int] NOT NULL,
	[LicenseClass] [int] NOT NULL,
	[IssueDate] [datetime] NOT NULL,
	[ExpirationDate] [datetime] NOT NULL,
	[Notes] [nvarchar](500) NULL,
	[PaidFees] [smallmoney] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[IssueReason] [tinyint] NOT NULL,
	[CreatedByUserID] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[LicenseID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DetainedLicenses]    Script Date: 28/11/2026 10:15:23 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DetainedLicenses](
	[DetainID] [int] IDENTITY(1,1) NOT NULL,
	[LicenseID] [int] NOT NULL,
	[DetainDate] [datetime] NOT NULL,
	[FineFees] [smallmoney] NOT NULL,
	[CreatedByUserID] [int] NOT NULL,
	[IsReleased] [bit] NOT NULL,
	[ReleasedDate] [datetime] NULL,
	[ReleasedByUserID] [int] NULL,
	[ReleasedApplicationID] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[DetainID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[DetainedLicenses_View]    Script Date: 28/11/2026 10:15:23 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO






CREATE VIEW [dbo].[DetainedLicenses_View] AS 
SELECT 
    D.DetainID,
    D.LicenseID,
    D.DetainDate,
    D.FineFees,
    D.IsReleased,
    D.ReleasedDate,
    D.ReleasedByUserID,
    D.ReleasedApplicationID,
    P.NationalID AS NationalNo,
    (P.FirstName + ' ' + P.SecondName + ' ' + ISNULL(P.ThirdName, '') + ' ' + P.LastName) AS FullName,
    U.UserName AS CreatedByUserName 
FROM DetainedLicenses D
INNER JOIN Licenses L ON D.LicenseID = L.LicenseID
INNER JOIN Drivers Dr ON L.DriverID = Dr.DriverID
INNER JOIN People P ON Dr.PersonID = P.PersonID
INNER JOIN Users U ON D.CreatedByUserID = U.UserID;
GO
/****** Object:  Table [dbo].[InternationalLicenses]    Script Date: 28/11/2026 10:15:23 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[InternationalLicenses](
	[InternationalLicenseID] [int] IDENTITY(1,1) NOT NULL,
	[ApplicationID] [int] NOT NULL,
	[DriverID] [int] NOT NULL,
	[IssuedUsingLocalLicenseID] [int] NOT NULL,
	[IssueDate] [datetime] NOT NULL,
	[ExpirationDate] [datetime] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedByUserID] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[InternationalLicenseID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[InternationalLicenses_View]    Script Date: 28/11/2026 10:15:23 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO




CREATE VIEW [dbo].[InternationalLicenses_View] AS 
SELECT 
    IL.InternationalLicenseID,
    IL.ApplicationID,
    IL.DriverID,
    IL.IssuedUsingLocalLicenseID,
    IL.IssueDate,
    IL.ExpirationDate,
    IL.IsActive
FROM InternationalLicenses IL;
GO
/****** Object:  Table [dbo].[ApplicationTypes]    Script Date: 28/11/2026 10:15:23 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ApplicationTypes](
	[ApplicationTypeID] [int] IDENTITY(1,1) NOT NULL,
	[ApplicationTypeTitle] [nvarchar](150) NOT NULL,
	[ApplicationFees] [smallmoney] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ApplicationTypeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Countries]    Script Date: 28/11/2026 10:15:23 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Countries](
	[CountryID] [int] IDENTITY(1,1) NOT NULL,
	[CountryName] [nvarchar](50) NOT NULL,
	[CountryCode] [nvarchar](10) NULL,
	[FlagPath] [nvarchar](300) NULL,
PRIMARY KEY CLUSTERED 
(
	[CountryID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Applications] ON 

INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (1, 1, CAST(N'2026-01-10T09:00:00.000' AS DateTime), 1, 3, CAST(N'2026-11-22T03:59:54.167' AS DateTime), 15.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (2, 2, CAST(N'2026-01-15T10:00:00.000' AS DateTime), 1, 3, CAST(N'2026-11-22T01:54:01.980' AS DateTime), 15.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (3, 3, CAST(N'2026-02-01T08:30:00.000' AS DateTime), 1, 3, CAST(N'2026-02-20T12:00:00.000' AS DateTime), 15.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (4, 4, CAST(N'2026-02-10T11:15:00.000' AS DateTime), 1, 3, CAST(N'2026-11-25T17:22:12.107' AS DateTime), 15.0000, 2)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (5, 5, CAST(N'2026-03-01T10:30:00.000' AS DateTime), 1, 1, CAST(N'2026-03-01T10:30:00.000' AS DateTime), 15.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (6, 8, CAST(N'2026-03-10T08:00:00.000' AS DateTime), 1, 3, CAST(N'2026-03-30T09:30:00.000' AS DateTime), 15.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (7, 2, CAST(N'2026-02-08T09:30:00.000' AS DateTime), 7, 3, CAST(N'2026-02-08T09:30:00.000' AS DateTime), 5.0000, 2)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (8, 3, CAST(N'2026-04-01T10:00:00.000' AS DateTime), 2, 3, CAST(N'2026-04-01T10:15:00.000' AS DateTime), 5.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (9, 3, CAST(N'2026-04-05T11:00:00.000' AS DateTime), 3, 3, CAST(N'2026-04-05T11:20:00.000' AS DateTime), 10.0000, 2)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (10, 3, CAST(N'2026-04-15T12:00:00.000' AS DateTime), 5, 3, CAST(N'2026-04-15T12:30:00.000' AS DateTime), 15.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (11, 3, CAST(N'2026-04-18T10:00:00.000' AS DateTime), 6, 3, CAST(N'2026-04-18T10:10:00.000' AS DateTime), 50.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (12, 47, CAST(N'2026-11-23T09:28:27.960' AS DateTime), 1, 3, CAST(N'2026-11-23T09:30:30.507' AS DateTime), 15.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (13, 47, CAST(N'2026-11-23T09:29:58.387' AS DateTime), 7, 1, CAST(N'2026-11-23T09:29:58.387' AS DateTime), 5.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (14, 2, CAST(N'2026-11-23T17:24:00.607' AS DateTime), 1, 1, CAST(N'2026-11-23T17:24:00.607' AS DateTime), 15.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (15, 3, CAST(N'2026-11-23T17:52:17.180' AS DateTime), 2, 3, CAST(N'2026-11-23T17:52:17.180' AS DateTime), 5.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (16, 8, CAST(N'2026-11-23T20:04:55.233' AS DateTime), 2, 3, CAST(N'2026-11-23T20:04:55.233' AS DateTime), 5.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (17, 8, CAST(N'2026-11-23T20:07:15.107' AS DateTime), 2, 3, CAST(N'2026-11-23T20:07:15.107' AS DateTime), 5.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (18, 2, CAST(N'2026-11-23T22:30:06.393' AS DateTime), 3, 3, CAST(N'2026-11-23T22:30:06.393' AS DateTime), 10.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (19, 3, CAST(N'2026-11-23T22:31:09.260' AS DateTime), 4, 3, CAST(N'2026-11-23T22:31:09.260' AS DateTime), 5.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (20, 1, CAST(N'2026-11-23T22:38:14.550' AS DateTime), 3, 3, CAST(N'2026-11-23T22:38:14.550' AS DateTime), 10.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (21, 8, CAST(N'2026-11-23T22:39:37.177' AS DateTime), 4, 3, CAST(N'2026-11-23T22:39:37.177' AS DateTime), 5.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (22, 47, CAST(N'2026-11-24T18:40:41.563' AS DateTime), 5, 3, CAST(N'2026-11-24T18:40:41.563' AS DateTime), 15.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (23, 3, CAST(N'2026-11-24T18:41:48.897' AS DateTime), 5, 3, CAST(N'2026-11-24T18:41:48.897' AS DateTime), 15.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (24, 1, CAST(N'2026-11-24T23:36:01.903' AS DateTime), 6, 1, CAST(N'2026-11-24T23:36:01.903' AS DateTime), 50.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (25, 1, CAST(N'2026-11-25T02:07:47.883' AS DateTime), 6, 1, CAST(N'2026-11-25T02:07:47.883' AS DateTime), 50.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (26, 1, CAST(N'2026-11-25T02:14:12.653' AS DateTime), 6, 1, CAST(N'2026-11-25T02:14:12.653' AS DateTime), 50.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (27, 1, CAST(N'2026-11-25T02:19:09.933' AS DateTime), 6, 1, CAST(N'2026-11-25T02:19:09.933' AS DateTime), 50.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (28, 1, CAST(N'2026-11-25T02:21:59.830' AS DateTime), 6, 1, CAST(N'2026-11-25T02:21:59.830' AS DateTime), 50.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (29, 8, CAST(N'2026-11-25T02:31:58.607' AS DateTime), 6, 1, CAST(N'2026-11-25T02:31:58.607' AS DateTime), 50.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (30, 1, CAST(N'2026-11-25T15:49:36.980' AS DateTime), 6, 1, CAST(N'2026-11-25T15:49:36.980' AS DateTime), 50.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (31, 7, CAST(N'2026-11-25T16:06:23.423' AS DateTime), 1, 3, CAST(N'2026-11-25T16:08:42.097' AS DateTime), 15.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (32, 7, CAST(N'2026-11-25T16:09:09.267' AS DateTime), 1, 1, CAST(N'2026-11-25T16:09:09.267' AS DateTime), 15.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (33, 7, CAST(N'2026-11-25T16:09:53.200' AS DateTime), 6, 1, CAST(N'2026-11-25T16:09:53.200' AS DateTime), 50.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (34, 15, CAST(N'2026-11-25T16:20:49.413' AS DateTime), 1, 3, CAST(N'2026-11-25T16:23:13.620' AS DateTime), 15.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (35, 15, CAST(N'2026-11-25T17:47:28.993' AS DateTime), 6, 1, CAST(N'2026-11-25T17:47:28.993' AS DateTime), 50.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (36, 48, CAST(N'2026-11-28T21:50:32.050' AS DateTime), 1, 3, CAST(N'2026-11-28T21:52:20.683' AS DateTime), 15.0000, 1)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (37, 48, CAST(N'2026-11-28T21:53:58.697' AS DateTime), 6, 1, CAST(N'2026-11-28T21:53:58.697' AS DateTime), 50.0000, 1)
SET IDENTITY_INSERT [dbo].[Applications] OFF
GO
SET IDENTITY_INSERT [dbo].[ApplicationTypes] ON 

INSERT [dbo].[ApplicationTypes] ([ApplicationTypeID], [ApplicationTypeTitle], [ApplicationFees]) VALUES (1, N'New Local Driving License Service', 15.0000)
INSERT [dbo].[ApplicationTypes] ([ApplicationTypeID], [ApplicationTypeTitle], [ApplicationFees]) VALUES (2, N'Renew Driving License Service', 5.0000)
INSERT [dbo].[ApplicationTypes] ([ApplicationTypeID], [ApplicationTypeTitle], [ApplicationFees]) VALUES (3, N'Replacement for a Lost Driving License', 10.0000)
INSERT [dbo].[ApplicationTypes] ([ApplicationTypeID], [ApplicationTypeTitle], [ApplicationFees]) VALUES (4, N'Replacement for a Damaged Driving License', 5.0000)
INSERT [dbo].[ApplicationTypes] ([ApplicationTypeID], [ApplicationTypeTitle], [ApplicationFees]) VALUES (5, N'Release Detained Driving License', 15.0000)
INSERT [dbo].[ApplicationTypes] ([ApplicationTypeID], [ApplicationTypeTitle], [ApplicationFees]) VALUES (6, N'New International License Service', 50.0000)
INSERT [dbo].[ApplicationTypes] ([ApplicationTypeID], [ApplicationTypeTitle], [ApplicationFees]) VALUES (7, N'Retake Test', 5.0000)
SET IDENTITY_INSERT [dbo].[ApplicationTypes] OFF
GO
SET IDENTITY_INSERT [dbo].[Countries] ON 

INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (1, N'Yemen', N'YEM', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Yemen.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (2, N'Saudi Arabia', N'SA', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Saudi.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (3, N'United Arab Emirates', N'AE', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\UnitatedArabEmarat.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (4, N'Qatar', N'QA', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Qatar.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (5, N'Egypt', N'EG', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Egypt.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (6, N'Jordan', N'JO', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Jordan.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (7, N'Oman', N'OM', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Oman.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (8, N'Kuwait', N'KW', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Kuwait.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (9, N'Bahrain', N'BH', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Barhain.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (10, N'Iraq', N'IQ', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Iraq.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (11, N'Lebanon', N'LB', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Lebanon.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (12, N'Palestine', N'PS', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Palestine.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (13, N'Sudan', N'SD', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\sudann.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (14, N'Syria', N'SY', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Syria.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (15, N'Turkey', N'TR', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Turkey.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (16, N'Malaysia', N'MY', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Malaysia.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (17, N'United States', N'US', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\United_States.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (18, N'United Kingdom', N'GB', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\United_Kingdom.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (19, N'Canada', N'CA', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Canada.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (20, N'Australia', N'AU', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Australia.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (21, N'Germany', N'DE', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Germany.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (22, N'France', N'FR', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\France.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (23, N'Italy', N'IT', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Italy.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (24, N'Spain', N'ES', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Spain.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (25, N'China', N'CN', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\China.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (26, N'Japan', N'JP', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Japan.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (27, N'India', N'IN', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\India.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (28, N'Pakistan', N'PK', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Pakistan.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (29, N'Afghanistan', N'AF', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Afghanistan.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (30, N'Algeria', N'DZ', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Algeria.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (31, N'Argentina', N'AR', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Argentina.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (32, N'Austria', N'AT', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Austria.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (33, N'Brazil', N'BR', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Brazil.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (34, N'Comoros', N'KM', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\comoros.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (35, N'Djibouti', N'DJ', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Djibouti.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (36, N'Indonesia', N'ID', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Indonesia.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (37, N'Libya', N'LY', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Libya.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (38, N'Mauritania', N'MR', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Mauritania.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (39, N'Mexico', N'MX', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Mexico.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (40, N'Morocco', N'MA', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Morocco.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (41, N'Netherlands', N'NL', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Netherlands.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (42, N'New Zealand', N'NZ', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\New_Zealand.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (43, N'Norway', N'NO', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Norway.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (44, N'Philippines', N'PH', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Philippines.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (45, N'Poland', N'PL', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Poland.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (46, N'Russia', N'RU', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Russia.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (47, N'Singapore', N'SG', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Singapore.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (48, N'Somalia', N'SO', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Somalia.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (49, N'South Africa', N'ZA', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\South_Africa.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (50, N'South Korea', N'KR', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\south_Korea.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (51, N'Sweden', N'SE', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Sweden.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (52, N'Switzerland', N'CH', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Switzerland.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (53, N'Thailand', N'TH', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Thailand.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (54, N'Tunisia', N'TN', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Tunisia.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (55, N'Ukraine', N'UA', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Ukraine.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (56, N'Vietnam', N'VN', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Vietnam.png')
INSERT [dbo].[Countries] ([CountryID], [CountryName], [CountryCode], [FlagPath]) VALUES (57, N'Zimbabwe', N'ZW', N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CountriesFlag\Zimbabwe.png')
SET IDENTITY_INSERT [dbo].[Countries] OFF
GO
SET IDENTITY_INSERT [dbo].[DetainedLicenses] ON 

INSERT [dbo].[DetainedLicenses] ([DetainID], [LicenseID], [DetainDate], [FineFees], [CreatedByUserID], [IsReleased], [ReleasedDate], [ReleasedByUserID], [ReleasedApplicationID]) VALUES (1, 3, CAST(N'2026-04-10T15:00:00.000' AS DateTime), 100.0000, 1, 1, CAST(N'2026-04-15T12:30:00.000' AS DateTime), 1, 10)
INSERT [dbo].[DetainedLicenses] ([DetainID], [LicenseID], [DetainDate], [FineFees], [CreatedByUserID], [IsReleased], [ReleasedDate], [ReleasedByUserID], [ReleasedApplicationID]) VALUES (2, 4, CAST(N'2026-04-20T16:30:00.000' AS DateTime), 150.0000, 2, 0, NULL, NULL, NULL)
INSERT [dbo].[DetainedLicenses] ([DetainID], [LicenseID], [DetainDate], [FineFees], [CreatedByUserID], [IsReleased], [ReleasedDate], [ReleasedByUserID], [ReleasedApplicationID]) VALUES (3, 7, CAST(N'2026-11-24T17:29:19.570' AS DateTime), 500.0000, 1, 1, CAST(N'2026-11-24T18:40:41.573' AS DateTime), 1, 22)
INSERT [dbo].[DetainedLicenses] ([DetainID], [LicenseID], [DetainDate], [FineFees], [CreatedByUserID], [IsReleased], [ReleasedDate], [ReleasedByUserID], [ReleasedApplicationID]) VALUES (4, 8, CAST(N'2026-11-24T18:41:24.780' AS DateTime), 250.0000, 1, 1, CAST(N'2026-11-24T18:41:48.903' AS DateTime), 1, 23)
SET IDENTITY_INSERT [dbo].[DetainedLicenses] OFF
GO
SET IDENTITY_INSERT [dbo].[Drivers] ON 

INSERT [dbo].[Drivers] ([DriverID], [PersonID], [CreatedByUserID], [CreatedDate]) VALUES (1, 3, 1, CAST(N'2026-02-20T00:00:00.000' AS DateTime))
INSERT [dbo].[Drivers] ([DriverID], [PersonID], [CreatedByUserID], [CreatedDate]) VALUES (2, 8, 1, CAST(N'2026-03-30T00:00:00.000' AS DateTime))
INSERT [dbo].[Drivers] ([DriverID], [PersonID], [CreatedByUserID], [CreatedDate]) VALUES (3, 2, 1, CAST(N'2026-11-22T01:54:01.970' AS DateTime))
INSERT [dbo].[Drivers] ([DriverID], [PersonID], [CreatedByUserID], [CreatedDate]) VALUES (4, 1, 1, CAST(N'2026-11-22T03:59:54.150' AS DateTime))
INSERT [dbo].[Drivers] ([DriverID], [PersonID], [CreatedByUserID], [CreatedDate]) VALUES (5, 47, 1, CAST(N'2026-11-23T09:30:30.490' AS DateTime))
INSERT [dbo].[Drivers] ([DriverID], [PersonID], [CreatedByUserID], [CreatedDate]) VALUES (6, 7, 1, CAST(N'2026-11-25T16:08:42.083' AS DateTime))
INSERT [dbo].[Drivers] ([DriverID], [PersonID], [CreatedByUserID], [CreatedDate]) VALUES (7, 15, 1, CAST(N'2026-11-25T16:23:13.610' AS DateTime))
INSERT [dbo].[Drivers] ([DriverID], [PersonID], [CreatedByUserID], [CreatedDate]) VALUES (8, 4, 2, CAST(N'2026-11-25T17:22:12.097' AS DateTime))
INSERT [dbo].[Drivers] ([DriverID], [PersonID], [CreatedByUserID], [CreatedDate]) VALUES (9, 48, 1, CAST(N'2026-11-28T21:52:20.673' AS DateTime))
SET IDENTITY_INSERT [dbo].[Drivers] OFF
GO
SET IDENTITY_INSERT [dbo].[InternationalLicenses] ON 

INSERT [dbo].[InternationalLicenses] ([InternationalLicenseID], [ApplicationID], [DriverID], [IssuedUsingLocalLicenseID], [IssueDate], [ExpirationDate], [IsActive], [CreatedByUserID]) VALUES (1, 37, 9, 18, CAST(N'2026-11-28T21:53:58.697' AS DateTime), CAST(N'2027-11-28T21:53:58.697' AS DateTime), 1, 1)
SET IDENTITY_INSERT [dbo].[InternationalLicenses] OFF
GO
SET IDENTITY_INSERT [dbo].[LicenseClasses] ON 

INSERT [dbo].[LicenseClasses] ([LicenseClassID], [ClassName], [ClassDescription], [MinimumAllowedAge], [DefaultValidityLength], [ClassFees]) VALUES (1, N'Class 1 - Small Motorcycle', N'It allows the bearer to drive small motorcycles', 18, 5, 15.0000)
INSERT [dbo].[LicenseClasses] ([LicenseClassID], [ClassName], [ClassDescription], [MinimumAllowedAge], [DefaultValidityLength], [ClassFees]) VALUES (2, N'Class 2 - Heavy Motorcycle License', N'It allows the bearer to drive heavy motorcycles', 18, 5, 20.0000)
INSERT [dbo].[LicenseClasses] ([LicenseClassID], [ClassName], [ClassDescription], [MinimumAllowedAge], [DefaultValidityLength], [ClassFees]) VALUES (3, N'Class 3 - Ordinary driving license', N'It allows the bearer to drive private cars and light transport', 18, 10, 20.0000)
INSERT [dbo].[LicenseClasses] ([LicenseClassID], [ClassName], [ClassDescription], [MinimumAllowedAge], [DefaultValidityLength], [ClassFees]) VALUES (4, N'Class 4 - Commercial', N'It allows the bearer to drive taxis and public transport', 21, 10, 30.0000)
INSERT [dbo].[LicenseClasses] ([LicenseClassID], [ClassName], [ClassDescription], [MinimumAllowedAge], [DefaultValidityLength], [ClassFees]) VALUES (5, N'Class 5 - Agricultural', N'It allows the bearer to drive agricultural tractors', 21, 10, 50.0000)
INSERT [dbo].[LicenseClasses] ([LicenseClassID], [ClassName], [ClassDescription], [MinimumAllowedAge], [DefaultValidityLength], [ClassFees]) VALUES (6, N'Class 6 - Small and medium bus', N'It allows the bearer to drive small and medium buses', 21, 10, 40.0000)
INSERT [dbo].[LicenseClasses] ([LicenseClassID], [ClassName], [ClassDescription], [MinimumAllowedAge], [DefaultValidityLength], [ClassFees]) VALUES (7, N'Class 7 - Truck and heavy vehicle', N'It allows the bearer to drive heavy trucks', 21, 10, 50.0000)
SET IDENTITY_INSERT [dbo].[LicenseClasses] OFF
GO
SET IDENTITY_INSERT [dbo].[Licenses] ON 

INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClass], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (1, 3, 1, 2, CAST(N'2026-02-20T12:00:00.000' AS DateTime), CAST(N'2031-02-20T12:00:00.000' AS DateTime), N'First Time License', 20.0000, 0, 1, 1)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClass], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (2, 8, 1, 2, CAST(N'2026-04-01T10:15:00.000' AS DateTime), CAST(N'2026-04-05T10:15:00.000' AS DateTime), N'Renewed License', 20.0000, 0, 2, 1)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClass], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (3, 9, 1, 2, CAST(N'2026-04-05T11:20:00.000' AS DateTime), CAST(N'2026-04-01T10:15:00.000' AS DateTime), N'Replacement for Lost', 20.0000, 0, 4, 2)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClass], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (4, 6, 2, 3, CAST(N'2026-03-30T09:30:00.000' AS DateTime), CAST(N'2026-03-30T09:30:00.000' AS DateTime), N'First Time License', 20.0000, 1, 1, 1)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClass], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (5, 2, 3, 1, CAST(N'2026-11-22T01:54:01.977' AS DateTime), CAST(N'2036-04-01T10:15:00.000' AS DateTime), N'With Glasses', 15.0000, 0, 1, 1)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClass], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (6, 1, 4, 3, CAST(N'2026-11-22T03:59:54.157' AS DateTime), CAST(N'2036-11-22T03:59:54.157' AS DateTime), NULL, 20.0000, 0, 1, 1)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClass], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (7, 12, 5, 7, CAST(N'2026-11-23T09:30:30.490' AS DateTime), CAST(N'2036-11-23T09:30:30.490' AS DateTime), NULL, 50.0000, 1, 1, 1)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClass], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (8, 15, 1, 2, CAST(N'2026-11-23T17:52:17.187' AS DateTime), CAST(N'2031-11-23T17:52:17.187' AS DateTime), N'Replacement for Lost', 20.0000, 1, 2, 2)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClass], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (9, 16, 2, 3, CAST(N'2026-11-23T20:04:55.243' AS DateTime), CAST(N'2036-11-23T20:04:55.243' AS DateTime), N'First Time License', 20.0000, 1, 2, 1)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClass], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (10, 17, 2, 3, CAST(N'2026-11-23T20:07:15.113' AS DateTime), CAST(N'2036-11-23T20:07:15.113' AS DateTime), N'Renew License', 20.0000, 0, 2, 1)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClass], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (11, 18, 3, 1, CAST(N'2026-11-23T22:30:06.400' AS DateTime), CAST(N'2036-04-01T10:15:00.000' AS DateTime), N'With Glasses', 0.0000, 1, 4, 1)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClass], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (12, 19, 1, 2, CAST(N'2026-11-23T22:31:09.267' AS DateTime), CAST(N'2026-04-05T10:15:00.000' AS DateTime), N'Renewed License', 0.0000, 1, 3, 1)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClass], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (13, 20, 4, 3, CAST(N'2026-11-23T22:38:14.557' AS DateTime), CAST(N'2036-11-22T03:59:54.157' AS DateTime), NULL, 0.0000, 1, 4, 1)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClass], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (14, 21, 2, 3, CAST(N'2026-11-23T22:39:37.183' AS DateTime), CAST(N'2036-11-23T20:07:15.113' AS DateTime), N'Renew License', 0.0000, 1, 3, 1)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClass], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (15, 31, 6, 3, CAST(N'2026-11-25T16:08:42.090' AS DateTime), CAST(N'2036-11-25T16:08:42.090' AS DateTime), NULL, 20.0000, 1, 1, 1)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClass], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (16, 34, 7, 3, CAST(N'2026-11-25T16:23:13.617' AS DateTime), CAST(N'2036-11-25T16:23:13.617' AS DateTime), NULL, 20.0000, 1, 1, 1)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClass], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (17, 4, 8, 4, CAST(N'2026-11-25T17:22:12.103' AS DateTime), CAST(N'2036-11-25T17:22:12.103' AS DateTime), NULL, 30.0000, 1, 1, 2)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClass], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (18, 36, 9, 3, CAST(N'2026-11-28T21:52:20.680' AS DateTime), CAST(N'2036-11-28T21:52:20.680' AS DateTime), NULL, 20.0000, 1, 1, 1)
SET IDENTITY_INSERT [dbo].[Licenses] OFF
GO
SET IDENTITY_INSERT [dbo].[LocalDrivingLicenseApplications] ON 

INSERT [dbo].[LocalDrivingLicenseApplications] ([LocalDrivingLicenseApplicationID], [ApplicationID], [LicenseClassID]) VALUES (1, 1, 3)
INSERT [dbo].[LocalDrivingLicenseApplications] ([LocalDrivingLicenseApplicationID], [ApplicationID], [LicenseClassID]) VALUES (2, 2, 1)
INSERT [dbo].[LocalDrivingLicenseApplications] ([LocalDrivingLicenseApplicationID], [ApplicationID], [LicenseClassID]) VALUES (3, 3, 2)
INSERT [dbo].[LocalDrivingLicenseApplications] ([LocalDrivingLicenseApplicationID], [ApplicationID], [LicenseClassID]) VALUES (4, 4, 4)
INSERT [dbo].[LocalDrivingLicenseApplications] ([LocalDrivingLicenseApplicationID], [ApplicationID], [LicenseClassID]) VALUES (5, 5, 3)
INSERT [dbo].[LocalDrivingLicenseApplications] ([LocalDrivingLicenseApplicationID], [ApplicationID], [LicenseClassID]) VALUES (6, 6, 3)
INSERT [dbo].[LocalDrivingLicenseApplications] ([LocalDrivingLicenseApplicationID], [ApplicationID], [LicenseClassID]) VALUES (7, 12, 7)
INSERT [dbo].[LocalDrivingLicenseApplications] ([LocalDrivingLicenseApplicationID], [ApplicationID], [LicenseClassID]) VALUES (8, 14, 4)
INSERT [dbo].[LocalDrivingLicenseApplications] ([LocalDrivingLicenseApplicationID], [ApplicationID], [LicenseClassID]) VALUES (9, 31, 3)
INSERT [dbo].[LocalDrivingLicenseApplications] ([LocalDrivingLicenseApplicationID], [ApplicationID], [LicenseClassID]) VALUES (10, 32, 3)
INSERT [dbo].[LocalDrivingLicenseApplications] ([LocalDrivingLicenseApplicationID], [ApplicationID], [LicenseClassID]) VALUES (11, 34, 3)
INSERT [dbo].[LocalDrivingLicenseApplications] ([LocalDrivingLicenseApplicationID], [ApplicationID], [LicenseClassID]) VALUES (12, 36, 3)
SET IDENTITY_INSERT [dbo].[LocalDrivingLicenseApplications] OFF
GO

SET IDENTITY_INSERT [dbo].[People] ON;

INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (1, N'NID1042', N'Oday', N'Ahmed', N'Mohamed', N'Al-Naqeeb', CAST(N'2006-08-06' AS Date), 0, N'+967 783 042 889', N'alnaqeboday105@gmail.com', N'Taiz, Bir Basha', 2, N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\UsersImage\Oday.png'); -- 01
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (2, N'NID1001', N'Ayman', N'Ameen', NULL, N'farhan', CAST(N'2005-03-15' AS Date), 0, N'+967 730 062 999', N'ayman.ameen@gmail.com', N'Taiz, Jamal St', 2, N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CustomersImage\Ayman.png'); -- 02
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (3, N'NID1002', N'Mohammed', N'Abdalah', NULL, N'Noman', CAST(N'2006-07-20' AS Date), 0, N'+967 783 020 427', N'm.noman@gmail.com', N'Taiz, Al-Tahrir', 5, N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CustomersImage\MohammedNo.png'); -- 03
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (4, N'NID1003', N'Mohammed', N'Ahmed', N'Moqbil', N'Al-Hilali', CAST(N'2005-11-10' AS Date), 0, N'+967 713 784 171', N'm.alhilali@gmail.com', N'Taiz, University Dist', 7, N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CustomersImage\MohammedAlh.png'); -- 04
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (5, N'NID1004', N'Hafez', N'Mahfoudh', NULL, N'Al-Razy', CAST(N'2007-01-25' AS Date), 0, N'+967 739 019 976', N'hafez.mahfoudh@gmail.com', N'Taiz, Hawban', 7, N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CustomersImage\Hafez.png'); -- 05
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (6, N'NID1039', N'Osama', N'Al-Fatki', NULL, N'', CAST(N'2000-06-20' AS Date), 0, N'+967 730 543 020', N'osama.alfatki@gmail.com', N'Taiz, Al-Masbah', 2, N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CustomersImage\Osama.png'); -- 06
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (7, N'NID1043', N'Salah', N'Gamil', N'Mohammed', N'Al-Naqeeb', CAST(N'2004-03-15' AS Date), 0, N'+967 773 023 213', N'salahalnaqeb@gmail.com', N'Sanaa, Hizyaz', 1, N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\UsersImage\Salah.JPG'); -- 07
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (8, N'NID1044', N'Laila', N'Ali', NULL, N'Al-Maswari', CAST(N'2005-03-09' AS Date), 1, N'+967 770 000 000', N'laila@gmail.com', N'Sanaa, Old City', 1, N'C:\My Projects - Apps\DVLD Project\DVLD Project\Resources\DefaultFemaleAvatar.png'); -- 08
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (9, N'NID1045', N'Mohamed', N'Saif', NULL, N'Qassem', CAST(N'2005-03-15' AS Date), 0, N'+967 783 042 889', N'mohameedsaif@gmail.com', N'Taiz, Bir Basha', 2, N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\Resources\DefaultMaleAvatar.png'); -- 09
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (10, N'NID1046', N'Reem', N'Tawfiq', NULL, N'Al-Maqtari', CAST(N'2006-02-15' AS Date), 1, N'+967 770 000 000', N'reemalmaqtari@gmail.com', N'Hodeidah, Main St', 4, N'C:\My Projects - Apps\DVLD Project\DVLD Project\Resources\DefaultFemaleAvatar.png'); -- 10
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (11, N'NID1005', N'Amr', N'Badr', NULL, N'Al-Sabaei', CAST(N'2006-04-05' AS Date), 0, N'+967 734 446 774', N'omar.alsabaei@gmail.com', N'Taiz, Sinaa St', 2, N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CustomersImage\Amr.png'); -- 11
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (12, N'NID1006', N'Abdelilah', N'Al-Sameai', NULL, N'Fouad', CAST(N'2008-02-12' AS Date), 0, N'+967 730 784 122', N'a.alsameai@gmail.com', N'Taiz, Bir Basha', 2, N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CustomersImage\Abdelilah.png'); -- 12
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (13, N'NID1007', N'Yahya', N'Al-Bakkari', NULL, N'Saleh', CAST(N'2005-09-30' AS Date), 0, N'+967 779 280 706', N'yahya.bakkari@gmail.com', N'Taiz, Al-Tahrir', 2, N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CustomersImage\Yahya.png'); -- 13
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (14, N'NID1009', N'Alaa', N'abdalkhalaq', NULL, N'Al-Junaid', CAST(N'2006-12-01' AS Date), 0, N'+967 776 055 834', N'alaa.aljunaid@gmail.com', N'Taiz, Al-Osoa', 6, N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CustomersImagee\Alaa.png'); -- 14
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (15, N'NID1038', N'Mohammed', N'Rashad', NULL, N'Al-Naqeeb', CAST(N'2004-01-15' AS Date), 0, N'+967 775 202 281', N'm.rashad@gmail.com', N'Taiz, Main St', 2, N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CustomersImage\MohammedRa.png'); -- 15
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (16, N'NID1040', N'Waleed', N'Al-Nuwaib', NULL, N'Hamid', CAST(N'2003-09-10' AS Date), 0, N'+967 779 123 399', N'waleed.alnuwaib@gmail.com', N'Taiz, Jamal St', 2, N'C:\My Projects - Apps\DVLD Project\DVLD Project\Image\CustomersImage\Waleed.png'); -- 16
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (17, N'NID1041', N'Qais', N'Abdelhamid', NULL, N'Alsabai', CAST(N'2002-03-25' AS Date), 0, N'+967 778 986 889', N'qais.abdelhamid@gmail.com', N'Taiz, Sabir', 2, NULL); -- 17
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (18, N'NID1008', N'Mohammed', N'Al-Sabri', NULL, N'Yahya', CAST(N'2007-08-18' AS Date), 0, N'+967 775 678 764', N'm.alsabri@gmail.com', N'Taiz, Al-Rawdah', 5, NULL); -- 18
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (19, N'NID1010', N'Ahmed', N'Hassan', NULL, N'Ibrahim', CAST(N'2005-06-22' AS Date), 0, N'+967 770 111 222', N'ahmed.hassan@gmail.com', N'Taiz, Main St', 8, NULL); -- 19
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (20, N'NID1011', N'Fatima', N'Al-Ahmadi', NULL, N'Abdullah', CAST(N'2008-01-14' AS Date), 1, N'+967 733 222 333', N'fatima.alahmadi@gmail.com', N'Taiz, Al-Masahed', 9, NULL); -- 20
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (21, N'NID1012', N'Khaled', N'Al-Mansoor', NULL, N'Saeed', CAST(N'2007-05-28' AS Date), 0, N'+967 711 333 444', N'khaled.mansoor@gmail.com', N'Taiz, Al-Masbah', 11, NULL); -- 21
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (22, N'NID1013', N'Aya', N'Al-Qasi', NULL, N'Nabil', CAST(N'2005-10-19' AS Date), 1, N'+967 775 444 555', N'aya.alqasi@gmail.com', N'Sanaa, Hadda St', 3, NULL); -- 22
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (23, N'NID1014', N'Youssef', N'Al-Baidhani', NULL, N'Redhwan', CAST(N'2006-03-08' AS Date), 0, N'+967 738 555 666', N'youssef.b@gmail.com', N'Aden, Crater', 3, NULL); -- 23
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (24, N'NID1015', N'Faris', N'Al-Shameri', NULL, N'Munir', CAST(N'2007-09-17' AS Date), 0, N'+967 712 666 777', N'faris.shameri@gmail.com', N'Taiz, Al-Nasser', 2, NULL); -- 24
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (25, N'NID1016', N'Reem', N'Al-Maqtari', NULL, N'Tawfiq', CAST(N'2008-04-23' AS Date), 1, N'+967 777 777 888', N'reem.m@gmail.com', N'Taiz, Al-Kifah', 5, NULL); -- 25
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (26, N'NID1017', N'Bilal', N'Al-Sharabi', NULL, N'Rashid', CAST(N'2005-08-04' AS Date), 0, N'+967 735 888 999', N'bilal.sharabi@gmail.com', N'Taiz, Al-Amodi', 2, NULL); -- 26
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (27, N'NID1018', N'Mariam', N'Al-Sharjabi', NULL, N'Sultan', CAST(N'2006-01-15' AS Date), 1, N'+967 714 999 000', N'mariam.s@gmail.com', N'Taiz, Al-Ghurabi', 4, NULL); -- 27
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (28, N'NID1019', N'Osama', N'Al-Wafi', NULL, N'Ameen', CAST(N'2007-11-09' AS Date), 0, N'+967 773 123 456', N'osama.alwafi@gmail.com', N'Taiz, Al-Kausar', 2, NULL); -- 28
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (29, N'NID1020', N'Sara', N'Al-Haj', NULL, N'Yahya', CAST(N'2004-05-18' AS Date), 1, N'+967 734 567 890', N'sara.haj@gmail.com', N'Sanaa, Sixty St', 1, NULL); -- 29
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (30, N'NID1021', N'Nasser', N'Al-Adeemi', NULL, N'Qassem', CAST(N'2003-09-12' AS Date), 0, N'+967 711 456 789', N'nasser.adeemi@gmail.com', N'Taiz, Al-Turbah', 2, NULL); -- 30
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (31, N'NID1022', N'Amal', N'Al-Zubairi', NULL, N'Mohammed', CAST(N'2006-02-28' AS Date), 1, N'+967 772 345 678', N'amal.zubairi@gmail.com', N'Sanaa, Zubairi St', 1, NULL); -- 31
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (32, N'NID1023', N'Hamzah', N'Al-Silwi', NULL, N'Ali', CAST(N'2005-07-07' AS Date), 0, N'+967 736 789 012', N'hamzah.silwi@gmail.com', N'Taiz, Al-Silw', 2, NULL); -- 32
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (33, N'NID1024', N'Noor', N'Al-Absi', NULL, N'Salem', CAST(N'2007-12-19' AS Date), 1, N'+967 715 890 123', N'noor.absi@gmail.com', N'Aden, Khormaksar', 3, NULL); -- 33
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (34, N'NID1025', N'Waleed', N'Al-Khadher', NULL, N'Naji', CAST(N'2004-10-30' AS Date), 0, N'+967 771 901 234', N'waleed.k@gmail.com', N'Taiz, Al-Hawban', 2, NULL); -- 34
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (35, N'NID1026', N'Yasmine', N'Al-Ansi', NULL, N'Khaled', CAST(N'2008-03-14' AS Date), 1, N'+967 737 012 345', N'yasmine.ansi@gmail.com', N'Sanaa, Al-Tahrir', 1, NULL); -- 35
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (36, N'NID1027', N'Marwan', N'Al-Thobhani', NULL, N'Ahmed', CAST(N'2003-11-05' AS Date), 0, N'+967 716 123 456', N'marwan.th@gmail.com', N'Taiz, Al-Masbah', 2, NULL); -- 36
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (37, N'NID1028', N'Mona', N'Al-Qubati', NULL, N'Fahd', CAST(N'2005-04-22' AS Date), 1, N'+967 774 234 567', N'mona.qubati@gmail.com', N'Aden, Maala', 3, NULL); -- 37
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (38, N'NID1029', N'Ibrahim', N'Al-Ameri', NULL, N'Saeed', CAST(N'2006-08-11' AS Date), 0, N'+967 738 345 678', N'ibrahim.ameri@gmail.com', N'Taiz, Sinaa St', 2, NULL); -- 38
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (39, N'NID1030', N'Rania', N'Al-Kawkabani', NULL, N'Hassan', CAST(N'2007-01-03' AS Date), 1, N'+967 717 456 789', N'rania.k@gmail.com', N'Sanaa, Old City', 1, NULL); -- 39
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (40, N'NID1031', N'Sultan', N'Al-Sharabi', NULL, N'Mahmoud', CAST(N'2004-06-25' AS Date), 0, N'+967 775 567 890', N'sultan.s@gmail.com', N'Taiz, Jamal St', 2, NULL); -- 40
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (41, N'NID1032', N'Hoda', N'Al-Rimi', NULL, N'Ali', CAST(N'2008-09-15' AS Date), 1, N'+967 739 678 901', N'hoda.rimi@gmail.com', N'Taiz, Bir Basha', 2, NULL); -- 41
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (42, N'NID1033', N'Bassem', N'Al-Odaini', NULL, N'Taha', CAST(N'2005-12-08' AS Date), 0, N'+967 718 789 012', N'bassem.o@gmail.com', N'Taiz, Al-Udayn', 2, NULL); -- 42
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (43, N'NID1034', N'Laila', N'Al-Maswari', NULL, N'Saleh', CAST(N'2006-07-17' AS Date), 1, N'+967 776 890 123', N'laila.m@gmail.com', N'Sanaa, Hadda', 1, NULL); -- 43
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (44, N'NID1035', N'Ziad', N'Al-Ahdal', NULL, N'Omar', CAST(N'2003-03-29' AS Date), 0, N'+967 731 901 234', N'ziad.ahdal@gmail.com', N'Hodeidah, Main St', 4, NULL); -- 44
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (45, N'NID1036', N'Dalia', N'Al-Yousifi', NULL, N'Nasr', CAST(N'2007-05-10' AS Date), 1, N'+967 712 012 345', N'dalia.y@gmail.com', N'Taiz, Al-Rawdah', 2, NULL); -- 45
INSERT [dbo].[People] ([PersonID], [NationalID], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Phone], [Email], [Address], [NationalityCountryID], [ImagePath]) VALUES (46, N'NID1037', N'Majed', N'Al-Sharabi', NULL, N'Anwar', CAST(N'2004-11-21' AS Date), 0, N'+967 777 123 999', N'majed.s@gmail.com', N'Taiz, Al-Masbah', 2, NULL); -- 46

SET IDENTITY_INSERT [dbo].[People] OFF;
GO
SET IDENTITY_INSERT [dbo].[TestAppointments] ON 

INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (1, 1, 1, CAST(N'2026-01-12T09:00:00.000' AS DateTime), 10.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (2, 2, 1, CAST(N'2026-01-20T10:00:00.000' AS DateTime), 20.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (3, 1, 2, CAST(N'2026-01-17T11:00:00.000' AS DateTime), 10.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (4, 2, 2, CAST(N'2026-01-22T10:30:00.000' AS DateTime), 20.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (5, 3, 2, CAST(N'2026-01-30T09:00:00.000' AS DateTime), 30.0000, 2, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (6, 3, 2, CAST(N'2026-02-08T10:00:00.000' AS DateTime), 30.0000, 2, 1, 7)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (7, 1, 3, CAST(N'2026-02-05T10:00:00.000' AS DateTime), 10.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (8, 2, 3, CAST(N'2026-02-12T11:00:00.000' AS DateTime), 20.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (9, 3, 3, CAST(N'2026-02-19T09:30:00.000' AS DateTime), 30.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (10, 1, 4, CAST(N'2026-02-12T09:00:00.000' AS DateTime), 10.0000, 2, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (11, 1, 5, CAST(N'2026-03-05T08:30:00.000' AS DateTime), 10.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (12, 1, 6, CAST(N'2026-03-15T09:00:00.000' AS DateTime), 10.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (13, 2, 6, CAST(N'2026-03-22T10:30:00.000' AS DateTime), 20.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (14, 3, 6, CAST(N'2026-03-29T11:00:00.000' AS DateTime), 30.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (15, 3, 1, CAST(N'2026-11-23T03:58:19.000' AS DateTime), 30.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (16, 1, 7, CAST(N'2026-11-23T09:28:39.557' AS DateTime), 10.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (17, 2, 7, CAST(N'2026-11-24T09:29:05.000' AS DateTime), 20.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (18, 3, 7, CAST(N'2026-11-25T09:29:26.000' AS DateTime), 30.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (19, 3, 7, CAST(N'2026-11-23T09:29:56.377' AS DateTime), 30.0000, 1, 1, 13)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (20, 1, 9, CAST(N'2026-11-09T16:07:19.000' AS DateTime), 10.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (21, 2, 9, CAST(N'2026-11-10T16:07:47.000' AS DateTime), 20.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (22, 3, 9, CAST(N'2026-11-26T16:08:15.000' AS DateTime), 30.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (23, 1, 11, CAST(N'2026-11-17T16:21:06.000' AS DateTime), 10.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (24, 2, 11, CAST(N'2026-11-17T16:21:33.000' AS DateTime), 20.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (25, 3, 11, CAST(N'2026-11-16T16:21:55.000' AS DateTime), 30.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (26, 1, 12, CAST(N'2026-11-17T21:51:14.000' AS DateTime), 10.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (27, 2, 12, CAST(N'2026-11-28T21:51:39.100' AS DateTime), 20.0000, 1, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (28, 3, 12, CAST(N'2026-11-28T21:52:02.723' AS DateTime), 30.0000, 1, 1, NULL)
SET IDENTITY_INSERT [dbo].[TestAppointments] OFF
GO
SET IDENTITY_INSERT [dbo].[Tests] ON 

INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (1, 1, 1, N'Passed vision test', 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (2, 3, 1, N'Passed vision test', 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (3, 4, 1, N'Passed theory test', 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (4, 5, 0, N'Failed street driving test', 2)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (5, 7, 1, N'Passed vision test', 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (6, 8, 1, N'Passed theory test', 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (7, 9, 1, N'Passed street driving test', 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (8, 10, 0, N'Failed vision acuity check', 2)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (9, 12, 1, N'Passed vision test', 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (10, 13, 1, N'Passed theory test', 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (11, 14, 1, N'Passed street driving test', 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (12, 6, 1, N'', 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (13, 2, 1, N'', 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (14, 15, 1, N'', 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (15, 16, 1, N'', 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (16, 17, 1, N'', 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (17, 18, 0, N'with glasses', 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (18, 19, 1, N'With Glasses', 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (19, 11, 0, N'', 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (20, 20, 1, N'', 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (21, 21, 1, N'', 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (22, 22, 1, N'', 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (23, 23, 1, N'', 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (24, 24, 1, N'', 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (25, 25, 1, N'', 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (26, 26, 1, N'', 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (27, 27, 1, N'', 1)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (28, 28, 1, N'', 1)
SET IDENTITY_INSERT [dbo].[Tests] OFF
GO
SET IDENTITY_INSERT [dbo].[TestTypes] ON 

INSERT [dbo].[TestTypes] ([TestTypeID], [TestTypeTitle], [TestTypeDescription], [TestTypeFees]) VALUES (1, N'Vision Test', N'Check applicant vision acuity', 10.0000)
INSERT [dbo].[TestTypes] ([TestTypeID], [TestTypeTitle], [TestTypeDescription], [TestTypeFees]) VALUES (2, N'Written Theory Test', N'Traffic rules and signs knowledge', 20.0000)
INSERT [dbo].[TestTypes] ([TestTypeID], [TestTypeTitle], [TestTypeDescription], [TestTypeFees]) VALUES (3, N'Practical Street Test', N'Driving control and road behavior test', 30.0000)
SET IDENTITY_INSERT [dbo].[TestTypes] OFF
GO
-- Users Data

SET IDENTITY_INSERT [dbo].[Users] ON;

INSERT INTO [dbo].[Users] ([UserID], [PersonID], [UserName], [Password], [IsActive]) VALUES (1, 1, N'Oday Al-Naqeeb', N'321321', 1); -- 01

INSERT INTO [dbo].[Users] ([UserID], [PersonID], [UserName], [Password], [IsActive]) VALUES (2, 7, N'Salah', N'123456', 0); -- 02

INSERT INTO [dbo].[Users] ([UserID], [PersonID], [UserName], [Password], [IsActive]) VALUES (3, 8, N'LailaM', N'123123', 1); -- 03

INSERT INTO [dbo].[Users] ([UserID], [PersonID], [UserName], [Password], [IsActive]) VALUES (4, 1, N'Admin', N'123', 1); -- 04

SET IDENTITY_INSERT [dbo].[Users] OFF;

GO

USE DVLD_DBM;
GO

 