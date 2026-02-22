using RAGSystem.Application.DTOs;

namespace RAGSystem.Application.Interfaces;

/// <summary>
/// Service for document management operations
/// </summary>
public interface IDocumentService
{
    Task<ApiResponse<DocumentDto>> GetDocumentByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ApiResponse<PaginatedResponse<DocumentListDto>>> GetDocumentsAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<ApiResponse<Guid>> CreateDocumentAsync(CreateDocumentRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> UpdateDocumentAsync(Guid id, UpdateDocumentRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> DeleteDocumentAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ApiResponse<List<DocumentListDto>>> SearchDocumentsAsync(string searchTerm, CancellationToken cancellationToken = default);
}
