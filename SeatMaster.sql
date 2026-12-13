USE [RailwaysReservationSystem]
GO

ALTER TABLE [dbo].[SeatMaster] DROP CONSTRAINT [DF__SeatMaste__Total__6FE99F9F]
GO

/****** Object:  Table [dbo].[SeatMaster]    Script Date: 12/11/2026 4:30:15 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SeatMaster]') AND type in (N'U'))
DROP TABLE [dbo].[SeatMaster]
GO

/****** Object:  Table [dbo].[SeatMaster]    Script Date: 12/11/2026 4:30:15 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[SeatMaster](
	[AvailableStatus] [varchar](max) NOT NULL,
	[PassengerId] [int] NOT NULL,
	[PassengerName] [varchar](50) NOT NULL,
	[SeatNumber] [varchar](50) NOT NULL,
	[ClassType] [varchar](50) NOT NULL,
	[PerSeatBookingAmount] [money] NOT NULL,
	[BookingId] [varchar](255) NOT NULL,
	[SeatMasterIdDet] [xml] NOT NULL,
	[TotalBookedAmount] [money] NOT NULL,
	[TrainId] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[SeatNumber] ASC,
	[BookingId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

ALTER TABLE [dbo].[SeatMaster] ADD  DEFAULT ((0.00)) FOR [TotalBookedAmount]
GO


