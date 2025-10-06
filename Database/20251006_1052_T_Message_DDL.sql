IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Message' AND TABLE_SCHEMA = 'dbo')
BEGIN
    CREATE TABLE [dbo].[Message]
	(
		[Id] [bigint] IDENTITY(1,1) PRIMARY KEY,
		[ChatId] [bigint] NOT NULL,
		[SenderId] [bigint] NOT NULL,
		[Content] [nvarchar](max) NOT NULL,
		[Timestamp] [datetime2](7) NOT NULL
	)

    ALTER TABLE [dbo].[Message] ADD CONSTRAINT FK_Message_Chat_ChatId FOREIGN KEY ([ChatId])
    REFERENCES [dbo].[Chat] ([Id]);

    ALTER TABLE [dbo].[Message] ADD CONSTRAINT FK_Message_User_SenderId FOREIGN KEY ([SenderId])
    REFERENCES [dbo].[User] ([Id]);
END