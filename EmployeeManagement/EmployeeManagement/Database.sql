IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    CREATE TABLE [Countries] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(100) NOT NULL,
        CONSTRAINT [PK_Countries] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    CREATE TABLE [Departments] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(100) NOT NULL,
        CONSTRAINT [PK_Departments] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    CREATE TABLE [Notifications] (
        [Id] int NOT NULL IDENTITY,
        [EmployeeId] int NOT NULL,
        [EmployeeName] nvarchar(100) NOT NULL,
        [EventType] nvarchar(30) NOT NULL,
        [Channel] nvarchar(50) NOT NULL,
        [Message] nvarchar(500) NOT NULL,
        [Status] nvarchar(20) NOT NULL,
        [Attempts] int NOT NULL,
        [LastError] nvarchar(1000) NULL,
        [IsRead] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT (GETUTCDATE()),
        [SentAt] datetime2 NULL,
        CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    CREATE TABLE [States] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(100) NOT NULL,
        [CountryId] int NOT NULL,
        CONSTRAINT [PK_States] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_States_Countries_CountryId] FOREIGN KEY ([CountryId]) REFERENCES [Countries] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    CREATE TABLE [Cities] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(100) NOT NULL,
        [StateId] int NOT NULL,
        CONSTRAINT [PK_Cities] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Cities_States_StateId] FOREIGN KEY ([StateId]) REFERENCES [States] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    CREATE TABLE [Employees] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(100) NOT NULL,
        [Email] nvarchar(256) NOT NULL,
        [DepartmentId] int NOT NULL,
        [Pincode] nchar(6) NOT NULL,
        [CityId] int NOT NULL,
        [PhotoFileName] nvarchar(100) NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT (GETUTCDATE()),
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Employees] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Employees_Cities_CityId] FOREIGN KEY ([CityId]) REFERENCES [Cities] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Employees_Departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [Departments] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    CREATE TABLE [Pincodes] (
        [Id] int NOT NULL IDENTITY,
        [Code] nchar(6) NOT NULL,
        [CityId] int NOT NULL,
        CONSTRAINT [PK_Pincodes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Pincodes_Cities_CityId] FOREIGN KEY ([CityId]) REFERENCES [Cities] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    CREATE TABLE [EmployeeExperiences] (
        [Id] int NOT NULL IDENTITY,
        [EmployeeId] int NOT NULL,
        [CompanyName] nvarchar(150) NOT NULL,
        [Designation] nvarchar(100) NOT NULL,
        [StartDate] date NOT NULL,
        [EndDate] date NOT NULL,
        [JobDescription] nvarchar(1000) NULL,
        CONSTRAINT [PK_EmployeeExperiences] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_EmployeeExperiences_EndDate] CHECK ([EndDate] >= [StartDate]),
        CONSTRAINT [FK_EmployeeExperiences_Employees_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [Employees] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Countries]'))
        SET IDENTITY_INSERT [Countries] ON;
    EXEC(N'INSERT INTO [Countries] ([Id], [Name])
    VALUES (1, N''India'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Countries]'))
        SET IDENTITY_INSERT [Countries] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Departments]'))
        SET IDENTITY_INSERT [Departments] ON;
    EXEC(N'INSERT INTO [Departments] ([Id], [Name])
    VALUES (1, N''Human Resources''),
    (2, N''Information Technology''),
    (3, N''Finance''),
    (4, N''Sales''),
    (5, N''Marketing''),
    (6, N''Operations'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Departments]'))
        SET IDENTITY_INSERT [Departments] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CountryId', N'Name') AND [object_id] = OBJECT_ID(N'[States]'))
        SET IDENTITY_INSERT [States] ON;
    EXEC(N'INSERT INTO [States] ([Id], [CountryId], [Name])
    VALUES (1, 1, N''Maharashtra''),
    (2, 1, N''Karnataka''),
    (3, 1, N''Delhi''),
    (4, 1, N''Gujarat''),
    (5, 1, N''Tamil Nadu''),
    (6, 1, N''Telangana'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CountryId', N'Name') AND [object_id] = OBJECT_ID(N'[States]'))
        SET IDENTITY_INSERT [States] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'StateId') AND [object_id] = OBJECT_ID(N'[Cities]'))
        SET IDENTITY_INSERT [Cities] ON;
    EXEC(N'INSERT INTO [Cities] ([Id], [Name], [StateId])
    VALUES (1, N''Mumbai'', 1),
    (2, N''Pune'', 1),
    (3, N''Pimpri'', 1),
    (4, N''Chinchwad'', 1),
    (5, N''Navi Mumbai'', 1),
    (6, N''Bengaluru'', 2),
    (7, N''Mysuru'', 2),
    (8, N''New Delhi'', 3),
    (9, N''Ahmedabad'', 4),
    (10, N''Gandhinagar'', 4),
    (11, N''Chennai'', 5),
    (12, N''Hyderabad'', 6),
    (13, N''Secunderabad'', 6)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'StateId') AND [object_id] = OBJECT_ID(N'[Cities]'))
        SET IDENTITY_INSERT [Cities] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CityId', N'Code') AND [object_id] = OBJECT_ID(N'[Pincodes]'))
        SET IDENTITY_INSERT [Pincodes] ON;
    EXEC(N'INSERT INTO [Pincodes] ([Id], [CityId], [Code])
    VALUES (1, 1, N''400001''),
    (2, 2, N''411001''),
    (3, 3, N''411033''),
    (4, 4, N''411033''),
    (5, 5, N''400703''),
    (6, 6, N''560001''),
    (7, 6, N''560066''),
    (8, 7, N''570001''),
    (9, 8, N''110001''),
    (10, 9, N''380001''),
    (11, 10, N''382010''),
    (12, 11, N''600001''),
    (13, 12, N''500081''),
    (14, 12, N''500003''),
    (15, 13, N''500003'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CityId', N'Code') AND [object_id] = OBJECT_ID(N'[Pincodes]'))
        SET IDENTITY_INSERT [Pincodes] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Cities_StateId_Name] ON [Cities] ([StateId], [Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Countries_Name] ON [Countries] ([Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Departments_Name] ON [Departments] ([Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    CREATE INDEX [IX_EmployeeExperiences_EmployeeId] ON [EmployeeExperiences] ([EmployeeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    CREATE INDEX [IX_Employees_CityId] ON [Employees] ([CityId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    CREATE INDEX [IX_Employees_DepartmentId] ON [Employees] ([DepartmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Employees_Email] ON [Employees] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    CREATE INDEX [IX_Employees_Name] ON [Employees] ([Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    CREATE INDEX [IX_Notifications_Channel_IsRead] ON [Notifications] ([Channel], [IsRead]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    CREATE INDEX [IX_Notifications_Status] ON [Notifications] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    CREATE INDEX [IX_Pincodes_CityId] ON [Pincodes] ([CityId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Pincodes_Code_CityId] ON [Pincodes] ([Code], [CityId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_States_CountryId_Name] ON [States] ([CountryId], [Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210015125_Initial'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261210015125_Initial', N'9.0.11');
END;

COMMIT;
GO

