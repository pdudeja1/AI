using Microsoft.AspNetCore.Mvc;
using RAGSystem.Application.DTOs;
using RAGSystem.Application.Interfaces;

namespace RAGSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly IDocumentService _documentService;
    private readonly IEmbeddingService _embeddingService;
    private readonly IWebScraperService _webScraperService;
    private readonly ILogger<DocumentsController> _logger;

    public DocumentsController(
        IDocumentService documentService,
        IEmbeddingService embeddingService,
        IWebScraperService webScraperService,
        ILogger<DocumentsController> logger)
    {
        _documentService = documentService;
        _embeddingService = embeddingService;
        _webScraperService = webScraperService;
        _logger = logger;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<DocumentDto>>> GetDocument(Guid id, CancellationToken cancellationToken)
    {
        var result = await _documentService.GetDocumentByIdAsync(id, cancellationToken);
        
        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PaginatedResponse<DocumentListDto>>>> GetDocuments(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
        {
            return BadRequest(ApiResponse<PaginatedResponse<DocumentListDto>>.FailureResult(
                "Invalid pagination parameters"));
        }

        var result = await _documentService.GetDocumentsAsync(pageNumber, pageSize, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<Guid>>> CreateDocument(
        [FromBody] CreateDocumentRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Content))
        {
            return BadRequest(ApiResponse<Guid>.FailureResult("Title and Content are required"));
        }

        var result = await _documentService.CreateDocumentAsync(request, cancellationToken);
        
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return CreatedAtAction(nameof(GetDocument), new { id = result.Data }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<bool>>> UpdateDocument(
        Guid id,
        [FromBody] UpdateDocumentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _documentService.UpdateDocumentAsync(id, request, cancellationToken);
        
        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteDocument(Guid id, CancellationToken cancellationToken)
    {
        var result = await _documentService.DeleteDocumentAsync(id, cancellationToken);
        
        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    [HttpGet("search")]
    public async Task<ActionResult<ApiResponse<List<DocumentListDto>>>> SearchDocuments(
        [FromQuery] string query,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return BadRequest(ApiResponse<List<DocumentListDto>>.FailureResult("Search query is required"));
        }

        var result = await _documentService.SearchDocumentsAsync(query, cancellationToken);
        return Ok(result);
    }

    [HttpPost("{id:guid}/embeddings")]
    public async Task<ActionResult<ApiResponse<EmbeddingResponse>>> GenerateEmbeddings(
        Guid id,
        CancellationToken cancellationToken)
    {
        var request = new EmbeddingRequest { DocumentId = id };
        var result = await _embeddingService.GenerateEmbeddingsAsync(request, cancellationToken);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpPost("from-url")]
    public async Task<ActionResult<ApiResponse<Guid>>> CreateDocumentFromUrl(
        [FromBody] CreateDocumentFromUrlRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Url))
        {
            return BadRequest(ApiResponse<Guid>.FailureResult("URL is required"));
        }

        if (!Uri.TryCreate(request.Url, UriKind.Absolute, out var uri))
        {
            return BadRequest(ApiResponse<Guid>.FailureResult("Invalid URL format"));
        }

        try
        {
            _logger.LogInformation("Starting web scraping for URL: {Url} with nesting level: {NestingLevel}", 
                request.Url, request.NestingLevel);

            // Scrape the URL
            var scrapingResult = await _webScraperService.ScrapeUrlAsync(
                request.Url, 
                request.NestingLevel, 
                request.MaxPages, 
                cancellationToken);

            if (!scrapingResult.Success)
            {
                return BadRequest(ApiResponse<Guid>.FailureResult(
                    $"Failed to scrape URL: {scrapingResult.ErrorMessage}"));
            }

            if (string.IsNullOrWhiteSpace(scrapingResult.Content))
            {
                return BadRequest(ApiResponse<Guid>.FailureResult("No content extracted from URL"));
            }

            // Create metadata with scraping info
            var metadata = System.Text.Json.JsonSerializer.Serialize(new
            {
                OriginalUrl = request.Url,
                NestingLevel = request.NestingLevel,
                PagesCrawled = scrapingResult.PagesCrawled,
                TotalPages = scrapingResult.TotalPages,
                ScrapedAt = DateTime.UtcNow
            });

            // Create document from scraped content
            var createDocRequest = new CreateDocumentRequest
            {
                Title = scrapingResult.Title,
                Content = scrapingResult.Content,
                Source = $"Web: {uri.Host}",
                Metadata = metadata
            };

            var createResult = await _documentService.CreateDocumentAsync(createDocRequest, cancellationToken);

            if (!createResult.Success)
            {
                return BadRequest(createResult);
            }

            // Generate embeddings if requested
            if (request.GenerateEmbeddings)
            {
                var embeddingRequest = new EmbeddingRequest { DocumentId = createResult.Data };
                _ = Task.Run(async () =>
                {
                    try
                    {
                        await _embeddingService.GenerateEmbeddingsAsync(embeddingRequest, CancellationToken.None);
                        _logger.LogInformation("Embeddings generated for document {DocumentId}", createResult.Data);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error generating embeddings for document {DocumentId}", createResult.Data);
                    }
                }, cancellationToken);
            }

            _logger.LogInformation("Successfully created document from URL: {Url}. Pages crawled: {PageCount}", 
                request.Url, scrapingResult.TotalPages);

            return CreatedAtAction(nameof(GetDocument), new { id = createResult.Data }, createResult);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating document from URL: {Url}", request.Url);
            return StatusCode(500, ApiResponse<Guid>.FailureResult($"Internal server error: {ex.Message}"));
        }
    }
}
