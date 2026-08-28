USE [StudentEnrollment]
GO

/****** Object:  Table [dbo].[SubjectCodeMaster]    Script Date: 4/26/2026 11:39:27 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[SubjectCodeMaster](
	[SubjectCode] [int] NOT NULL,
	[SubjectName] [varchar](max) NOT NULL,
	[SubjectDescription] [varchar](max) NULL,
	[FacultyId] [int] NULL,
	[FacultyName] [varchar](max) NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

ALTER TABLE [dbo].[SubjectCodeMaster]  WITH CHECK ADD  CONSTRAINT [FK_SubjectCode] FOREIGN KEY([FacultyId])
REFERENCES [dbo].[SubjectFacultyMaster] ([FacultyId])
GO

ALTER TABLE [dbo].[SubjectCodeMaster] CHECK CONSTRAINT [FK_SubjectCode]
GO


