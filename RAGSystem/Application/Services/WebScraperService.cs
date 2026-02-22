using HtmlAgilityPack;
using Microsoft.Extensions.Logging;
using RAGSystem.Application.DTOs;
using RAGSystem.Application.Interfaces;
using System.Text;
using System.Text.RegularExpressions;

namespace RAGSystem.Application.Services;

public class WebScraperService : IWebScraperService
{
    private readonly ILogger<WebScraperService> _logger;
    private readonly HttpClient _httpClient;
    private readonly HashSet<string> _visitedUrls = new();
    private readonly List<string> _crawledPages = new();

    public WebScraperService(IHttpClientFactory httpClientFactory, ILogger<WebScraperService> logger)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient("WebScraper");
        _httpClient.Timeout = TimeSpan.FromSeconds(30);
    }

    public async Task<WebScrapingResult> ScrapeUrlAsync(
        string url, 
        int nestingLevel = 0, 
        int maxPages = 10, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            _visitedUrls.Clear();
            _crawledPages.Clear();

            var baseUri = new Uri(url);
            var contentBuilder = new StringBuilder();
            var title = string.Empty;

            await ScrapeRecursiveAsync(url, baseUri, nestingLevel, maxPages, 0, contentBuilder, cancellationToken);

            if (_crawledPages.Count > 0)
            {
                // Get title from first page
                title = await ExtractTitleAsync(url, cancellationToken);
            }

            return new WebScrapingResult
            {
                Title = title,
                Content = contentBuilder.ToString(),
                PagesCrawled = _crawledPages,
                TotalPages = _crawledPages.Count,
                Success = true
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scraping URL: {Url}", url);
            return new WebScrapingResult
            {
                Success = false,
                ErrorMessage = ex.Message
            };
        }
    }

    private async Task ScrapeRecursiveAsync(
        string url,
        Uri baseUri,
        int maxDepth,
        int maxPages,
        int currentDepth,
        StringBuilder contentBuilder,
        CancellationToken cancellationToken)
    {
        if (currentDepth > maxDepth || _visitedUrls.Count >= maxPages || _visitedUrls.Contains(url))
        {
            return;
        }

        try
        {
            _visitedUrls.Add(url);
            _logger.LogInformation("Scraping URL: {Url} (Depth: {Depth})", url, currentDepth);

            var html = await _httpClient.GetStringAsync(url, cancellationToken);
            var htmlDoc = new HtmlDocument();
            htmlDoc.LoadHtml(html);

            // Extract text content
            var pageContent = ExtractTextContent(htmlDoc);
            
            if (!string.IsNullOrWhiteSpace(pageContent))
            {
                contentBuilder.AppendLine($"\n\n--- Content from: {url} ---\n");
                contentBuilder.AppendLine(pageContent);
                _crawledPages.Add(url);
                _logger.LogInformation("Successfully extracted content from: {Url}", url);
            }

            // If we should go deeper, extract and follow links
            if (currentDepth < maxDepth && _visitedUrls.Count < maxPages)
            {
                var links = ExtractLinks(htmlDoc, baseUri);
                
                foreach (var link in links)
                {
                    if (_visitedUrls.Count >= maxPages)
                        break;

                    await ScrapeRecursiveAsync(
                        link, 
                        baseUri, 
                        maxDepth, 
                        maxPages, 
                        currentDepth + 1, 
                        contentBuilder, 
                        cancellationToken);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error scraping URL: {Url}", url);
        }
    }

    private string ExtractTextContent(HtmlDocument htmlDoc)
    {
        // Remove script and style elements
        var nodesToRemove = htmlDoc.DocumentNode.SelectNodes("//script|//style|//nav|//header|//footer");
        if (nodesToRemove != null)
        {
            foreach (var node in nodesToRemove)
            {
                node.Remove();
            }
        }

        // Try to find main content areas (common patterns)
        var contentNodes = htmlDoc.DocumentNode.SelectNodes(
            "//main|//article|//div[@class='content']|//div[@id='content']|//div[@class='main']") 
            ?? new HtmlNodeCollection(null);

        StringBuilder textBuilder = new();

        if (contentNodes.Any())
        {
            // Extract from main content areas
            foreach (var node in contentNodes)
            {
                textBuilder.AppendLine(CleanText(node.InnerText));
            }
        }
        else
        {
            // Fall back to body content
            var bodyNode = htmlDoc.DocumentNode.SelectSingleNode("//body");
            if (bodyNode != null)
            {
                textBuilder.AppendLine(CleanText(bodyNode.InnerText));
            }
        }

        return textBuilder.ToString();
    }

    private string CleanText(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        // Decode HTML entities
        text = System.Net.WebUtility.HtmlDecode(text);

        // Remove excessive whitespace
        text = Regex.Replace(text, @"\s+", " ");

        // Remove excessive newlines
        text = Regex.Replace(text, @"\n\s*\n\s*\n", "\n\n");

        return text.Trim();
    }

    private List<string> ExtractLinks(HtmlDocument htmlDoc, Uri baseUri)
    {
        var links = new List<string>();
        var linkNodes = htmlDoc.DocumentNode.SelectNodes("//a[@href]");

        if (linkNodes == null)
            return links;

        foreach (var linkNode in linkNodes)
        {
            var href = linkNode.GetAttributeValue("href", string.Empty);
            
            if (string.IsNullOrWhiteSpace(href))
                continue;

            try
            {
                // Convert relative URLs to absolute
                Uri absoluteUri;
                if (Uri.TryCreate(baseUri, href, out absoluteUri))
                {
                    // Only include links from the same domain
                    if (absoluteUri.Host == baseUri.Host && 
                        (absoluteUri.Scheme == "http" || absoluteUri.Scheme == "https"))
                    {
                        var normalizedUrl = absoluteUri.GetLeftPart(UriPartial.Path);
                        
                        // Skip common non-content URLs
                        if (!ShouldSkipUrl(normalizedUrl))
                        {
                            links.Add(normalizedUrl);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "Error parsing link: {Href}", href);
            }
        }

        return links.Distinct().ToList();
    }

    private bool ShouldSkipUrl(string url)
    {
        var skipPatterns = new[]
        {
            ".pdf", ".jpg", ".jpeg", ".png", ".gif", ".zip", ".rar",
            "/login", "/signup", "/register", "/cart", "/checkout",
            "#", "javascript:", "mailto:", "tel:"
        };

        return skipPatterns.Any(pattern => url.Contains(pattern, StringComparison.OrdinalIgnoreCase));
    }

    private async Task<string> ExtractTitleAsync(string url, CancellationToken cancellationToken)
    {
        try
        {
            var html = await _httpClient.GetStringAsync(url, cancellationToken);
            var htmlDoc = new HtmlDocument();
            htmlDoc.LoadHtml(html);

            // Try to get title from <title> tag
            var titleNode = htmlDoc.DocumentNode.SelectSingleNode("//title");
            if (titleNode != null)
            {
                return CleanText(titleNode.InnerText);
            }

            // Fall back to h1
            var h1Node = htmlDoc.DocumentNode.SelectSingleNode("//h1");
            if (h1Node != null)
            {
                return CleanText(h1Node.InnerText);
            }

            // Fall back to URL
            return new Uri(url).Host;
        }
        catch
        {
            return new Uri(url).Host;
        }
    }
}
