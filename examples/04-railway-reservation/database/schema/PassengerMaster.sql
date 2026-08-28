USE [RailwaysReservationSystem]
GO

/****** Object:  Table [dbo].[PassengerMaster]    Script Date: 5/21/2026 2:27:47 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[PassengerMaster](
	[PassengerId] [int] NOT NULL,
	[PassengerName] [varchar](max) NOT NULL,
	[Age] [int] NOT NULL,
	[Address] [varchar](max) NOT NULL,
	[PassengerIdDet] [xml] NULL,
 CONSTRAINT [PK_PassenegerMaster] PRIMARY KEY CLUSTERED 
(
	[PassengerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

