USE [RailwaysReservationSystem]
GO

/****** Object:  Table [dbo].[TrainScheduleMaster]    Script Date: 5/21/2026 2:30:00 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[TrainScheduleMaster](
	[TrainName] [varchar](50) NOT NULL,
	[StationName] [varchar](50) NOT NULL,
	[DayOfArrival] [varchar](max) NOT NULL,
	[DayOfDeparture] [varchar](max) NOT NULL,
	[ArrivalTime] [time](7) NOT NULL,
	[DepartureTime] [time](7) NOT NULL,
	[TrainScheduleIdDet] [xml] NOT NULL,
	[TrainId] [int] NOT NULL,
	[StationId] [int] NOT NULL,
 CONSTRAINT [PK_TrainSchedule] PRIMARY KEY CLUSTERED 
(
	[TrainId] ASC,
	[StationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

