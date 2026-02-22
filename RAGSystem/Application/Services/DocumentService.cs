using Microsoft.Extensions.Logging;
using RAGSystem.Application.DTOs;
using RAGSystem.Application.Interfaces;
using RAGSystem.Domain.Entities;
using RAGSystem.Domain.Interfaces;

namespace RAGSystem.Application.Services;

public class DocumentService : IDocumentService
{
    private readonly IDocumentRepository _documentRepository;
    private readonly IDocumentEmbeddingRepository _embeddingRepository;
    private readonly ICacheService _cacheService;
    private readonly ILogger<DocumentService> _logger;

    public DocumentService(
        IDocumentRepository documentRepository,
        IDocumentEmbeddingRepository embeddingRepository,
        ICacheService cacheService,
        ILogger<DocumentService> logger)
    {
        _documentRepository = documentRepository;
        _embeddingRepository = embeddingRepository;
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task<ApiResponse<DocumentDto>> GetDocumentByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var cacheKey = $"document:{id}";
            var cachedDocument = _cacheService.Get<DocumentDto>(cacheKey);
            
            if (cachedDocument != null)
            {
                _logger.LogInformation("Document {DocumentId} retrieved from cache", id);
                return ApiResponse<DocumentDto>.SuccessResult(cachedDocument);
            }

            var document = await _documentRepository.GetByIdAsync(id, cancellationToken);
            
            if (document == null)
            {
                _logger.LogWarning("Document {DocumentId} not found", id);
                return ApiResponse<DocumentDto>.FailureResult("Document not found");
            }

            var dto = MapToDto(document);
            _cacheService.Set(cacheKey, dto, TimeSpan.FromMinutes(10));
            
            return ApiResponse<DocumentDto>.SuccessResult(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving document {DocumentId}", id);
            return ApiResponse<DocumentDto>.FailureResult("Error retrieving document");
        }
    }

    public async Task<ApiResponse<PaginatedResponse<DocumentListDto>>> GetDocumentsAsync(
        int pageNumber, 
        int pageSize, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            var documents = await _documentRepository.GetAllAsync(pageNumber, pageSize, cancellationToken);
            var documentList = new List<DocumentListDto>();

            foreach (var d in documents)
            {
                var embeddingCount = await _embeddingRepository.GetCountByDocumentIdAsync(d.Id, cancellationToken);
                documentList.Add(new DocumentListDto
                {
                    Id = d.Id,
                    Title = d.Title,
                    Source = d.Source,
                    CreatedAt = d.CreatedAt,
                    IsActive = d.IsActive,
                    EmbeddingCount = embeddingCount
                });
            }

            var response = new PaginatedResponse<DocumentListDto>
            {
                Items = documentList,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = documentList.Count
            };

            return ApiResponse<PaginatedResponse<DocumentListDto>>.SuccessResult(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving documents");
            return ApiResponse<PaginatedResponse<DocumentListDto>>.FailureResult("Error retrieving documents");
        }
    }

    public async Task<ApiResponse<Guid>> CreateDocumentAsync(CreateDocumentRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var document = new Document
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Content = request.Content,
                Source = request.Source,
                Metadata = request.Metadata,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var documentId = await _documentRepository.CreateAsync(document, cancellationToken);
            _logger.LogInformation("Document {DocumentId} created successfully", documentId);
            
            return ApiResponse<Guid>.SuccessResult(documentId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating document");
            return ApiResponse<Guid>.FailureResult("Error creating document");
        }
    }

    public async Task<ApiResponse<bool>> UpdateDocumentAsync(Guid id, UpdateDocumentRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var document = await _documentRepository.GetByIdAsync(id, cancellationToken);
            
            if (document == null)
            {
                return ApiResponse<bool>.FailureResult("Document not found");
            }

            document.Title = request.Title;
            document.Content = request.Content;
            document.Metadata = request.Metadata;
            document.UpdatedAt = DateTime.UtcNow;

            var result = await _documentRepository.UpdateAsync(document, cancellationToken);
            
            if (result)
            {
                _cacheService.Remove($"document:{id}");
                _logger.LogInformation("Document {DocumentId} updated successfully", id);
            }
            
            return ApiResponse<bool>.SuccessResult(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating document {DocumentId}", id);
            return ApiResponse<bool>.FailureResult("Error updating document");
        }
    }

    public async Task<ApiResponse<bool>> DeleteDocumentAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            await _embeddingRepository.DeleteByDocumentIdAsync(id, cancellationToken);
            var result = await _documentRepository.DeleteAsync(id, cancellationToken);
            
            if (result)
            {
                _cacheService.Remove($"document:{id}");
                _logger.LogInformation("Document {DocumentId} deleted successfully", id);
            }
            
            return ApiResponse<bool>.SuccessResult(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting document {DocumentId}", id);
            return ApiResponse<bool>.FailureResult("Error deleting document");
        }
    }

    public async Task<ApiResponse<List<DocumentListDto>>> SearchDocumentsAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        try
        {
            var documents = await _documentRepository.SearchByTitleAsync(searchTerm, cancellationToken);
            var documentList = documents.Select(d => new DocumentListDto
            {
                Id = d.Id,
                Title = d.Title,
                Source = d.Source,
                CreatedAt = d.CreatedAt,
                IsActive = d.IsActive
            }).ToList();

            return ApiResponse<List<DocumentListDto>>.SuccessResult(documentList);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching documents with term: {SearchTerm}", searchTerm);
            return ApiResponse<List<DocumentListDto>>.FailureResult("Error searching documents");
        }
    }

    private static DocumentDto MapToDto(Document document) => new()
    {
        Id = document.Id,
        Title = document.Title,
        Content = document.Content,
        Source = document.Source,
        Metadata = document.Metadata,
        CreatedAt = document.CreatedAt,
        UpdatedAt = document.UpdatedAt,
        IsActive = document.IsActive
    };
}
