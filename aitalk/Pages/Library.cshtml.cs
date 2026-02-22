using aitalk.Models;
using aitalk.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace aitalk.Pages;

public class LibraryModel : PageModel
{
    private readonly RagSystemApiClient _apiClient;
    private readonly ILogger<LibraryModel> _logger;

    public LibraryModel(RagSystemApiClient apiClient, ILogger<LibraryModel> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    public List<DocumentListDto> Documents { get; set; } = new();
    public string? SuccessMessage { get; set; }
    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync()
    {
        try
        {
            var response = await _apiClient.GetDocumentsAsync();
            if (response?.Success == true && response.Data != null)
            {
                Documents = response.Data;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading documents");
            ErrorMessage = "Failed to load documents. Ensure the RAG System API is running.";
        }
    }

    public async Task<IActionResult> OnPostCreateAsync(string title, string source, string content, string? metadata, bool generateEmbeddings = true)
    {
        try
        {
            var request = new CreateDocumentRequest
            {
                Title = title,
                Source = source,
                Content = content,
                Metadata = metadata
            };

            var response = await _apiClient.CreateDocumentAsync(request);

            if (response?.Success == true && response.Data != Guid.Empty)
            {
                SuccessMessage = "Document created successfully!";

                // Generate embeddings if requested
                if (generateEmbeddings)
                {
                    var embeddingSuccess = await _apiClient.GenerateEmbeddingsAsync(response.Data);
                    if (embeddingSuccess)
                    {
                        SuccessMessage += " Embeddings generated successfully.";
                    }
                    else
                    {
                        SuccessMessage += " But failed to generate embeddings. You can retry from the document list.";
                    }
                }
            }
            else
            {
                ErrorMessage = response?.ErrorMessage ?? "Failed to create document";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating document");
            ErrorMessage = $"Error: {ex.Message}";
        }

        await OnGetAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostGenerateEmbeddingsAsync(Guid documentId)
    {
        try
        {
            var success = await _apiClient.GenerateEmbeddingsAsync(documentId);
            if (success)
            {
                SuccessMessage = "Embeddings generated successfully!";
            }
            else
            {
                ErrorMessage = "Failed to generate embeddings";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating embeddings");
            ErrorMessage = $"Error: {ex.Message}";
        }

        await OnGetAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostCreateFromUrlAsync(string url, int nestingLevel = 0, int maxPages = 10, bool generateEmbeddings = true)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            ErrorMessage = "Please provide a valid URL.";
            await OnGetAsync();
            return Page();
        }

        if (!Uri.TryCreate(url, UriKind.Absolute, out _))
        {
            ErrorMessage = "Invalid URL format. Please include http:// or https://";
            await OnGetAsync();
            return Page();
        }

        try
        {
            _logger.LogInformation("Creating document from URL: {Url} with nesting level: {NestingLevel}", 
                url, nestingLevel);

            var request = new CreateDocumentFromUrlRequest
            {
                Url = url,
                NestingLevel = nestingLevel,
                MaxPages = maxPages,
                GenerateEmbeddings = generateEmbeddings
            };

            var response = await _apiClient.CreateDocumentFromUrlAsync(request);

            if (response?.Success == true && response.Data != Guid.Empty)
            {
                SuccessMessage = $"Document created successfully from URL! " +
                    (generateEmbeddings ? "Embeddings are being generated in the background." : "");
            }
            else
            {
                ErrorMessage = response?.ErrorMessage ?? "Failed to create document from URL.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating document from URL");
            ErrorMessage = "An error occurred while scraping the URL. Please check the URL and try again.";
        }

        await OnGetAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid documentId)
    {
        try
        {
            var success = await _apiClient.DeleteDocumentAsync(documentId);
            if (success)
            {
                SuccessMessage = "Document deleted successfully!";
            }
            else
            {
                ErrorMessage = "Failed to delete document";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting document");
            ErrorMessage = $"Error: {ex.Message}";
        }

        await OnGetAsync();
        return Page();
    }
}
