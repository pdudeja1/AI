using Dapper;
using Microsoft.Extensions.Logging;
using RAGSystem.Domain.Entities;
using RAGSystem.Domain.Interfaces;

namespace RAGSystem.Infrastructure.Data.Repositories;

public class DocumentRepository : IDocumentRepository
{
    private readonly DbConnectionFactory _connectionFactory;
    private readonly ILogger<DocumentRepository> _logger;

    public DocumentRepository(DbConnectionFactory connectionFactory, ILogger<DocumentRepository> logger)
    {
        _connectionFactory = connectionFactory;
        _logger = logger;
    }

    public async Task<Document?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        const string sql = @"
            SELECT Id, Title, Content, Metadata, Source, CreatedAt, UpdatedAt, IsActive
            FROM Documents
            WHERE Id = @Id AND IsActive = 1";

        return await connection.QueryFirstOrDefaultAsync<Document>(sql, new { Id = id });
    }

    public async Task<IEnumerable<Document>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        const string sql = @"
            SELECT Id, Title, Content, Metadata, Source, CreatedAt, UpdatedAt, IsActive
            FROM Documents
            WHERE IsActive = 1
            ORDER BY CreatedAt DESC
            OFFSET @Offset ROWS
            FETCH NEXT @PageSize ROWS ONLY";

        var offset = (pageNumber - 1) * pageSize;
        return await connection.QueryAsync<Document>(sql, new { Offset = offset, PageSize = pageSize });
    }

    public async Task<Guid> CreateAsync(Document document, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        const string sql = @"
            INSERT INTO Documents (Id, Title, Content, Metadata, Source, CreatedAt, IsActive)
            VALUES (@Id, @Title, @Content, @Metadata, @Source, @CreatedAt, @IsActive);
            SELECT @Id;";

        var result = await connection.ExecuteScalarAsync<Guid>(sql, document);
        _logger.LogInformation("Document created with ID: {DocumentId}", result);
        
        return result;
    }

    public async Task<bool> UpdateAsync(Document document, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        const string sql = @"
            UPDATE Documents
            SET Title = @Title,
                Content = @Content,
                Metadata = @Metadata,
                UpdatedAt = @UpdatedAt
            WHERE Id = @Id AND IsActive = 1";

        var rowsAffected = await connection.ExecuteAsync(sql, document);
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        const string sql = @"
            UPDATE Documents
            SET IsActive = 0, UpdatedAt = @UpdatedAt
            WHERE Id = @Id";

        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id, UpdatedAt = DateTime.UtcNow });
        return rowsAffected > 0;
    }

    public async Task<IEnumerable<Document>> SearchByTitleAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        const string sql = @"
            SELECT Id, Title, Content, Metadata, Source, CreatedAt, UpdatedAt, IsActive
            FROM Documents
            WHERE IsActive = 1 AND Title LIKE @SearchTerm
            ORDER BY CreatedAt DESC";

        return await connection.QueryAsync<Document>(sql, new { SearchTerm = $"%{searchTerm}%" });
    }
}
