using RAGSystem.Application.DTOs;

namespace RAGSystem.Application.Interfaces;

/// <summary>
/// Service for embedding generation and vector search
/// </summary>
public interface IEmbeddingService
{
    Task<ApiResponse<EmbeddingResponse>> GenerateEmbeddingsAsync(EmbeddingRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<List<SearchResult>>> SearchSimilarDocumentsAsync(SearchRequest request, CancellationToken cancellationToken = default);
}
