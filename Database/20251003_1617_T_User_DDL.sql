IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'User')
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'User' AND COLUMN_NAME = 'JobTitle'
    )
    BEGIN
        ALTER TABLE [dbo].[User] ADD JobTitle VARCHAR(255) NULL;
    END

    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'User' AND COLUMN_NAME = 'Company'
    )
    BEGIN
        ALTER TABLE [dbo].[User] ADD Company VARCHAR(255) NULL;
    END

    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'User' AND COLUMN_NAME = 'Department'
    )
    BEGIN
        ALTER TABLE [dbo].[User] ADD Department VARCHAR(255) NULL;
    END

    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'User' AND COLUMN_NAME = 'OfficeLocation'
    )
    BEGIN
        ALTER TABLE [dbo].[User] ADD OfficeLocation VARCHAR(255) NULL;
    END

    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'User' AND COLUMN_NAME = 'Position'
    )
    BEGIN
        ALTER TABLE [dbo].[User] ADD Position VARCHAR(255) NULL;
    END

    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'User' AND COLUMN_NAME = 'ProfilePicture'
    )
    BEGIN
        ALTER TABLE [dbo].[User] ADD ProfilePicture INT NULL;
		
        ALTER TABLE [dbo].[User] 
            ADD CONSTRAINT FK_Users_ProfilePicture FOREIGN KEY(ProfilePicture) REFERENCES [dbo].FileStorage;
    END
END