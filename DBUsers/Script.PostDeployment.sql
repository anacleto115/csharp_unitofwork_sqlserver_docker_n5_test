--INSERTS FOR [PermissionTypes]
IF NOT EXISTS (SELECT 1 FROM [PermissionTypes] WHERE [Name] = 'Pages')
BEGIN
	INSERT INTO [PermissionTypes] ([Name], [Value], [CreateDate])
	VALUES ('Pages', 'Presentation', GETDATE());
END

IF NOT EXISTS (SELECT 1 FROM [PermissionTypes] WHERE [Name] = 'UserControls')
BEGIN
	INSERT INTO [PermissionTypes] ([Name], [Value], [CreateDate])
	VALUES ('UserControls', 'Presentation', GETDATE());
END

IF NOT EXISTS (SELECT 1 FROM [PermissionTypes] WHERE [Name] = 'Button')
BEGIN
	INSERT INTO [PermissionTypes] ([Name], [Value], [CreateDate])
	VALUES ('Button', 'Controller', GETDATE());
END

DECLARE @Type INT;
SET @Type = (SELECT [Id] FROM [PermissionTypes] WHERE [Name] = 'Pages');

--INSERTS FOR [Permissions]
IF NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [Name] = 'Employees-Page')
BEGIN
	INSERT INTO [Permissions] ([Name], [Description], [PermissionType], [Item], [Value], [CreateDate])
	VALUES ('Employees-Page', 'Web-Proyect', @Type, 'Menu', NULL, GETDATE());
END

IF NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [Name] = 'Permissions-Page')
BEGIN
	INSERT INTO [Permissions] ([Name], [Description], [PermissionType], [Item], [Value], [CreateDate])
	VALUES ('Permissions-Page', 'Web-Proyect', @Type, 'Menu', NULL, GETDATE());
END

IF NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [Name] = 'PermissionPerEmployees-Page')
BEGIN
	INSERT INTO [Permissions] ([Name], [Description], [PermissionType], [Item], [Value], [CreateDate])
	VALUES ('PermissionPerEmployees-Page', 'Web-Proyect', 1, 'Menu', NULL, GETDATE());
END

--INSERTS FOR [Employees]
IF NOT EXISTS (SELECT 1 FROM [Employees] WHERE [SSN] = '456456456')
BEGIN
	INSERT INTO [Employees] ([SSN], [FirstName], [MiddleName], [LastName], [FamilyName], [Email], [Password], [CreateDate])
	VALUES ('456456456', 'Andres', NULL, 'Lopez', NULL, 'AndresLopez@email.com', 'HJgdvn654z+dfs54_', GETDATE());
END

IF NOT EXISTS (SELECT 1 FROM [Employees] WHERE [SSN] = '1035757524')
BEGIN
	INSERT INTO [Employees] ([SSN], [FirstName], [MiddleName], [LastName], [FamilyName], [Email], [Password], [CreateDate])
	VALUES ('1035757524', 'Victor', NULL, 'Navas', NULL, 'VictorNavas@email.com', 'BNVB511+*2cvc2_vf', GETDATE());
END

DECLARE @Employee INT;
DECLARE @Permission INT;
SET @Employee = (SELECT [Id] FROM [Employees] WHERE [SSN] = '456456456');
SET @Permission = (SELECT [Id] FROM [Permissions] WHERE [Name] = 'Employees-Page');

IF NOT EXISTS (SELECT 1 FROM [PermissionPerEmployees] 
			   WHERE [Employee] = @Employee AND [Permission] = @Permission)
BEGIN
	INSERT INTO [PermissionPerEmployees] ([Permission], [Employee], [CreateDate])
	VALUES (@Permission, @Employee, GETDATE());
END

SET @Permission = (SELECT [Id] FROM [Permissions] WHERE [Name] = 'Permissions-Page');
IF NOT EXISTS (SELECT 1 FROM [PermissionPerEmployees] 
			   WHERE [Employee] = @Employee AND [Permission] = @Permission)
BEGIN
	INSERT INTO [PermissionPerEmployees] ([Permission], [Employee], [CreateDate])
	VALUES (@Permission, @Employee, GETDATE());
END

SET @Permission = (SELECT [Id] FROM [Permissions] WHERE [Name] = 'PermissionPerEmployees-Page');

IF NOT EXISTS (SELECT 1 FROM [PermissionPerEmployees] 
			   WHERE [Employee] = @Employee AND [Permission] = @Permission)
BEGIN
	INSERT INTO [PermissionPerEmployees] ([Permission], [Employee], [CreateDate])
	VALUES (@Permission, @Employee, GETDATE());
END

SET @Employee = (SELECT [Id] FROM [Employees] WHERE [SSN] = '1035757524');
SET @Permission = (SELECT [Id] FROM [Permissions] WHERE [Name] = 'Employees-Page');

IF NOT EXISTS (SELECT 1 FROM [PermissionPerEmployees] 
			   WHERE [Employee] = @Employee AND [Permission] = @Permission)
BEGIN
	INSERT INTO [PermissionPerEmployees] ([Permission], [Employee], [CreateDate])
	VALUES (@Permission, @Employee, GETDATE());
END

SET @Permission = (SELECT [Id] FROM [Permissions] WHERE [Name] = 'Permissions-Page');
IF NOT EXISTS (SELECT 1 FROM [PermissionPerEmployees] 
			   WHERE [Employee] = @Employee AND [Permission] = @Permission)
BEGIN
	INSERT INTO [PermissionPerEmployees] ([Permission], [Employee], [CreateDate])
	VALUES (@Permission, @Employee, GETDATE());
END