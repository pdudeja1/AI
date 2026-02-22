USE RAGSystemDB;
GO

-- Insert sample document
DECLARE @DocumentId UNIQUEIDENTIFIER = NEWID();

INSERT INTO Documents (Id, Title, Content, Source, CreatedAt, IsActive)
VALUES (
    @DocumentId,
    'Getting Started with Azure OpenAI',
    'Azure OpenAI Service provides REST API access to OpenAI''s powerful language models including GPT-4, GPT-3.5-Turbo, and Embeddings model series. These models can be easily adapted to your specific task including but not limited to content generation, summarization, semantic search, and natural language to code translation. Users can access the service through REST APIs, Python SDK, or our web-based interface in the Azure OpenAI Studio.',
    'Azure Documentation',
    GETUTCDATE(),
    1
);

-- Insert sample chat history
DECLARE @SessionId NVARCHAR(255) = 'sample-session-001';

INSERT INTO ChatHistory (Id, SessionId, Role, Message, Timestamp)
VALUES 
    (NEWID(), @SessionId, 'user', 'What is Azure OpenAI?', GETUTCDATE()),
    (NEWID(), @SessionId, 'assistant', 'Azure OpenAI is a service that provides access to OpenAI''s powerful language models through Azure.', GETUTCDATE());

PRINT 'Sample data inserted successfully';
