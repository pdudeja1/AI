# AI Talk + RAG System - Complete Architecture

## System Overview

```
┌─────────────────────────────────────────────────────────────────────┐
│                         USER BROWSER                                │
│                      https://localhost:7292                         │
└────────────────────────────┬────────────────────────────────────────┘
                             │
                             │ HTTP/HTTPS
                             ↓
┌─────────────────────────────────────────────────────────────────────┐
│                      AI TALK WEB UI                                 │
│                   ASP.NET Core Razor Pages                          │
│                                                                     │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐            │
│  │   Home       │  │    Chat      │  │  Documents   │            │
│  │   Page       │  │    Page      │  │     Page     │            │
│  └──────────────┘  └──────────────┘  └──────────────┘            │
│                                                                     │
│  ┌──────────────┐  ┌──────────────────────────────────────────┐  │
│  │   Search     │  │     RagSystemApiClient Service           │  │
│  │   Page       │  │  (HTTP Client for API Communication)     │  │
│  └──────────────┘  └──────────────────────────────────────────┘  │
└────────────────────────────┬────────────────────────────────────────┘
                             │
                             │ HTTP REST API Calls
                             │
┌────────────────────────────▼────────────────────────────────────────┐
│                      RAG SYSTEM API                                 │
│                   http://localhost:5185                             │
│                                                                     │
│  ┌───────────────────────────────────────────────────────────────┐ │
│  │                     API Controllers                            │ │
│  │  ┌──────────┐  ┌──────────┐  ┌──────────┐                   │ │
│  │  │Documents │  │   Chat   │  │  Search  │                   │ │
│  │  │Controller│  │Controller│  │Controller│                   │ │
│  │  └──────────┘  └──────────┘  └──────────┘                   │ │
│  └───────────────────────────────────────────────────────────────┘ │
│                             ↓                                       │
│  ┌───────────────────────────────────────────────────────────────┐ │
│  │                 Application Services                           │ │
│  │  ┌────────────┐  ┌────────────┐  ┌────────────┐             │ │
│  │  │ Document   │  │  RAG Chat  │  │ Embedding  │             │ │
│  │  │  Service   │  │  Service   │  │  Service   │             │ │
│  │  └────────────┘  └────────────┘  └────────────┘             │ │
│  └───────────────────────────────────────────────────────────────┘ │
│                             ↓                                       │
│  ┌───────────────────────────────────────────────────────────────┐ │
│  │             Infrastructure Services                            │ │
│  │  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐          │ │
│  │  │Azure OpenAI │  │  Dapper     │  │   Cache     │          │ │
│  │  │  Service    │  │ Repositories│  │  Service    │          │ │
│  │  └─────────────┘  └─────────────┘  └─────────────┘          │ │
│  └───────────────────────────────────────────────────────────────┘ │
└────────────────┬──────────────────────────┬──────────────────────┬─┘
                 │                          │                      │
                 ↓                          ↓                      ↓
    ┌────────────────────┐    ┌────────────────────┐    ┌──────────────┐
    │   Azure OpenAI     │    │   SQL Server       │    │  In-Memory   │
    │   - GPT-4          │    │   - Documents      │    │    Cache     │
    │   - Embeddings     │    │   - Embeddings     │    │              │
    │   (ada-002)        │    │   - Chat History   │    │              │
    └────────────────────┘    └────────────────────┘    └──────────────┘
```

## Data Flow

### 1. Upload Document Flow

```
User (Browser)
    │
    │ 1. Fill form & click "Save Document"
    ↓
AI Talk UI
 Documents Page
    │
    │ 2. POST /documents
    ↓
RAG System API
 DocumentsController
    │
    │ 3. CreateDocumentAsync()
    ↓
 DocumentService
    │
    │ 4. Create entity & save
    ↓
 DocumentRepository
    │
    │ 5. INSERT INTO Documents
    ↓
SQL Server
    │
    │ 6. Return Document ID
    ↓
User sees success message

    │
    │ 7. POST /documents/{id}/embeddings
    ↓
 EmbeddingService
    │
    │ 8. Chunk text (500 words + 50 overlap)
    ↓
Azure OpenAI
    │
    │ 9. Generate embeddings for each chunk
    ↓
 EmbeddingRepository
    │
    │ 10. Batch INSERT INTO DocumentEmbeddings
    ↓
SQL Server
```

### 2. Chat Flow

```
User (Browser)
    │
    │ 1. Type question & click "Send"
    ↓
AI Talk UI
 Chat Page
    │
    │ 2. POST /api/chat
    │    { sessionId, question, maxContextChunks: 5 }
    ↓
RAG System API
 ChatController
    │
    │ 3. ProcessChatAsync()
    ↓
 RagChatService
    │
    ├─→ 4a. Generate query embedding
    │       ↓
    │   Azure OpenAI (Embedding)
    │
    ├─→ 4b. Search similar chunks
    │       ↓
    │   DocumentEmbeddingRepository
    │       ↓
    │   SQL Server (Vector Search)
    │
    ├─→ 4c. Build context from chunks
    │
    ├─→ 4d. Get conversation history
    │       ↓
    │   ChatHistoryRepository
    │
    └─→ 4e. Generate response
            ↓
        Azure OpenAI (GPT-4)
            │
            │ 5. Return answer + sources + tokens
            ↓
User sees AI response with citations
```

### 3. Search Flow

```
User (Browser)
    │
    │ 1. Enter query & click "Search"
    ↓
AI Talk UI
 Search Page
    │
    │ 2. POST /api/search/semantic
    │    { query, topK: 10 }
    ↓
RAG System API
 SearchController
    │
    │ 3. SearchSimilarDocumentsAsync()
    ↓
 EmbeddingService
    │
    ├─→ 4a. Generate query embedding
    │       ↓
    │   Azure OpenAI (Embedding)
    │
    └─→ 4b. Search similar embeddings
            ↓
        DocumentEmbeddingRepository
            ↓
        SQL Server (Cosine Similarity)
            │
            │ 5. Return ranked results
            ↓
User sees search results with similarity scores
```

## Technology Stack

### Frontend (AI Talk)
```
┌─────────────────────────────┐
│ ASP.NET Core Razor Pages    │
│ Bootstrap 5.3               │
│ Bootstrap Icons             │
│ JavaScript (Vanilla)        │
│ HTML5 / CSS3                │
└─────────────────────────────┘
```

### Backend (RAG System API)
```
┌─────────────────────────────┐
│ ASP.NET Core Web API        │
│ Clean Architecture          │
│ Dapper (Micro-ORM)          │
│ Serilog (Logging)           │
│ IMemoryCache                │
└─────────────────────────────┘
```

### External Services
```
┌─────────────────────────────┐
│ Azure OpenAI Service        │
│  - gpt-4o                   │
│  - text-embedding-ada-002   │
└─────────────────────────────┘

┌─────────────────────────────┐
│ SQL Server                  │
│  - Documents table          │
│  - DocumentEmbeddings table │
│  - ChatHistory table        │
└─────────────────────────────┘
```

## Port Configuration

```
Development Environment:

┌────────────────────┬─────────┬─────────┐
│ Application        │  HTTP   │ HTTPS   │
├────────────────────┼─────────┼─────────┤
│ AI Talk Web UI     │  5292   │  7292   │
│ RAG System API     │  5185   │  7100   │
└────────────────────┴─────────┴─────────┘
```

## Security Layers

```
┌──────────────────────────────────┐
│   1. HTTPS Encryption            │  (In Production)
└──────────────────────────────────┘
           ↓
┌──────────────────────────────────┐
│   2. CORS Policy                 │  (Configured)
└──────────────────────────────────┘
           ↓
┌──────────────────────────────────┐
│   3. Input Validation            │  (Model validation)
└──────────────────────────────────┘
           ↓
┌──────────────────────────────────┐
│   4. SQL Injection Prevention    │  (Dapper params)
└──────────────────────────────────┘
           ↓
┌──────────────────────────────────┐
│   5. Error Handling Middleware   │  (Global catching)
└──────────────────────────────────┘
```

## Scalability Design

```
Current: Single Instance
┌───────────┐      ┌────────────┐
│ AI Talk   │ ───► │ RAG API    │
└───────────┘      └────────────┘

Future: Load Balanced
┌───────────┐      ┌────────────┐
│ AI Talk 1 │ ───► │            │
├───────────┤      │ Load       │      ┌────────────┐
│ AI Talk 2 │ ───► │ Balancer   │ ───► │ RAG API 1  │
├───────────┤      │            │      ├────────────┤
│ AI Talk 3 │ ───► │            │      │ RAG API 2  │
└───────────┘      └────────────┘      └────────────┘
                                              ↓
                                        ┌────────────┐
                                        │  Redis     │
                                        │  Cache     │
                                        └────────────┘
                                              ↓
                                        ┌────────────┐
                                        │ SQL Server │
                                        │ (Replica)  │
                                        └────────────┘
```

## Deployment Architecture

```
┌──────────────────────────────────────────────────┐
│              Azure Cloud (Future)                │
│                                                  │
│  ┌────────────────────────────────────────────┐ │
│  │        Azure App Service (AI Talk)         │ │
│  └────────────────────────────────────────────┘ │
│                     ↓                            │
│  ┌────────────────────────────────────────────┐ │
│  │    Azure API Management (Optional)         │ │
│  └────────────────────────────────────────────┘ │
│                     ↓                            │
│  ┌────────────────────────────────────────────┐ │
│  │        Azure App Service (RAG API)         │ │
│  └────────────────────────────────────────────┘ │
│                     ↓                            │
│  ┌────────────────────────────────────────────┐ │
│  │           Azure SQL Database               │ │
│  └────────────────────────────────────────────┘ │
│                     ↓                            │
│  ┌────────────────────────────────────────────┐ │
│  │         Azure OpenAI Service               │ │
│  └────────────────────────────────────────────┘ │
│                                                  │
└──────────────────────────────────────────────────┘
```

## File Structure Summary

```
Solution
├── RAGSystem/                  # Backend API
│   ├── Domain/                 # Core entities & interfaces
│   ├── Application/            # Business logic & DTOs
│   ├── Infrastructure/         # Data access & external services
│   ├── Controllers/            # API endpoints
│   └── Middleware/             # Cross-cutting concerns
│
└── aitalk/                     # Frontend Web UI
    ├── Models/                 # View models & DTOs
    ├── Services/               # API client
    ├── Pages/                  # Razor pages
    │   ├── Index.cshtml        # Home
    │   ├── Chat.cshtml         # Chat interface
    │   ├── Documents.cshtml    # Document management
    │   └── Search.cshtml       # Search interface
    └── wwwroot/                # Static files
```

---

**This architecture provides:**
- ✅ Clean separation of concerns
- ✅ Scalable design
- ✅ Maintainable codebase
- ✅ Production-ready features
- ✅ Beautiful user experience
