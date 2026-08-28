USE [BachFlowerXMLDB]
GO

/****** Object:  Table [dbo].[DOCTORMASTER]    Script Date: 29-11-2025 18:01:19 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[DOCTORMASTER](
	[DoctorId] [bigint] NOT NULL,
	[DoctorName] [varchar](max) NOT NULL,
	[ConsultingSlot] [xml] NULL,
	[Specialization] [varchar](max) NOT NULL,
	[ConsultingDate] [date] NOT NULL,
	[IsDeleted] [bit] NULL,
 CONSTRAINT [PK_DoctorMaster_CompositeKey] PRIMARY KEY CLUSTERED 
(
	[DoctorId] ASC,
	[ConsultingDate] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

