IF DB_ID(N'MikroTikSessionDB') IS NULL
    CREATE DATABASE MikroTikSessionDB;
GO
USE MikroTikSessionDB;
GO
IF OBJECT_ID(N'dbo.PppoeSessionEvents', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PppoeSessionEvents (
        EventId BIGINT IDENTITY(1,1) PRIMARY KEY,
        Source NVARCHAR(128) NULL,
        SessionId NVARCHAR(128) NOT NULL,
        PppoeUser NVARCHAR(128) NOT NULL,
        IpAddress VARCHAR(45) NOT NULL,
        MacAddress VARCHAR(17) NOT NULL,
        Status VARCHAR(4) NOT NULL CHECK (Status IN ('UP','DOWN')),
        ReceivedAtUtc DATETIME2(3) NOT NULL
    );
    CREATE INDEX IX_PppoeSessionEvents_User_Time ON dbo.PppoeSessionEvents(PppoeUser, ReceivedAtUtc DESC, EventId DESC);
    CREATE INDEX IX_PppoeSessionEvents_Session ON dbo.PppoeSessionEvents(SessionId, EventId);
END;
GO
-- Upgrade: add Source (MikroTik router identity) to existing tables. NULL for rows recorded before this column existed.
IF COL_LENGTH(N'dbo.PppoeSessionEvents', N'Source') IS NULL
    ALTER TABLE dbo.PppoeSessionEvents ADD Source NVARCHAR(128) NULL;
GO
