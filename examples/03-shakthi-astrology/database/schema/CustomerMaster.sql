USE [ShakthiJothidam]
GO

/****** Object:  Table [dbo].[CustomerMaster]    Script Date: 4/26/2026 10:57:53 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[CustomerMaster](
	[CustomerId] [varchar](50) NOT NULL,
	[CustomerName] [varchar](50) NOT NULL,
	[EnableDisableCustomer] [bit] NOT NULL,
	[EnableDateOfBirth] [bit] NOT NULL,
	[ApplicationNo] [varchar](50) NULL,
	[DateOfRegistration] [date] NOT NULL,
	[Gender] [varchar](50) NOT NULL,
	[Address] [varchar](max) NOT NULL,
	[MobileNo] [varchar](50) NOT NULL,
	[BirthDate] [date] NOT NULL,
	[MarriageDate] [date] NOT NULL,
	[HourOfBirth] [varchar](50) NOT NULL,
	[MinOfBirth] [varchar](50) NOT NULL,
	[AMOrPM] [varchar](50) NOT NULL,
	[TimeOfBirth] [time](7) NOT NULL,
	[PlaceOfBirth] [varchar](50) NOT NULL,
	[MarriedOrUnmarried] [varchar](50) NOT NULL,
	[FatherName] [varchar](50) NOT NULL,
	[HusbandName] [varchar](50) NOT NULL,
	[MotherName] [varchar](50) NOT NULL,
	[Rasi] [varchar](50) NOT NULL,
	[Star] [varchar](50) NOT NULL,
	[Padam] [varchar](50) NOT NULL,
	[Lagnam] [varchar](50) NOT NULL,
	[CurrentDasa] [varchar](50) NOT NULL,
	[EmailAddress] [varchar](50) NOT NULL,
	[Note] [varchar](max) NOT NULL,
	[PlaceOfConsultation] [varchar](50) NOT NULL,
	[DasaBalancePlanet] [varchar](50) NOT NULL,
	[DasaBalanceYear] [varchar](50) NOT NULL,
	[DasaBalanceMonth] [varchar](50) NOT NULL,
	[DasaBalanceDays] [varchar](50) NOT NULL,
	[ScannedCopyPath] [varchar](max) NULL,
	[CustomerIdGenerated] [bigint] NOT NULL,
 CONSTRAINT [PK_CustomerMaster] PRIMARY KEY CLUSTERED 
(
	[CustomerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UK_CUSTOMERIDGENERATED] UNIQUE NONCLUSTERED 
(
	[CustomerIdGenerated] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

ALTER TABLE [dbo].[CustomerMaster] ADD  DEFAULT ((1)) FOR [CustomerIdGenerated]
GO


