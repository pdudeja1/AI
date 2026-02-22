using RAGSystem.Domain.Entities;

namespace RAGSystem.Domain.Interfaces;

/// <summary>
/// Repository interface for document operations
/// </summary>
public interface IDocumentRepository
{
    Task<Document?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Document>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<Guid> CreateAsync(Document document, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Document document, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Document>> SearchByTitleAsync(string searchTerm, CancellationToken cancellationToken = default);
}
