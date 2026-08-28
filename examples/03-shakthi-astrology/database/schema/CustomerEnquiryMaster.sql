USE [ShakthiJothidam]
GO

/****** Object:  Table [dbo].[CustomerEnquiryMaster]    Script Date: 4/26/2026 10:57:41 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[CustomerEnquiryMaster](
	[CustomerId] [varchar](50) NOT NULL,
	[EnquiryId] [varchar](50) NOT NULL,
	[DateOfConsultaion] [date] NOT NULL,
	[HourOfConsultation] [varchar](50) NOT NULL,
	[MinOfConsultation] [varchar](50) NOT NULL,
	[AMOrPM] [varchar](50) NOT NULL,
	[TimeOfConsultation] [time](7) NOT NULL,
	[EnquiryClassification] [varchar](50) NOT NULL,
	[RemediesPrescribed] [varchar](max) NOT NULL,
	[OtherComments] [varchar](max) NOT NULL,
	[EnquiryIdGenerated] [bigint] NOT NULL,
 CONSTRAINT [PK_CustomerEnquiryMaster] PRIMARY KEY CLUSTERED 
(
	[CustomerId] ASC,
	[EnquiryId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UK_ENQUIRYIDGENERATED] UNIQUE NONCLUSTERED 
(
	[EnquiryIdGenerated] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

ALTER TABLE [dbo].[CustomerEnquiryMaster] ADD  DEFAULT ((1)) FOR [EnquiryIdGenerated]
GO

ALTER TABLE [dbo].[CustomerEnquiryMaster]  WITH CHECK ADD FOREIGN KEY([CustomerId])
REFERENCES [dbo].[CustomerMaster] ([CustomerId])
GO


