CREATE TABLE [dbo].[Permissions]
(
	[Id] INT IDENTITY (1, 1) NOT NULL,
    [Name]            NVARCHAR(50) NOT NULL UNIQUE,
    [Description]     NVARCHAR(300) NOT NULL,
    [PermissionType]  INT NOT NULL,
	[Item]            NVARCHAR(50) NULL, 
	[Value]           NVARCHAR(50) NULL, 
    [CreateDate]      DATETIME  NULL,
    CONSTRAINT [PK_Permissions] PRIMARY KEY CLUSTERED ([Id] ASC),
	CONSTRAINT [FK_Permissions_PermissionTypes] FOREIGN KEY ([PermissionType]) REFERENCES [PermissionTypes] ([Id]) ON DELETE No Action ON UPDATE No Action,
)
