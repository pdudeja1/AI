using aitalk.Models;
using aitalk.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace aitalk.Pages;

public class DocumentsModel : PageModel
{
    private readonly RagSystemApiClient _apiClient;
    private readonly ILogger<DocumentsModel> _logger;

    public DocumentsModel(RagSystemApiClient apiClient, ILogger<DocumentsModel> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    public List<DocumentListDto>? Documents { get; set; }
    public string? SuccessMessage { get; set; }
    public string? ErrorMessage { get; set; }

    [BindProperty]
    public string Title { get; set; } = string.Empty;

    [BindProperty]
    public string Source { get; set; } = string.Empty;

    [BindProperty]
    public string Content { get; set; } = string.Empty;

    [BindProperty]
    public string? Metadata { get; set; }

    [BindProperty]
    public bool GenerateEmbeddings { get; set; } = true;

    // Properties for URL-based creation
    [BindProperty]
    public string Url { get; set; } = string.Empty;

    [BindProperty]
    public int NestingLevel { get; set; } = 0;

    [BindProperty]
    public int MaxPages { get; set; } = 10;

    public async Task OnGetAsync()
    {
        await LoadDocumentsAsync();
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        if (!ModelState.IsValid)
        {
            ErrorMessage = "Please fill in all required fields.";
            await LoadDocumentsAsync();
            return Page();
        }

        try
        {
            var request = new CreateDocumentRequest
            {
                Title = Title,
                Source = Source,
                Content = Content,
                Metadata = Metadata
            };

            var response = await _apiClient.CreateDocumentAsync(request);
            
            if (response?.Success == true && response.Data != Guid.Empty)
            {
                SuccessMessage = $"Document '{Title}' created successfully!";
                
                if (GenerateEmbeddings)
                {
                    var embeddingResult = await _apiClient.GenerateEmbeddingsAsync(response.Data);
                    if (embeddingResult)
                    {
                        SuccessMessage += " Embeddings generated.";
                    }
                    else
                    {
                        SuccessMessage += " Note: Embedding generation failed.";
                    }
                }
            }
            else
            {
                ErrorMessage = response?.ErrorMessage ?? "Failed to create document.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating document");
            ErrorMessage = "An error occurred while creating the document.";
        }

        await LoadDocumentsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostGenerateEmbeddingsAsync(Guid id)
    {
        try
        {
            var result = await _apiClient.GenerateEmbeddingsAsync(id);
            
            if (result)
            {
                SuccessMessage = "Embeddings generated successfully!";
            }
            else
            {
                ErrorMessage = "Failed to generate embeddings.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating embeddings");
            ErrorMessage = "An error occurred while generating embeddings.";
        }

        await LoadDocumentsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostCreateFromUrlAsync()
    {
        if (string.IsNullOrWhiteSpace(Url))
        {
            ErrorMessage = "Please provide a valid URL.";
            await LoadDocumentsAsync();
            return Page();
        }

        if (!Uri.TryCreate(Url, UriKind.Absolute, out _))
        {
            ErrorMessage = "Invalid URL format. Please include http:// or https://";
            await LoadDocumentsAsync();
            return Page();
        }

        try
        {
            _logger.LogInformation("Creating document from URL: {Url} with nesting level: {NestingLevel}", 
                Url, NestingLevel);

            var request = new CreateDocumentFromUrlRequest
            {
                Url = Url,
                NestingLevel = NestingLevel,
                MaxPages = MaxPages,
                GenerateEmbeddings = GenerateEmbeddings
            };

            var response = await _apiClient.CreateDocumentFromUrlAsync(request);

            if (response?.Success == true && response.Data != Guid.Empty)
            {
                SuccessMessage = $"Document created successfully from URL! " +
                    (GenerateEmbeddings ? "Embeddings are being generated in the background." : "");

                // Clear form
                Url = string.Empty;
                NestingLevel = 0;
                MaxPages = 10;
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

        await LoadDocumentsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        try
        {
            var result = await _apiClient.DeleteDocumentAsync(id);
            
            if (result)
            {
                SuccessMessage = "Document deleted successfully!";
            }
            else
            {
                ErrorMessage = "Failed to delete document.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting document");
            ErrorMessage = "An error occurred while deleting the document.";
        }

        await LoadDocumentsAsync();
        return Page();
    }

    private async Task LoadDocumentsAsync()
    {
        try
        {
            var response = await _apiClient.GetDocumentsAsync();
            Documents = response?.Data ?? new List<DocumentListDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading documents");
            Documents = new List<DocumentListDto>();
            ErrorMessage = "Failed to load documents.";
        }
    }
}
