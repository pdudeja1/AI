using Dapper;
using Microsoft.Extensions.Logging;
using RAGSystem.Domain.Entities;
using RAGSystem.Domain.Interfaces;

namespace RAGSystem.Infrastructure.Data.Repositories;

public class DocumentEmbeddingRepository : IDocumentEmbeddingRepository
{
    private readonly DbConnectionFactory _connectionFactory;
    private readonly ILogger<DocumentEmbeddingRepository> _logger;

    public DocumentEmbeddingRepository(
        DbConnectionFactory connectionFactory, 
        ILogger<DocumentEmbeddingRepository> logger)
    {
        _connectionFactory = connectionFactory;
        _logger = logger;
    }

    public async Task<DocumentEmbedding?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        const string sql = @"
            SELECT Id, DocumentId, ChunkText, ChunkIndex, EmbeddingVector, CreatedAt
            FROM DocumentEmbeddings
            WHERE Id = @Id";

        return await connection.QueryFirstOrDefaultAsync<DocumentEmbedding>(sql, new { Id = id });
    }

    public async Task<IEnumerable<DocumentEmbedding>> GetByDocumentIdAsync(Guid documentId, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();

        const string sql = @"
            SELECT Id, DocumentId, ChunkText, ChunkIndex, EmbeddingVector, CreatedAt
            FROM DocumentEmbeddings
            WHERE DocumentId = @DocumentId
            ORDER BY ChunkIndex";

        return await connection.QueryAsync<DocumentEmbedding>(sql, new { DocumentId = documentId });
    }

    public async Task<int> GetCountByDocumentIdAsync(Guid documentId, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();

        const string sql = @"
            SELECT COUNT(*)
            FROM DocumentEmbeddings
            WHERE DocumentId = @DocumentId";

        return await connection.ExecuteScalarAsync<int>(sql, new { DocumentId = documentId });
    }

    public async Task<Guid> CreateAsync(DocumentEmbedding embedding, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        const string sql = @"
            INSERT INTO DocumentEmbeddings (Id, DocumentId, ChunkText, ChunkIndex, EmbeddingVector, CreatedAt)
            VALUES (@Id, @DocumentId, @ChunkText, @ChunkIndex, @EmbeddingVector, @CreatedAt);
            SELECT @Id;";

        return await connection.ExecuteScalarAsync<Guid>(sql, embedding);
    }

    public async Task CreateBatchAsync(IEnumerable<DocumentEmbedding> embeddings, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            const string sql = @"
                INSERT INTO DocumentEmbeddings (Id, DocumentId, ChunkText, ChunkIndex, EmbeddingVector, CreatedAt)
                VALUES (@Id, @DocumentId, @ChunkText, @ChunkIndex, @EmbeddingVector, @CreatedAt)";

            await connection.ExecuteAsync(sql, embeddings, transaction);
            transaction.Commit();
            
            _logger.LogInformation("Batch inserted {Count} embeddings", embeddings.Count());
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            _logger.LogError(ex, "Error batch inserting embeddings");
            throw;
        }
    }

    public async Task<bool> DeleteByDocumentIdAsync(Guid documentId, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        const string sql = @"
            DELETE FROM DocumentEmbeddings
            WHERE DocumentId = @DocumentId";

        var rowsAffected = await connection.ExecuteAsync(sql, new { DocumentId = documentId });
        _logger.LogInformation("Deleted {Count} embeddings for document {DocumentId}", rowsAffected, documentId);
        
        return rowsAffected > 0;
    }

    public async Task<IEnumerable<DocumentEmbedding>> SearchSimilarAsync(
        float[] queryEmbedding, 
        int topK, 
        CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        // Using cosine similarity calculation in SQL Server
        // Note: For production, consider using SQL Server vector search or a dedicated vector database
        const string sql = @"
            WITH SimilarityScores AS (
                SELECT TOP (@TopK)
                    de.Id,
                    de.DocumentId,
                    de.ChunkText,
                    de.ChunkIndex,
                    de.EmbeddingVector,
                    de.CreatedAt,
                    -- Placeholder for similarity calculation
                    -- In production, use proper vector similarity functions
                    0.0 as Similarity
                FROM DocumentEmbeddings de
                ORDER BY de.CreatedAt DESC
            )
            SELECT 
                s.Id,
                s.DocumentId,
                s.ChunkText,
                s.ChunkIndex,
                s.EmbeddingVector,
                s.CreatedAt,
                d.Id as 'Document.Id',
                d.Title as 'Document.Title',
                d.Content as 'Document.Content',
                d.Source as 'Document.Source'
            FROM SimilarityScores s
            INNER JOIN Documents d ON s.DocumentId = d.Id
            WHERE d.IsActive = 1
            ORDER BY s.Similarity DESC";

        var result = await connection.QueryAsync<DocumentEmbedding, Document, DocumentEmbedding>(
            sql,
            (embedding, document) =>
            {
                embedding.Document = document;
                return embedding;
            },
            new { TopK = topK },
            splitOn: "Document.Id");

        return result;
    }
}
