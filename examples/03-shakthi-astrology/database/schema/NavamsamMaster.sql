USE [ShakthiJothidam]
GO

/****** Object:  Table [dbo].[NavamsamMaster]    Script Date: 4/26/2026 10:58:07 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[NavamsamMaster](
	[CustomerId] [varchar](50) NOT NULL,
	[HouseNo] [int] NOT NULL,
	[Suriyan] [bit] NOT NULL,
	[Budhan] [bit] NOT NULL,
	[Sukiran] [bit] NOT NULL,
	[Chandiran] [bit] NOT NULL,
	[Chevvai] [bit] NOT NULL,
	[Guru] [bit] NOT NULL,
	[Sani] [bit] NOT NULL,
	[Rahu] [bit] NOT NULL,
	[Ketu] [bit] NOT NULL,
	[Lagnam] [bit] NOT NULL,
 CONSTRAINT [PK_AmsamMaster] PRIMARY KEY CLUSTERED 
(
	[CustomerId] ASC,
	[HouseNo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[NavamsamMaster] ADD  DEFAULT ((0)) FOR [Suriyan]
GO

ALTER TABLE [dbo].[NavamsamMaster] ADD  DEFAULT ((0)) FOR [Budhan]
GO

ALTER TABLE [dbo].[NavamsamMaster] ADD  DEFAULT ((0)) FOR [Sukiran]
GO

ALTER TABLE [dbo].[NavamsamMaster] ADD  DEFAULT ((0)) FOR [Chandiran]
GO

ALTER TABLE [dbo].[NavamsamMaster] ADD  DEFAULT ((0)) FOR [Chevvai]
GO

ALTER TABLE [dbo].[NavamsamMaster] ADD  DEFAULT ((0)) FOR [Guru]
GO

ALTER TABLE [dbo].[NavamsamMaster] ADD  DEFAULT ((0)) FOR [Sani]
GO

ALTER TABLE [dbo].[NavamsamMaster] ADD  DEFAULT ((0)) FOR [Rahu]
GO

ALTER TABLE [dbo].[NavamsamMaster] ADD  DEFAULT ((0)) FOR [Ketu]
GO

ALTER TABLE [dbo].[NavamsamMaster] ADD  DEFAULT ((0)) FOR [Lagnam]
GO

ALTER TABLE [dbo].[NavamsamMaster]  WITH CHECK ADD FOREIGN KEY([CustomerId])
REFERENCES [dbo].[CustomerMaster] ([CustomerId])
GO


