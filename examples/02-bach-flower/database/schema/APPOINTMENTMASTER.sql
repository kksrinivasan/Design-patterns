USE [BachFlowerXMLDB]
GO

/****** Object:  Table [dbo].[APPOINTMENTMASTER]    Script Date: 29-11-2025 18:00:55 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[APPOINTMENTMASTER](
	[AppointmentId] [bigint] NOT NULL,
	[DoctorsName] [varchar](max) NOT NULL,
	[AppointmentSlot] [varchar](max) NOT NULL,
	[DoctorFees] [money] NOT NULL,
	[AppointmentDate] [date] NOT NULL,
	[PatientName] [varchar](max) NULL,
	[IsDeleted] [bit] NULL,
 CONSTRAINT [PK_APPOINTMENTMASTER] PRIMARY KEY CLUSTERED 
(
	[AppointmentId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

