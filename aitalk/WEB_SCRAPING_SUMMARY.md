# 🌐 Web Scraping Feature - Implementation Summary

## ✅ What Was Added

### Backend (RAGSystem API)

1. **New NuGet Package**
   - `HtmlAgilityPack` (v1.11.71) - For HTML parsing

2. **New Files Created**
   - `Application/Interfaces/IWebScraperService.cs` - Service interface
   - `Application/Services/WebScraperService.cs` - Web scraping implementation

3. **Updated Files**
   - `Application/DTOs/DocumentDTOs.cs` - Added `CreateDocumentFromUrlRequest` and `WebScrapingResult`
   - `Controllers/DocumentsController.cs` - Added `POST /api/documents/from-url` endpoint
   - `Program.cs` - Registered `WebScraperService` and configured `HttpClient`

### Frontend (AI Talk Web UI)

1. **Updated Files**
   - `Models/DocumentModels.cs` - Added `CreateDocumentFromUrlRequest`
   - `Services/RagSystemApiClient.cs` - Added `CreateDocumentFromUrlAsync` method
   - `Pages/Documents.cshtml` - Added "Add from URL" modal with form
   - `Pages/Documents.cshtml.cs` - Added `OnPostCreateFromUrlAsync` handler

## 🎯 Features

### Web Scraping Capabilities

| Feature | Description |
|---------|-------------|
| **Single Page** | Scrape content from one URL (nesting level 0) |
| **Direct Links** | Follow all links on the page (nesting level 1) |
| **Deep Crawl** | Crawl 2-3 levels deep for comprehensive coverage |
| **Same-Domain Only** | Only follows links from the same domain (security) |
| **Smart Filtering** | Skips PDFs, images, auth pages, etc. |
| **Max Pages Limit** | Configurable limit to prevent runaway crawling |
| **Clean Text** | Removes scripts, styles, nav, headers, footers |
| **Auto-Title** | Extracts title from `<title>` or `<h1>` tag |
| **Metadata Tracking** | Stores all crawled URLs and scraping config |
| **Background Embedding** | Optional automatic embedding generation |

## 🚀 How to Use

### Web UI (Recommended)

1. Navigate to `/documents`
2. Click **"Add from URL"** (green button)
3. Fill in:
   - **URL**: `https://example.com/article`
   - **Nesting Level**: `0` to `3` (how deep to crawl)
   - **Max Pages**: `5` to `50` (limit number of pages)
   - **Generate Embeddings**: Check to auto-generate
4. Click **"Scrape & Save"**
5. Wait for success message

### API (cURL)

```bash
curl -X POST http://localhost:5185/api/documents/from-url \
  -H "Content-Type: application/json" \
  -d '{
    "url": "https://docs.microsoft.com/azure/openai",
    "nestingLevel": 1,
    "maxPages": 10,
    "generateEmbeddings": true
  }'
```

## 📊 Nesting Level Guide

| Level | Description | Pages Scraped | Estimated Time |
|-------|-------------|---------------|----------------|
| **0** | Only the provided URL | 1 | 1-5 seconds |
| **1** | URL + all direct links | 1-20 | 5-30 seconds |
| **2** | Two levels deep | 1-50+ | 30-120 seconds |
| **3** | Three levels deep | 1-100+ | 1-5 minutes |

*Actual pages depend on how many links are on each page.*

## 🛡️ Security & Safety

### Built-in Protections

- ✅ Same-domain restriction (no external links)
- ✅ URL validation before scraping
- ✅ Max pages limit (prevents runaway)
- ✅ 30-second timeout per page
- ✅ Skip non-content URLs (login, cart, PDFs)
- ✅ HTML cleaning (removes scripts/styles)

### Best Practices

- Only scrape sites you have permission to scrape
- Start with `nestingLevel: 0` to test
- Use reasonable `maxPages` limits
- Respect website terms of service
- Be aware of copyright/licensing

## 📝 Example Use Cases

### 1. Import Documentation

```
URL: https://docs.python.org/3/tutorial/
Nesting Level: 2
Max Pages: 30
```
→ Scrapes entire Python tutorial with sub-sections

### 2. Blog Post Series

```
URL: https://myblog.com/category/ai
Nesting Level: 1
Max Pages: 20
```
→ Scrapes category page + all linked articles

### 3. Single Article

```
URL: https://example.com/article/ai-introduction
Nesting Level: 0
Max Pages: 1
```
→ Scrapes only that specific article

## ⚙️ Technical Details

### How It Works

1. **Validate URL** - Check format and protocol
2. **Download HTML** - Use HttpClient to fetch page
3. **Parse HTML** - Use HtmlAgilityPack to parse DOM
4. **Extract Content** - Find main content areas, extract text
5. **Clean Text** - Remove whitespace, decode entities
6. **Extract Links** - Find all `<a href>` tags (if nesting enabled)
7. **Filter Links** - Same-domain, skip non-content
8. **Recursive Crawl** - Follow links up to depth limit
9. **Combine Content** - Merge all pages with separators
10. **Create Document** - Save to database with metadata
11. **Generate Embeddings** - Background task if enabled

### Content Extraction Strategy

```
Priority 1: <main> or <article> tags
Priority 2: <div class="content"> or <div id="content">
Priority 3: <body> content
```

Removes: `<script>`, `<style>`, `<nav>`, `<header>`, `<footer>`

## 🔧 Configuration

### Adjust Timeout (Program.cs)

```csharp
builder.Services.AddHttpClient("WebScraper", client =>
{
    client.Timeout = TimeSpan.FromSeconds(30); // Change this
});
```

### Custom Content Selectors (WebScraperService.cs)

```csharp
var contentNodes = htmlDoc.DocumentNode.SelectNodes(
    "//main|//article|//your-custom-selector");
```

### Add Skip Patterns (WebScraperService.cs)

```csharp
var skipPatterns = new[]
{
    ".pdf", ".zip", "/login", "/admin",
    // Add your patterns here
};
```

## ⚠️ Limitations

### Current Limitations

| Limitation | Impact | Workaround |
|------------|--------|------------|
| No JavaScript execution | Can't scrape JS-rendered sites | Save HTML manually or use Puppeteer |
| No authentication | Can't access logged-in content | Manual content upload |
| Static HTML only | No AJAX/dynamic content | Use browser save-as |
| No robots.txt check | May violate crawl rules | Manual review |
| No rate limiting | May overwhelm servers | Add delays manually |

### Planned Improvements

- [ ] JavaScript rendering (Puppeteer/Playwright)
- [ ] robots.txt compliance
- [ ] Rate limiting and delays
- [ ] Sitemap support
- [ ] Custom CSS selectors
- [ ] PDF text extraction
- [ ] Progress reporting (SignalR)

## 🐛 Troubleshooting

### "No content extracted"

**Cause**: Page is JS-rendered or has no text
**Solution**: Try viewing source - if no content visible, use manual upload

### "Scraping too slow"

**Cause**: Too many pages or slow servers
**Solution**: Reduce `nestingLevel` or `maxPages`

### "Some pages missing"

**Cause**: Different domain or skip patterns
**Solution**: Check logs, verify same-domain, adjust `maxPages`

### "Error scraping URL"

**Cause**: Invalid URL, timeout, or network error
**Solution**: Check URL format, try again, check logs

## 📚 Documentation

Full documentation available in:
- `WEB_SCRAPING_FEATURE.md` - Complete feature guide
- `API_REFERENCE.md` - API endpoint details
- `README.md` - Main project documentation

## 🎉 Testing

### Quick Test

1. **Start RAGSystem**: `cd RAGSystem && dotnet run`
2. **Start AI Talk**: `cd aitalk && dotnet run`
3. **Open browser**: `https://localhost:7292/documents`
4. **Click "Add from URL"**
5. **Test URL**: `https://example.com`
6. **Nesting**: `0` (single page test)
7. **Click "Scrape & Save"**
8. **Verify**: Document appears in list

### Example Test URLs

- ✅ **Simple**: `https://example.com` (clean, simple HTML)
- ✅ **Documentation**: `https://docs.python.org/3/tutorial/` (good structure)
- ✅ **Blog**: Any blog post URL
- ❌ **Avoid**: JavaScript-heavy sites (won't work)

## 🎯 Success Criteria

✅ **Backend Build**: Successful
✅ **Frontend Build**: Successful  
✅ **New Endpoint**: `POST /api/documents/from-url`  
✅ **UI Modal**: "Add from URL" button and form  
✅ **Documentation**: Complete feature docs  
✅ **Error Handling**: Comprehensive try-catch  
✅ **Logging**: Structured logging throughout  

## 📦 Files Summary

### New Files (2)
- `Application/Interfaces/IWebScraperService.cs`
- `Application/Services/WebScraperService.cs`
- `WEB_SCRAPING_FEATURE.md`

### Updated Files (8)
- `RAGSystem.csproj` (added HtmlAgilityPack)
- `Application/DTOs/DocumentDTOs.cs`
- `Controllers/DocumentsController.cs`
- `Program.cs`
- `../aitalk/Models/DocumentModels.cs`
- `../aitalk/Services/RagSystemApiClient.cs`
- `../aitalk/Pages/Documents.cshtml`
- `../aitalk/Pages/Documents.cshtml.cs`

---

## 🚀 Ready to Use!

The web scraping feature is **fully implemented and ready to use**!

1. ✅ Backend API supports URL-based document creation
2. ✅ Web UI has "Add from URL" button
3. ✅ Configurable nesting levels (0-3)
4. ✅ Smart content extraction
5. ✅ Automatic embedding generation
6. ✅ Comprehensive error handling
7. ✅ Full documentation

**Start scraping websites to build your knowledge base!** 🌐📚
