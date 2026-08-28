USE [StudentEnrollment]
GO

/****** Object:  Table [dbo].[SubjectFacultyMaster]    Script Date: 4/26/2026 11:39:36 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[SubjectFacultyMaster](
	[FacultyId] [int] NOT NULL,
	[FacultyName] [varchar](max) NULL,
	[Department] [varchar](max) NULL,
	[Designation] [varchar](max) NULL,
	[IsDeleted] [bit] NULL,
 CONSTRAINT [PK_SubjectFacultyMaster] PRIMARY KEY CLUSTERED 
(
	[FacultyId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


