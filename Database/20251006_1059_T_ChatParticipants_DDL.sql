IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'ChatParticipants' AND TABLE_SCHEMA = 'dbo')
BEGIN
    CREATE TABLE [dbo].[Message]
	(
        [ChatId] BIGINT NOT NULL,
        [UserId] BIGINT NOT NULL,
        CONSTRAINT [PK_ChatParticipants] PRIMARY KEY CLUSTERED ([ChatId], [UserId])

	)

    
    ALTER TABLE [dbo].[ChatParticipants] ADD CONSTRAINT [FK_ChatParticipants_Chat_ChatId]
    FOREIGN KEY ([ChatId]) REFERENCES [dbo].[Chat] ([Id]);


    ALTER TABLE [dbo].[ChatParticipants] ADD CONSTRAINT [FK_ChatParticipants_User_UserId]
    FOREIGN KEY ([ChatId]) REFERENCES [dbo].[User] ([Id]) ON DELETE CASCADE;
END