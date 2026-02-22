using RAGSystem.Domain.Entities;

namespace RAGSystem.Domain.Interfaces;

/// <summary>
/// Repository interface for document embedding operations
/// </summary>
public interface IDocumentEmbeddingRepository
{
    Task<DocumentEmbedding?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<DocumentEmbedding>> GetByDocumentIdAsync(Guid documentId, CancellationToken cancellationToken = default);
    Task<int> GetCountByDocumentIdAsync(Guid documentId, CancellationToken cancellationToken = default);
    Task<Guid> CreateAsync(DocumentEmbedding embedding, CancellationToken cancellationToken = default);
    Task<bool> DeleteByDocumentIdAsync(Guid documentId, CancellationToken cancellationToken = default);
    Task<IEnumerable<DocumentEmbedding>> SearchSimilarAsync(float[] queryEmbedding, int topK, CancellationToken cancellationToken = default);
    Task CreateBatchAsync(IEnumerable<DocumentEmbedding> embeddings, CancellationToken cancellationToken = default);
}
