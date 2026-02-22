-- Create Database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'RAGSystemDB')
BEGIN
    CREATE DATABASE RAGSystemDB;
END
GO

USE RAGSystemDB;
GO

-- Create Documents Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Documents')
BEGIN
    CREATE TABLE Documents (
        Id UNIQUEIDENTIFIER PRIMARY KEY,
        Title NVARCHAR(500) NOT NULL,
        Content NVARCHAR(MAX) NOT NULL,
        Metadata NVARCHAR(MAX) NULL,
        Source NVARCHAR(255) NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        INDEX IX_Documents_CreatedAt (CreatedAt DESC),
        INDEX IX_Documents_IsActive (IsActive)
    );
END
GO

-- Create DocumentEmbeddings Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DocumentEmbeddings')
BEGIN
    CREATE TABLE DocumentEmbeddings (
        Id UNIQUEIDENTIFIER PRIMARY KEY,
        DocumentId UNIQUEIDENTIFIER NOT NULL,
        ChunkText NVARCHAR(MAX) NOT NULL,
        ChunkIndex INT NOT NULL,
        EmbeddingVector VARBINARY(MAX) NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_DocumentEmbeddings_Documents FOREIGN KEY (DocumentId) 
            REFERENCES Documents(Id) ON DELETE CASCADE,
        INDEX IX_DocumentEmbeddings_DocumentId (DocumentId),
        INDEX IX_DocumentEmbeddings_ChunkIndex (ChunkIndex)
    );
END
GO

-- Create ChatHistory Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ChatHistory')
BEGIN
    CREATE TABLE ChatHistory (
        Id UNIQUEIDENTIFIER PRIMARY KEY,
        SessionId NVARCHAR(255) NOT NULL,
        Role NVARCHAR(50) NOT NULL,
        Message NVARCHAR(MAX) NOT NULL,
        Timestamp DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        Metadata NVARCHAR(MAX) NULL,
        INDEX IX_ChatHistory_SessionId (SessionId),
        INDEX IX_ChatHistory_Timestamp (Timestamp DESC)
    );
END
GO

PRINT 'Database schema created successfully';
