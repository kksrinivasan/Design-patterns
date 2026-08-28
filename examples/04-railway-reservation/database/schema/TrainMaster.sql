USE [RailwaysReservationSystem]
GO

/****** Object:  Table [dbo].[TrainMaster]    Script Date: 5/21/2026 2:29:33 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[TrainMaster](
	[TrainId] [int] NOT NULL,
	[TrainNumber] [varchar](50) NOT NULL,
	[TrainName] [varchar](max) NOT NULL,
	[SourceStation] [varchar](max) NOT NULL,
	[DestinationStation] [varchar](max) NOT NULL,
	[TrainIdDet] [xml] NOT NULL,
 CONSTRAINT [PK_TrainMaster] PRIMARY KEY CLUSTERED 
(
	[TrainId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

