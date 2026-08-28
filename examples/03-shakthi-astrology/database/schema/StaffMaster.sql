USE [ShakthiJothidam]
GO

/****** Object:  Table [dbo].[StaffMaster]    Script Date: 4/26/2026 10:58:50 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[StaffMaster](
	[StaffId] [varchar](50) NOT NULL,
	[StaffIdGenerated] [bigint] NOT NULL,
	[StaffName] [varchar](max) NOT NULL,
	[FatherOrSpouseName] [varchar](max) NULL,
	[Address] [varchar](max) NULL,
	[MobileNo] [varchar](50) NULL,
	[PhoneNo] [varchar](50) NULL,
	[StaffNo] [varchar](50) NULL,
	[Status] [varchar](50) NULL,
	[EmailId] [varchar](50) NULL,
	[DateOfJoin] [date] NULL,
	[DateOfLeaving] [date] NULL,
	[LoginId] [varchar](50) NULL,
	[LoginPassword] [varchar](50) NULL,
 CONSTRAINT [PK_tblStaffMaster] PRIMARY KEY CLUSTERED 
(
	[StaffId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UK_StaffIdGenerated] UNIQUE NONCLUSTERED 
(
	[StaffIdGenerated] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UK_StaffNo] UNIQUE NONCLUSTERED 
(
	[StaffNo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


