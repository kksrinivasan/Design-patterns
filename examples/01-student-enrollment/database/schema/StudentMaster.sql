USE [StudentEnrollment]
GO

/****** Object:  Table [dbo].[StudentMaster]    Script Date: 4/26/2026 11:39:05 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[StudentMaster](
	[StudentId] [int] NOT NULL,
	[StudentAge] [int] NOT NULL,
	[StudentName] [varchar](max) NOT NULL,
	[Gender] [varchar](max) NOT NULL,
	[DateOfBirth] [date] NOT NULL,
	[CourseEnrolled] [varchar](max) NOT NULL,
	[IsDeleted] [bit] NULL,
 CONSTRAINT [PK_StudentMaster] PRIMARY KEY CLUSTERED 
(
	[StudentId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


