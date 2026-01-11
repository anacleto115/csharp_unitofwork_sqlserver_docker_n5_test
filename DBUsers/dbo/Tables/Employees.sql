CREATE TABLE [dbo].[Employees]
(
	[Id]              INT IDENTITY (1, 1) NOT NULL,
    [SSN]             NVARCHAR (15) NOT NULL UNIQUE,
    [FirstName]       NVARCHAR (50) NOT NULL,
    [MiddleName]      NVARCHAR (50) NULL,
    [LastName]        NVARCHAR (50) NOT NULL,
    [FamilyName]      NVARCHAR (50) NULL,
    [Email]           NVARCHAR(100) NOT NULL UNIQUE,
    [Password]        NVARCHAR(300) NOT NULL,
    [CreateDate]      DATETIME  NULL,
    CONSTRAINT [PK_Employees] PRIMARY KEY CLUSTERED ([Id] ASC)
)
