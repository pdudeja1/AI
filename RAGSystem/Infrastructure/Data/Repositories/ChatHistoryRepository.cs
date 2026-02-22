using Dapper;
using Microsoft.Extensions.Logging;
using RAGSystem.Domain.Entities;
using RAGSystem.Domain.Interfaces;

namespace RAGSystem.Infrastructure.Data.Repositories;

public class ChatHistoryRepository : IChatHistoryRepository
{
    private readonly DbConnectionFactory _connectionFactory;
    private readonly ILogger<ChatHistoryRepository> _logger;

    public ChatHistoryRepository(
        DbConnectionFactory connectionFactory, 
        ILogger<ChatHistoryRepository> logger)
    {
        _connectionFactory = connectionFactory;
        _logger = logger;
    }

    public async Task<IEnumerable<ChatHistory>> GetBySessionIdAsync(
        string sessionId, 
        int limit, 
        CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        const string sql = @"
            SELECT TOP (@Limit) Id, SessionId, Role, Message, Timestamp, Metadata
            FROM ChatHistory
            WHERE SessionId = @SessionId
            ORDER BY Timestamp DESC";

        var result = await connection.QueryAsync<ChatHistory>(sql, new { SessionId = sessionId, Limit = limit });
        return result.Reverse();
    }

    public async Task<Guid> CreateAsync(ChatHistory chatHistory, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        const string sql = @"
            INSERT INTO ChatHistory (Id, SessionId, Role, Message, Timestamp, Metadata)
            VALUES (@Id, @SessionId, @Role, @Message, @Timestamp, @Metadata);
            SELECT @Id;";

        return await connection.ExecuteScalarAsync<Guid>(sql, chatHistory);
    }

    public async Task<bool> DeleteSessionAsync(string sessionId, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        const string sql = @"
            DELETE FROM ChatHistory
            WHERE SessionId = @SessionId";

        var rowsAffected = await connection.ExecuteAsync(sql, new { SessionId = sessionId });
        _logger.LogInformation("Deleted {Count} messages for session {SessionId}", rowsAffected, sessionId);
        
        return rowsAffected > 0;
    }

    public async Task<int> GetSessionMessageCountAsync(string sessionId, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        const string sql = @"
            SELECT COUNT(*)
            FROM ChatHistory
            WHERE SessionId = @SessionId";

        return await connection.ExecuteScalarAsync<int>(sql, new { SessionId = sessionId });
    }
}
