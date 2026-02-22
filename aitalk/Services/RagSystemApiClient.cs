using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using aitalk.Models;

namespace aitalk.Services;

public class RagSystemApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<RagSystemApiClient> _logger;

    public RagSystemApiClient(HttpClient httpClient, ILogger<RagSystemApiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    // Document Operations
    public async Task<ApiResponse<List<DocumentListDto>>?> GetDocumentsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/documents?pageNumber=1&pageSize=100");
            response.EnsureSuccessStatusCode();
            
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<PaginatedResponse>>();
            
            if (result?.Success == true && result.Data != null)
            {
                return new ApiResponse<List<DocumentListDto>>
                {
                    Success = true,
                    Data = result.Data.Items
                };
            }
            
            return new ApiResponse<List<DocumentListDto>> { Success = false, ErrorMessage = "Failed to load documents" };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching documents");
            return new ApiResponse<List<DocumentListDto>> { Success = false, ErrorMessage = ex.Message };
        }
    }

    public async Task<ApiResponse<DocumentDto>?> GetDocumentByIdAsync(Guid id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<ApiResponse<DocumentDto>>($"/api/documents/{id}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching document {DocumentId}", id);
            return new ApiResponse<DocumentDto> { Success = false, ErrorMessage = ex.Message };
        }
    }

    public async Task<ApiResponse<Guid>?> CreateDocumentAsync(CreateDocumentRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/documents", request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ApiResponse<Guid>>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating document");
            return new ApiResponse<Guid> { Success = false, ErrorMessage = ex.Message };
        }
    }

    public async Task<ApiResponse<Guid>?> CreateDocumentFromUrlAsync(CreateDocumentFromUrlRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/documents/from-url", request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ApiResponse<Guid>>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating document from URL: {Url}", request.Url);
            return new ApiResponse<Guid> { Success = false, ErrorMessage = ex.Message };
        }
    }

    public async Task<bool> GenerateEmbeddingsAsync(Guid documentId)
    {
        try
        {
            var response = await _httpClient.PostAsync($"/api/documents/{documentId}/embeddings", null);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating embeddings for document {DocumentId}", documentId);
            return false;
        }
    }

    public async Task<bool> DeleteDocumentAsync(Guid id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"/api/documents/{id}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting document {DocumentId}", id);
            return false;
        }
    }

    // Chat Operations
    public async Task<ChatResponse?> SendChatMessageAsync(ChatRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/chat", request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ChatResponse>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending chat message");
            return null;
        }
    }

    public async Task<bool> ClearChatHistoryAsync(string sessionId)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"/api/chat/sessions/{sessionId}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error clearing chat history");
            return false;
        }
    }

    // Search Operations
    public async Task<ApiResponse<List<SearchResult>>?> SemanticSearchAsync(string query, int topK = 10)
    {
        try
        {
            var request = new { query, topK };
            var response = await _httpClient.PostAsJsonAsync("/api/search/semantic", request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ApiResponse<List<SearchResult>>>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error performing semantic search");
            return new ApiResponse<List<SearchResult>> { Success = false, ErrorMessage = ex.Message };
        }
    }

    // Helper class for pagination
    private record PaginatedResponse
    {
        public List<DocumentListDto> Items { get; init; } = new();
        public int PageNumber { get; init; }
        public int PageSize { get; init; }
        public int TotalCount { get; init; }
        public int TotalPages { get; init; }
    }
}
