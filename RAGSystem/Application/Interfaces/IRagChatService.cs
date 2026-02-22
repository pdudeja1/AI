using RAGSystem.Application.DTOs;

namespace RAGSystem.Application.Interfaces;

/// <summary>
/// Service for RAG chat operations
/// </summary>
public interface IRagChatService
{
    Task<ChatResponse> ProcessChatAsync(ChatRequest request, CancellationToken cancellationToken = default);
    Task<bool> ClearSessionHistoryAsync(string sessionId, CancellationToken cancellationToken = default);
}
