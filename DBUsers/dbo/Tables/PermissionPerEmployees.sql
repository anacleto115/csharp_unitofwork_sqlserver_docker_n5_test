CREATE TABLE [dbo].[PermissionPerEmployees]
(
	[Id]              INT IDENTITY (1, 1) NOT NULL,
	[Permission]	  INT NOT NULL,
	[Employee]		  INT NOT NULL,
    [CreateDate]      DATETIME  NULL,
    CONSTRAINT [PK_PermissionPerEmployees] PRIMARY KEY CLUSTERED ([Id] ASC),
	CONSTRAINT [FK_PermissionPerEmployees_Permissions] FOREIGN KEY ([Permission]) REFERENCES [Permissions] ([Id]) ON DELETE No Action ON UPDATE No Action,
	CONSTRAINT [FK_PermissionPerEmployees_Employees] FOREIGN KEY ([Employee]) REFERENCES [Employees] ([Id]) ON DELETE No Action ON UPDATE No Action,
)
