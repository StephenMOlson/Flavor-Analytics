/****** Object:  Schema [FA]    Script Date: 6/15/2026 9:56:45 PM ******/
CREATE SCHEMA [FA]
GO
/****** Object:  Table [FA].[Categories]    Script Date: 6/15/2026 9:56:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [FA].[Categories](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [FA].[Ingredients]    Script Date: 6/15/2026 9:56:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [FA].[Ingredients](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[RecipeId] [int] NOT NULL,
	[UnitId] [int] NOT NULL,
	[Name] [nvarchar](200) NOT NULL,
	[Quantity] [decimal](18, 4) NOT NULL,
	[Notes] [nvarchar](500) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [FA].[Instructions]    Script Date: 6/15/2026 9:56:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [FA].[Instructions](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[RecipeId] [int] NOT NULL,
	[StepNumber] [int] NOT NULL,
	[Description] [nvarchar](max) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [FA].[RecipeCategories]    Script Date: 6/15/2026 9:56:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [FA].[RecipeCategories](
	[RecipeId] [int] NOT NULL,
	[CategoryId] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[RecipeId] ASC,
	[CategoryId] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [FA].[Recipes]    Script Date: 6/15/2026 9:56:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [FA].[Recipes](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](200) NOT NULL,
	[Description] [nvarchar](1000) NULL,
	[Servings] [int] NOT NULL,
	[ServingSize] [nvarchar](50) NULL,
	[PrepTimeMinutes] [int] NOT NULL,
	[CookTimeMinutes] [int] NOT NULL,
	[Notes] [nvarchar](max) NULL,
	[DateCreated] [datetimeoffset](7) NOT NULL,
	[ImageUrl] [nvarchar](500) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [FA].[Units]    Script Date: 6/15/2026 9:56:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [FA].[Units](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](50) NOT NULL,
	[Abbreviation] [nvarchar](10) NOT NULL,
	[ConversionFactorToBase] [decimal](18, 4) NOT NULL,
	[UnitTypeId] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [FA].[UnitTypes]    Script Date: 6/15/2026 9:56:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [FA].[UnitTypes](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](50) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[Name] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [FA].[Recipes] ADD  DEFAULT ((1)) FOR [Servings]
GO
ALTER TABLE [FA].[Recipes] ADD  DEFAULT ((0)) FOR [PrepTimeMinutes]
GO
ALTER TABLE [FA].[Recipes] ADD  DEFAULT ((0)) FOR [CookTimeMinutes]
GO
ALTER TABLE [FA].[Recipes] ADD  DEFAULT (sysdatetimeoffset()) FOR [DateCreated]
GO
ALTER TABLE [FA].[Units] ADD  DEFAULT ((1.0)) FOR [ConversionFactorToBase]
GO
ALTER TABLE [FA].[Units] ADD  DEFAULT ((1)) FOR [UnitTypeId]
GO
ALTER TABLE [FA].[Ingredients]  WITH CHECK ADD  CONSTRAINT [FK_FA_Ingredients_Recipes] FOREIGN KEY([RecipeId])
REFERENCES [FA].[Recipes] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [FA].[Ingredients] CHECK CONSTRAINT [FK_FA_Ingredients_Recipes]
GO
ALTER TABLE [FA].[Ingredients]  WITH CHECK ADD  CONSTRAINT [FK_FA_Ingredients_Units] FOREIGN KEY([UnitId])
REFERENCES [FA].[Units] ([Id])
GO
ALTER TABLE [FA].[Ingredients] CHECK CONSTRAINT [FK_FA_Ingredients_Units]
GO
ALTER TABLE [FA].[Instructions]  WITH CHECK ADD  CONSTRAINT [FK_FA_Instructions_Recipes] FOREIGN KEY([RecipeId])
REFERENCES [FA].[Recipes] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [FA].[Instructions] CHECK CONSTRAINT [FK_FA_Instructions_Recipes]
GO
ALTER TABLE [FA].[RecipeCategories]  WITH CHECK ADD  CONSTRAINT [FK_FA_RecipeCategories_Categories] FOREIGN KEY([CategoryId])
REFERENCES [FA].[Categories] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [FA].[RecipeCategories] CHECK CONSTRAINT [FK_FA_RecipeCategories_Categories]
GO
ALTER TABLE [FA].[RecipeCategories]  WITH CHECK ADD  CONSTRAINT [FK_FA_RecipeCategories_Recipes] FOREIGN KEY([RecipeId])
REFERENCES [FA].[Recipes] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [FA].[RecipeCategories] CHECK CONSTRAINT [FK_FA_RecipeCategories_Recipes]
GO
ALTER TABLE [FA].[Units]  WITH CHECK ADD  CONSTRAINT [FK_Units_UnitTypes] FOREIGN KEY([UnitTypeId])
REFERENCES [FA].[UnitTypes] ([Id])
GO
ALTER TABLE [FA].[Units] CHECK CONSTRAINT [FK_Units_UnitTypes]
GO
