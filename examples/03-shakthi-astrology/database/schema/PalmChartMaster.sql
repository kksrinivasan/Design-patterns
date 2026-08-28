USE [ShakthiJothidam]
GO

/****** Object:  Table [dbo].[PalmChartMaster]    Script Date: 4/26/2026 10:58:18 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[PalmChartMaster](
	[CustomerId] [varchar](50) NOT NULL,
	[Suriyan] [varchar](50) NOT NULL,
	[Budhan] [varchar](50) NOT NULL,
	[Sukiran] [varchar](50) NOT NULL,
	[Chandiran] [varchar](50) NOT NULL,
	[Chevvai] [varchar](50) NOT NULL,
	[Guru] [varchar](50) NOT NULL,
	[Sani] [varchar](50) NOT NULL,
	[Rahu] [varchar](50) NOT NULL,
	[Ketu] [varchar](50) NOT NULL,
 CONSTRAINT [PK_PalmChartMaster] PRIMARY KEY CLUSTERED 
(
	[CustomerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[PalmChartMaster]  WITH CHECK ADD FOREIGN KEY([CustomerId])
REFERENCES [dbo].[CustomerMaster] ([CustomerId])
GO


