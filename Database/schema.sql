CREATE TABLE [AdminMenu] (
    [AdminMenuID] int NOT NULL IDENTITY,
    [ItemName] nvarchar(max) NULL,
    [ItemLevel] int NULL,
    [ParentLevel] int NULL,
    [ItemOrder] int NULL,
    [IsActive] bit NULL,
    [ItemTarget] nvarchar(max) NULL,
    [AreaName] nvarchar(max) NULL,
    [ControllerName] nvarchar(max) NULL,
    [ActionName] nvarchar(max) NULL,
    [Icon] nvarchar(max) NULL,
    [IdName] nvarchar(max) NULL,
    CONSTRAINT [PK_AdminMenu] PRIMARY KEY ([AdminMenuID])
);
GO


CREATE TABLE [AdminUser] (
    [UserID] int NOT NULL IDENTITY,
    [UserName] nvarchar(max) NULL,
    [Email] nvarchar(max) NULL,
    [Password] nvarchar(max) NULL,
    [IsActive] bit NULL,
    CONSTRAINT [PK_AdminUser] PRIMARY KEY ([UserID])
);
GO


CREATE TABLE [Clubs] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(20) NOT NULL,
    [Name] nvarchar(120) NOT NULL,
    [Sport] nvarchar(60) NOT NULL,
    [Description] nvarchar(1000) NULL,
    [Location] nvarchar(150) NULL,
    [Schedule] nvarchar(150) NULL,
    [Capacity] int NOT NULL,
    [Status] nvarchar(20) NOT NULL,
    [FoundedOn] datetime2 NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Clubs] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [EventRegistrations] (
    [Id] int NOT NULL IDENTITY,
    [EventId] int NOT NULL,
    [UserId] int NOT NULL,
    [RegisteredAt] datetime2 NOT NULL,
    [Status] nvarchar(max) NULL,
    [IsAttended] bit NOT NULL,
    [AttendedDate] datetime2 NULL,
    CONSTRAINT [PK_EventRegistrations] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [Events] (
    [Id] int NOT NULL IDENTITY,
    [EventName] nvarchar(200) NOT NULL,
    [EventDate] datetime2 NULL,
    [Location] nvarchar(200) NULL,
    [Description] nvarchar(1000) NULL,
    CONSTRAINT [PK_Events] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [tblMenu] (
    [MenuID] int NOT NULL IDENTITY,
    [MenuName] nvarchar(max) NULL,
    [IsActive] bit NULL,
    [ControllerName] nvarchar(max) NULL,
    [ActionName] nvarchar(max) NULL,
    [Levels] int NULL,
    [ParentID] int NULL,
    [Link] nvarchar(max) NULL,
    [MenuOrder] int NULL,
    [Position] int NULL,
    CONSTRAINT [PK_tblMenu] PRIMARY KEY ([MenuID])
);
GO


CREATE TABLE [tblPost] (
    [PostID] bigint NOT NULL IDENTITY,
    [Title] nvarchar(300) NOT NULL,
    [Abstract] nvarchar(500) NULL,
    [Contents] nvarchar(max) NULL,
    [Images] nvarchar(max) NULL,
    [Link] nvarchar(300) NULL,
    [Author] nvarchar(150) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [IsActive] bit NOT NULL,
    [PostOrder] int NOT NULL,
    [MenuID] bigint NULL,
    CONSTRAINT [PK_tblPost] PRIMARY KEY ([PostID])
);
GO


CREATE TABLE [tblUser] (
    [UserID] int NOT NULL IDENTITY,
    [UserName] nvarchar(max) NULL,
    [Email] nvarchar(max) NULL,
    [Password] nvarchar(max) NULL,
    [IsActive] bit NULL,
    CONSTRAINT [PK_tblUser] PRIMARY KEY ([UserID])
);
GO


CREATE TABLE [tblPostChunk] (
    [ChunkID] bigint NOT NULL IDENTITY,
    [PostID] bigint NOT NULL,
    [ChunkIndex] int NOT NULL,
    [Content] nvarchar(max) NOT NULL,
    [PostHash] nvarchar(max) NOT NULL,
    [EmbeddingModel] nvarchar(max) NOT NULL,
    [Embedding] varbinary(max) NOT NULL,
    CONSTRAINT [PK_tblPostChunk] PRIMARY KEY ([ChunkID]),
    CONSTRAINT [FK_tblPostChunk_tblPost_PostID] FOREIGN KEY ([PostID]) REFERENCES [tblPost] ([PostID]) ON DELETE CASCADE
);
GO


CREATE TABLE [ClubMembers] (
    [Id] int NOT NULL IDENTITY,
    [ClubId] int NOT NULL,
    [UserId] int NULL,
    [StudentCode] nvarchar(30) NOT NULL,
    [FullName] nvarchar(100) NOT NULL,
    [ClassName] nvarchar(30) NULL,
    [Email] nvarchar(150) NULL,
    [Phone] nvarchar(20) NULL,
    [Role] nvarchar(30) NOT NULL,
    [JoinedOn] datetime2 NOT NULL,
    CONSTRAINT [PK_ClubMembers] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ClubMembers_Clubs_ClubId] FOREIGN KEY ([ClubId]) REFERENCES [Clubs] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_ClubMembers_tblUser_UserId] FOREIGN KEY ([UserId]) REFERENCES [tblUser] ([UserID])
);
GO


CREATE TABLE [JoinRequests] (
    [Id] int NOT NULL IDENTITY,
    [ClubId] int NOT NULL,
    [UserId] int NULL,
    [StudentCode] nvarchar(30) NOT NULL,
    [FullName] nvarchar(100) NOT NULL,
    [ClassName] nvarchar(30) NULL,
    [Email] nvarchar(150) NULL,
    [Message] nvarchar(500) NULL,
    [Status] nvarchar(20) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [ReviewedAt] datetime2 NULL,
    CONSTRAINT [PK_JoinRequests] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_JoinRequests_Clubs_ClubId] FOREIGN KEY ([ClubId]) REFERENCES [Clubs] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_JoinRequests_tblUser_UserId] FOREIGN KEY ([UserId]) REFERENCES [tblUser] ([UserID])
);
GO


CREATE INDEX [IX_ClubMembers_ClubId] ON [ClubMembers] ([ClubId]);
GO


CREATE INDEX [IX_ClubMembers_UserId] ON [ClubMembers] ([UserId]);
GO


CREATE INDEX [IX_JoinRequests_ClubId] ON [JoinRequests] ([ClubId]);
GO


CREATE INDEX [IX_JoinRequests_UserId] ON [JoinRequests] ([UserId]);
GO


CREATE INDEX [IX_tblPostChunk_PostID] ON [tblPostChunk] ([PostID]);
GO


