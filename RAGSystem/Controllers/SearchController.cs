using Microsoft.AspNetCore.Mvc;
using RAGSystem.Application.DTOs;
using RAGSystem.Application.Interfaces;

namespace RAGSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SearchController : ControllerBase
{
    private readonly IEmbeddingService _embeddingService;
    private readonly ILogger<SearchController> _logger;

    public SearchController(IEmbeddingService embeddingService, ILogger<SearchController> logger)
    {
        _embeddingService = embeddingService;
        _logger = logger;
    }

    [HttpPost("semantic")]
    public async Task<ActionResult<ApiResponse<List<SearchResult>>>> SemanticSearch(
        [FromBody] SearchRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Query))
        {
            return BadRequest(ApiResponse<List<SearchResult>>.FailureResult("Query is required"));
        }

        if (request.TopK < 1 || request.TopK > 50)
        {
            return BadRequest(ApiResponse<List<SearchResult>>.FailureResult("TopK must be between 1 and 50"));
        }

        var result = await _embeddingService.SearchSimilarDocumentsAsync(request, cancellationToken);
        
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }
}
