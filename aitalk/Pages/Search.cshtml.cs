using aitalk.Models;
using aitalk.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace aitalk.Pages;

public class SearchModel : PageModel
{
    private readonly RagSystemApiClient _apiClient;
    private readonly ILogger<SearchModel> _logger;

    public SearchModel(RagSystemApiClient apiClient, ILogger<SearchModel> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    [BindProperty]
    public string? Query { get; set; }
    
    [BindProperty]
    public int TopK { get; set; } = 10;
    
    public List<SearchResult>? Results { get; set; }
    public string? ErrorMessage { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Query))
        {
            ErrorMessage = "Please enter a search query.";
            return Page();
        }

        try
        {
            var response = await _apiClient.SemanticSearchAsync(Query, TopK);

            if (response?.Success == true)
            {
                Results = response.Data;
            }
            else
            {
                ErrorMessage = response?.ErrorMessage ?? "Search failed.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching documents");
            ErrorMessage = "An error occurred while searching.";
        }

        return Page();
    }
}
