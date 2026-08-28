USE [RailwaysReservationSystem]
GO

/****** Object:  Table [dbo].[TrainStationRelation]    Script Date: 5/21/2026 2:30:23 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[TrainStationRelation](
	[TrainId] [int] NOT NULL,
	[StationId] [int] NOT NULL,
	[TrainName] [varchar](50) NOT NULL,
	[StationName] [varchar](50) NOT NULL,
	[StationNumber] [varchar](50) NOT NULL,
	[StationLocation] [varchar](50) NOT NULL,
	[TrainStationIdDet] [xml] NOT NULL,
 CONSTRAINT [PK_TrainStationLocaton] PRIMARY KEY CLUSTERED 
(
	[TrainId] ASC,
	[StationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

