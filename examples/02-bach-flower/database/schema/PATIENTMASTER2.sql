USE [BachFlowerXMLDB]
GO

/****** Object:  Table [dbo].[PATIENTMASTER2]    Script Date: 29-11-2025 18:02:03 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[PATIENTMASTER2](
	[PatientId] [bigint] NOT NULL,
	[PatientName] [varchar](max) NOT NULL,
	[ConsultedDate2] [date] NOT NULL,
	[Symptoms] [varchar](max) NOT NULL,
	[Diagnosis] [varchar](max) NOT NULL,
	[SuggestedMedicines] [varchar](max) NOT NULL,
	[IsDeleted] [bit] NULL,
	[DoctorsName] [varchar](max) NULL,
	[PatientMedicine2] [xml] NULL,
	[DoctorId] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[PatientId] ASC,
	[DoctorId] ASC,
	[ConsultedDate2] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

