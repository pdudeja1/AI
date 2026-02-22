using RAGSystem.Domain.Entities;

namespace RAGSystem.Domain.Interfaces;

/// <summary>
/// Repository interface for chat history operations
/// </summary>
public interface IChatHistoryRepository
{
    Task<IEnumerable<ChatHistory>> GetBySessionIdAsync(string sessionId, int limit, CancellationToken cancellationToken = default);
    Task<Guid> CreateAsync(ChatHistory chatHistory, CancellationToken cancellationToken = default);
    Task<bool> DeleteSessionAsync(string sessionId, CancellationToken cancellationToken = default);
    Task<int> GetSessionMessageCountAsync(string sessionId, CancellationToken cancellationToken = default);
}
