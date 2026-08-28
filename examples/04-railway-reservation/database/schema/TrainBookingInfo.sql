USE [RailwaysReservationSystem]
GO

/****** Object:  Table [dbo].[TrainBookingInfo]    Script Date: 5/21/2026 2:28:57 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[TrainBookingInfo](
	[TrainId] [int] NOT NULL,
	[BookingId] [varchar](50) NOT NULL,
	[TrainName] [varchar](50) NOT NULL,
	[BoardingStationName] [varchar](max) NULL,
	[DestinationStationName] [varchar](max) NOT NULL,
	[UserId] [int] NOT NULL,
	[UserName] [varchar](50) NOT NULL,
	[BookingStatus] [varchar](50) NOT NULL,
	[DateOfJourney] [date] NOT NULL,
	[BookingDate] [date] NOT NULL,
	[TotalBookedAmount] [money] NOT NULL,
	[TrainIdBookingIdDetXML] [xml] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[TrainId] ASC,
	[BookingId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

