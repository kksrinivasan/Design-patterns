USE [BachFlowerXMLDB]
GO

/****** Object:  Table [dbo].[PATIENTMASTER1]    Script Date: 29-11-2025 18:01:40 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[PATIENTMASTER1](
	[PatientId] [bigint] NOT NULL,
	[PatientName] [varchar](max) NOT NULL,
	[ConsultedDate1] [date] NOT NULL,
	[Symptoms] [varchar](max) NOT NULL,
	[Diagnosis] [varchar](max) NOT NULL,
	[SuggestedMedicines] [varchar](max) NOT NULL,
	[IsDeleted] [bit] NULL,
	[DoctorsName] [varchar](max) NULL,
	[PatientMedicine1] [xml] NULL,
	[DoctorId] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[PatientId] ASC,
	[DoctorId] ASC,
	[ConsultedDate1] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

