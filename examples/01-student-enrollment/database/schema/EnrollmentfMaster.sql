USE [StudentEnrollment]
GO

/****** Object:  Table [dbo].[EnrollmentMaster]    Script Date: 4/26/2026 11:39:13 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[EnrollmentMaster](
	[EnrollmentId] [int] NOT NULL,
	[StudentId] [int] NOT NULL,
	[StudentName] [varchar](255) NULL,
	[SubjectCode] [int] NOT NULL,
	[SubjectName] [varchar](255) NULL,
	[FacultyId] [int] NOT NULL,
	[FacultyName] [varchar](255) NULL,
	[EnrollmentIdDet] [xml] NOT NULL,
	[SecuredMarks] [int] NULL,
	[TotalMarks] [int] NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


