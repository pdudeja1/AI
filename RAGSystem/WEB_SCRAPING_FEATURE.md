# Web Scraping Feature - Add Documents from URL

## Overview

The RAG System now supports automatically creating documents from web URLs with configurable nested content crawling. This feature extracts text content from web pages and optionally follows links to gather comprehensive information from multiple related pages.

## Features

### 🌐 **URL-Based Document Creation**
- Extract content from any public web page
- Automatically extract title from page
- Clean HTML and extract meaningful text
- Follow same-domain links for comprehensive coverage

### 🔗 **Nested Content Crawling**
- **Level 0**: Only scrape the provided URL
- **Level 1**: Scrape the URL + all direct links on that page
- **Level 2**: Go two levels deep
- **Level 3**: Go three levels deep

### 🛡️ **Smart Filtering**
- Only follows same-domain links
- Skips common non-content URLs (login, cart, downloads)
- Respects max page limits
- Handles errors gracefully

## API Endpoint

### `POST /api/documents/from-url`

Creates a document from a web URL with optional nested crawling.

**Request Body:**
```json
{
  "url": "https://example.com/article",
  "nestingLevel": 1,
  "maxPages": 10,
  "generateEmbeddings": true
}
```

**Request Parameters:**

| Field | Type | Required | Default | Description |
|-------|------|----------|---------|-------------|
| `url` | string | Yes | - | Full URL including protocol (http:// or https://) |
| `nestingLevel` | int | No | 0 | How many levels deep to crawl (0-3) |
| `maxPages` | int | No | 10 | Maximum number of pages to scrape |
| `generateEmbeddings` | bool | No | true | Whether to auto-generate embeddings |

**Response:**
```json
{
  "success": true,
  "data": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "errorMessage": null,
  "errors": []
}
```

## How It Works

### 1. Content Extraction

The web scraper:
1. Downloads the HTML from the URL
2. Removes non-content elements (scripts, styles, navigation, headers, footers)
3. Extracts text from main content areas (`<main>`, `<article>`, content divs)
4. Falls back to `<body>` content if no main areas found
5. Cleans excessive whitespace and newlines
6. Decodes HTML entities

### 2. Link Discovery (Nesting)

When `nestingLevel` > 0:
1. Extracts all `<a href>` links from the page
2. Converts relative URLs to absolute URLs
3. Filters to same-domain links only
4. Skips non-content URLs (PDFs, images, auth pages)
5. Recursively crawls each link up to the specified depth

### 3. Content Combination

All scraped pages are combined into a single document with:
- Separators showing source URL for each section
- Metadata storing all crawled URLs
- Automatic title extraction from first page

### 4. Document Creation

The combined content is:
1. Saved as a new document
2. Tagged with source as "Web: domain.com"
3. Metadata includes original URL, nesting level, and all pages crawled
4. Optionally sent for embedding generation (background task)

## Usage Examples

### Example 1: Single Page

Scrape only one specific page:

```bash
curl -X POST https://localhost:5185/api/documents/from-url \
  -H "Content-Type: application/json" \
  -d '{
    "url": "https://docs.microsoft.com/azure/openai/overview",
    "nestingLevel": 0,
    "generateEmbeddings": true
  }'
```

### Example 2: Documentation Section

Scrape a documentation page and all direct child pages:

```bash
curl -X POST https://localhost:5185/api/documents/from-url \
  -H "Content-Type: application/json" \
  -d '{
    "url": "https://docs.microsoft.com/azure/openai",
    "nestingLevel": 1,
    "maxPages": 20,
    "generateEmbeddings": true
  }'
```

### Example 3: Deep Crawl

Scrape multiple levels of a website:

```bash
curl -X POST https://localhost:5185/api/documents/from-url \
  -H "Content-Type: application/json" \
  -d '{
    "url": "https://example.com/knowledge-base",
    "nestingLevel": 2,
    "maxPages": 50,
    "generateEmbeddings": true
  }'
```

## Web UI Usage

### Step-by-Step Guide

1. **Navigate to Documents Page**
   - Go to `/documents` in the AI Talk web UI

2. **Click "Add from URL"**
   - Green button next to "Add Document"

3. **Fill in the Form**
   - **URL**: Enter the full URL (including http:// or https://)
   - **Nesting Level**: Select how deep to crawl
   - **Maximum Pages**: Choose page limit (prevents excessive crawling)
   - **Generate Embeddings**: Check to auto-generate (recommended)

4. **Click "Scrape & Save"**
   - Progress bar shows during scraping
   - Success message displays when complete
   - Document appears in the list

5. **Use the Document**
   - Chat with it via `/chat`
   - Search it via `/search`
   - Generate embeddings if not done automatically

## Configuration

### Timeout Settings

In `Program.cs`, the HttpClient timeout is configurable:

```csharp
builder.Services.AddHttpClient("WebScraper", client =>
{
    client.Timeout = TimeSpan.FromSeconds(30); // Adjust as needed
    client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0...");
});
```

### Content Selectors

In `WebScraperService.cs`, you can customize which HTML elements to extract:

```csharp
var contentNodes = htmlDoc.DocumentNode.SelectNodes(
    "//main|//article|//div[@class='content']|//div[@id='content']|//div[@class='main']");
```

### Skip Patterns

Customize URLs to skip in `ShouldSkipUrl` method:

```csharp
var skipPatterns = new[]
{
    ".pdf", ".jpg", ".jpeg", ".png", ".gif", 
    "/login", "/signup", "/cart",
    "javascript:", "mailto:"
};
```

## Performance Considerations

### Timing

| Nesting Level | Estimated Time |
|---------------|----------------|
| 0 (single page) | 1-5 seconds |
| 1 (+ direct links) | 5-30 seconds |
| 2 (two levels) | 30-120 seconds |
| 3 (three levels) | 1-5 minutes |

*Actual time depends on page size, server response time, and number of links.*

### Best Practices

1. **Start Small**: Begin with `nestingLevel: 0` to test
2. **Set Limits**: Always use `maxPages` to prevent runaway crawling
3. **Background Processing**: Embeddings run in background, don't block
4. **Same Domain**: Only same-domain links are followed for safety
5. **Error Handling**: Individual page failures don't stop the whole process

## Limitations

### Current Limitations

1. **JavaScript Rendering**: Does not execute JavaScript (static HTML only)
2. **Authentication**: Cannot access pages requiring login
3. **Rate Limiting**: No built-in rate limiting between requests
4. **Robots.txt**: Does not check robots.txt compliance
5. **Dynamic Content**: AJAX-loaded content not captured

### Workarounds

- **JavaScript Sites**: Use browser extensions to save rendered HTML, then paste content
- **Auth Required**: Manually copy content or use browser automation tools
- **Complex Sites**: Consider using dedicated web scraping services

## Error Handling

The scraper handles various error scenarios:

### URL Errors
- Invalid URL format → Returns error message
- Unreachable domain → Logs warning, continues with other pages
- Timeout → Uses configured timeout, fails gracefully

### Content Errors
- No extractable content → Returns error
- HTML parsing errors → Logs warning, tries alternative selectors
- Empty pages → Skips and continues

### Example Error Response
```json
{
  "success": false,
  "data": null,
  "errorMessage": "Failed to scrape URL: Connection timeout",
  "errors": []
}
```

## Security Considerations

### Safety Features

1. **Same-Domain Only**: Prevents following external links
2. **URL Validation**: Checks URL format before processing
3. **Content Cleaning**: Removes scripts and styles
4. **Page Limits**: Prevents excessive resource usage
5. **Timeout Protection**: Prevents hanging requests

### Best Practices

- Don't scrape sites you don't have permission to scrape
- Respect website terms of service
- Consider adding rate limiting for production use
- Add authentication if scraping internal sites
- Monitor for copyright/licensing issues

## Troubleshooting

### Problem: "No content extracted from URL"

**Causes:**
- Page is JavaScript-rendered
- Page requires authentication
- Page has no text content
- Content is in iframes

**Solutions:**
- Check if page loads in browser without JS
- Use manual content upload instead
- Try different URL or page

### Problem: "Scraping takes too long"

**Causes:**
- High nesting level
- Many links on pages
- Slow server responses

**Solutions:**
- Reduce `nestingLevel`
- Lower `maxPages` limit
- Increase timeout in configuration

### Problem: "Some pages missing from result"

**Causes:**
- Pages on different domain (filtered out)
- Pages match skip patterns
- Page load errors
- maxPages limit reached

**Solutions:**
- Check logs for warnings
- Increase `maxPages` if needed
- Verify URLs are same-domain

## Future Enhancements

Planned improvements:

- [ ] **JavaScript Rendering**: Use Puppeteer/Playwright for dynamic sites
- [ ] **Robots.txt**: Check and respect robots.txt
- [ ] **Rate Limiting**: Add configurable delays between requests
- [ ] **Sitemap Support**: Parse and crawl from sitemaps
- [ ] **Custom Selectors**: Allow users to specify CSS selectors
- [ ] **PDF Support**: Extract text from PDF links
- [ ] **Progress Reporting**: Real-time progress updates via SignalR
- [ ] **Duplicate Detection**: Skip already-crawled URLs
- [ ] **Authentication**: Support for authenticated pages
- [ ] **Scheduling**: Periodic re-scraping to update content

## Dependencies

### NuGet Packages

```xml
<PackageReference Include="HtmlAgilityPack" Version="1.11.71" />
```

**HtmlAgilityPack**: HTML parsing and DOM manipulation

### .NET Features Used

- `HttpClient` and `HttpClientFactory`
- Async/await patterns
- LINQ for data processing
- Regular expressions for text cleaning
- URI handling and validation

## Example Metadata

After scraping, the document metadata contains:

```json
{
  "OriginalUrl": "https://docs.microsoft.com/azure/openai",
  "NestingLevel": 1,
  "PagesCrawled": [
    "https://docs.microsoft.com/azure/openai",
    "https://docs.microsoft.com/azure/openai/concepts/models",
    "https://docs.microsoft.com/azure/openai/quickstart"
  ],
  "TotalPages": 3,
  "ScrapedAt": "2024-01-15T10:30:00Z"
}
```

This metadata helps track:
- Original source URL
- Crawl configuration
- All pages included
- When content was scraped

---

## Summary

The web scraping feature provides a powerful way to automatically import content from the web into your RAG system. With configurable nesting levels and intelligent link following, you can quickly build a comprehensive knowledge base from online documentation, articles, and other web content.

**Key Benefits:**
- ✅ Automatic content extraction
- ✅ Multi-page crawling
- ✅ Clean, readable text
- ✅ Immediate embedding generation
- ✅ Source tracking and metadata

**Start scraping today!** 🌐🚀
