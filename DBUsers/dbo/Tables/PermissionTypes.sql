CREATE TABLE [dbo].[PermissionTypes]
(
	[Id] INT IDENTITY (1, 1) NOT NULL,
    [Name]            NVARCHAR(50) NOT NULL UNIQUE,
	[Value]           NVARCHAR(50) NULL, 
    [CreateDate]      DATETIME NULL,
    CONSTRAINT [PK_PermissionTypes] PRIMARY KEY CLUSTERED ([Id] ASC)
)
