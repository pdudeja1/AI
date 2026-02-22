using RAGSystem.Application.DTOs;

namespace RAGSystem.Application.Interfaces;

/// <summary>
/// Service for web scraping and content extraction
/// </summary>
public interface IWebScraperService
{
    Task<WebScrapingResult> ScrapeUrlAsync(string url, int nestingLevel = 0, int maxPages = 10, CancellationToken cancellationToken = default);
}
