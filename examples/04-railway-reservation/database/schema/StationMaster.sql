USE [RailwaysReservationSystem]
GO

/****** Object:  Table [dbo].[StationMaster]    Script Date: 5/21/2026 2:28:34 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[StationMaster](
	[StationId] [int] NOT NULL,
	[StationName] [varchar](50) NOT NULL,
	[StationNumber] [varchar](50) NOT NULL,
	[StationLocation] [varchar](50) NOT NULL,
	[StationIdDet] [xml] NOT NULL,
 CONSTRAINT [PK_StationMaster] PRIMARY KEY CLUSTERED 
(
	[StationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

