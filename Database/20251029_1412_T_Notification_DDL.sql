IF (NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'Notification'))
BEGIN
    CREATE TABLE [dbo].Notification NOT NULL,
        [UserId] BIGINT NOT NULL,
        [Title] VARCHAR(255) NULL,
        [Message] VARCHAR(MAX) NULL,
        [NotificationType] INT NULL,
        [IsRead] BIT NOT NULL CONSTRAINT DF_Notification_IsRead DEFAULT(0),
        [RecievedAt] DATETIME NOT NULL CONSTRAINT DF_Notification_RecievedAt DEFAULT(GETDATE()),
        [ChatId] BIGINT NULL,
        CONSTRAINT PK_Notification_Id PRIMARY KEY(Id)
    );

    IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'Chat')
    BEGIN
        ALTER TABLE [dbo].[Notification]
        ADD CONSTRAINT FK_Notification_Chat FOREIGN KEY(ChatId)
        REFERENCES [dbo].Chat
        ON DELETE CASCADE;
    END

    IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'User')
    BEGIN
        ALTER TABLE [dbo].[Notification]
        ADD CONSTRAINT FK_Notifications_Users FOREIGN KEY(UserId)
        REFERENCES [dbo].User
        ON DELETE CASCADE;
    END
END