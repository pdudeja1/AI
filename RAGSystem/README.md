# RAG System - Production-Ready Architecture

## Overview
This is a production-ready Retrieval-Augmented Generation (RAG) system built with Clean Architecture principles, leveraging Azure OpenAI for embeddings and chat completions, SQL Server for vector storage, and ASP.NET Core for the API layer.

## Architecture

### Clean Architecture Layers

```
┌─────────────────────────────────────────────────────────┐
│                    API Layer (Controllers)              │
│  - DocumentsController, ChatController, SearchController│
│  - Middleware (Logging, Exception Handling)             │
│  - Rate Limiting, CORS, Swagger                         │
└─────────────────────────────────────────────────────────┘
                          ↓
┌─────────────────────────────────────────────────────────┐
│              Application Layer (Services)               │
│  - DocumentService, EmbeddingService, RagChatService    │
│  - DTOs, Service Interfaces                             │
│  - Business Logic & Orchestration                       │
└─────────────────────────────────────────────────────────┘
                          ↓
┌─────────────────────────────────────────────────────────┐
│           Infrastructure Layer (Data Access)            │
│  - Dapper Repositories (SQL Server)                     │
│  - Azure OpenAI Service Integration                     │
│  - Cache Service (In-Memory)                            │
└─────────────────────────────────────────────────────────┘
                          ↓
┌─────────────────────────────────────────────────────────┐
│                 Domain Layer (Core)                     │
│  - Entities (Document, DocumentEmbedding, ChatHistory)  │
│  - Repository Interfaces                                │
│  - Domain Logic                                         │
└─────────────────────────────────────────────────────────┘
```

## Folder Structure

```
RAGSystem/
├── Domain/
│   ├── Entities/
│   │   ├── Document.cs
│   │   ├── DocumentEmbedding.cs
│   │   └── ChatHistory.cs
│   └── Interfaces/
│       ├── IDocumentRepository.cs
│       ├── IDocumentEmbeddingRepository.cs
│       └── IChatHistoryRepository.cs
│
├── Application/
│   ├── DTOs/
│   │   ├── ChatDTOs.cs
│   │   ├── DocumentDTOs.cs
│   │   ├── EmbeddingDTOs.cs
│   │   └── CommonDTOs.cs
│   ├── Interfaces/
│   │   ├── IRagChatService.cs
│   │   ├── IDocumentService.cs
│   │   ├── IEmbeddingService.cs
│   │   ├── IAzureOpenAIService.cs
│   │   └── ICacheService.cs
│   └── Services/
│       ├── DocumentService.cs
│       ├── EmbeddingService.cs
│       └── RagChatService.cs
│
├── Infrastructure/
│   ├── Data/
│   │   ├── DbConnectionFactory.cs
│   │   ├── Repositories/
│   │   │   ├── DocumentRepository.cs
│   │   │   ├── DocumentEmbeddingRepository.cs
│   │   │   └── ChatHistoryRepository.cs
│   │   └── Scripts/
│   │       ├── 01_CreateSchema.sql
│   │       └── 02_SeedData.sql
│   └── Services/
│       ├── AzureOpenAIService.cs
│       └── CacheService.cs
│
├── Controllers/
│   ├── DocumentsController.cs
│   ├── ChatController.cs
│   └── SearchController.cs
│
├── Middleware/
│   ├── RequestLoggingMiddleware.cs
│   └── ExceptionHandlingMiddleware.cs
│
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
└── RAGSystem.csproj
```

## Technology Stack

- **Framework**: ASP.NET Core (.NET 10)
- **AI Services**: Azure OpenAI (Chat + Embeddings)
- **Database**: SQL Server
- **ORM**: Dapper (lightweight, high-performance)
- **Logging**: Serilog (Console + File)
- **Caching**: In-Memory Cache
- **Rate Limiting**: ASP.NET Core Rate Limiting
- **API Documentation**: Swagger/OpenAPI

## Key Features

### 1. Document Management
- Create, read, update, delete documents
- Search documents by title
- Automatic embedding generation
- Soft delete pattern

### 2. Vector Embeddings
- Automatic text chunking (500 words with 50-word overlap)
- Azure OpenAI embeddings generation
- Vector storage in SQL Server
- Cosine similarity search

### 3. RAG Chat
- Context-aware responses using document embeddings
- Conversation history tracking
- Source citation in responses
- Session management
- Token usage tracking

### 4. Enterprise Features
- **Rate Limiting**: IP-based throttling (100 requests/minute)
- **Caching**: In-memory caching with configurable expiration
- **Logging**: Structured logging with Serilog
- **Error Handling**: Global exception middleware
- **Health Checks**: Built-in health endpoint
- **CORS**: Configured for cross-origin requests
- **Swagger**: Interactive API documentation

## Database Schema

### Documents Table
```sql
- Id (UNIQUEIDENTIFIER, PK)
- Title (NVARCHAR(500))
- Content (NVARCHAR(MAX))
- Metadata (NVARCHAR(MAX), nullable)
- Source (NVARCHAR(255))
- CreatedAt (DATETIME2)
- UpdatedAt (DATETIME2, nullable)
- IsActive (BIT)
```

### DocumentEmbeddings Table
```sql
- Id (UNIQUEIDENTIFIER, PK)
- DocumentId (UNIQUEIDENTIFIER, FK)
- ChunkText (NVARCHAR(MAX))
- ChunkIndex (INT)
- EmbeddingVector (VARBINARY(MAX))
- CreatedAt (DATETIME2)
```

### ChatHistory Table
```sql
- Id (UNIQUEIDENTIFIER, PK)
- SessionId (NVARCHAR(255))
- Role (NVARCHAR(50))
- Message (NVARCHAR(MAX))
- Timestamp (DATETIME2)
- Metadata (NVARCHAR(MAX), nullable)
```

## Configuration

Update `appsettings.json` with your configuration:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=your-server;Database=RAGSystemDB;..."
  },
  "AzureOpenAI": {
    "Endpoint": "https://your-resource.openai.azure.com/",
    "ApiKey": "your-api-key",
    "ChatDeploymentName": "gpt-4",
    "EmbeddingDeploymentName": "text-embedding-ada-002"
  }
}
```

## Setup Instructions

### 1. Database Setup
```bash
# Run the SQL scripts
sqlcmd -S localhost -d master -i Infrastructure/Data/Scripts/01_CreateSchema.sql
sqlcmd -S localhost -d RAGSystemDB -i Infrastructure/Data/Scripts/02_SeedData.sql
```

### 2. Azure OpenAI Setup
1. Create an Azure OpenAI resource
2. Deploy `gpt-4` and `text-embedding-ada-002` models
3. Update configuration with endpoint and API key

### 3. Run the Application
```bash
dotnet restore
dotnet build
dotnet run
```

### 4. Access Swagger
Navigate to: `https://localhost:5001` (or configured port)

## API Endpoints

### Documents
- `GET /api/documents` - List documents (paginated)
- `GET /api/documents/{id}` - Get document by ID
- `POST /api/documents` - Create document
- `PUT /api/documents/{id}` - Update document
- `DELETE /api/documents/{id}` - Delete document
- `GET /api/documents/search?query={term}` - Search documents
- `POST /api/documents/{id}/embeddings` - Generate embeddings

### Chat
- `POST /api/chat` - Send chat message (RAG-enabled)
- `DELETE /api/chat/sessions/{sessionId}` - Clear chat history

### Search
- `POST /api/search/semantic` - Semantic search using embeddings

### Health
- `GET /health` - Health check endpoint

## Design Patterns Used

1. **Repository Pattern**: Data access abstraction
2. **Dependency Injection**: Loose coupling
3. **Service Layer Pattern**: Business logic separation
4. **DTO Pattern**: Data transfer objects
5. **Factory Pattern**: Database connection creation
6. **Middleware Pattern**: Cross-cutting concerns
7. **Options Pattern**: Configuration management

## Best Practices Implemented

✅ Clean Architecture with clear layer separation  
✅ SOLID principles  
✅ Async/await throughout  
✅ Proper error handling and logging  
✅ Input validation  
✅ Rate limiting for API protection  
✅ Caching for performance  
✅ Structured logging with Serilog  
✅ Health checks  
✅ API versioning ready  
✅ Swagger documentation  
✅ Cancellation token support  
✅ Transaction support for batch operations  
✅ Soft delete pattern  
✅ Pagination support  

## Performance Considerations

- **Caching**: Documents cached for 10 minutes
- **Chunking**: Efficient text processing with overlap
- **Batch Operations**: Bulk embedding insertion with transactions
- **Connection Pooling**: SQL Server connection pooling enabled
- **Rate Limiting**: Prevents API abuse
- **Async Operations**: Non-blocking I/O throughout

## Security Considerations

- API Key management via configuration (use Azure Key Vault in production)
- SQL injection prevention via Dapper parameterization
- HTTPS enforcement
- CORS configuration
- Rate limiting per IP
- Input validation on all endpoints

## Monitoring & Observability

- Structured logging with Serilog
- Request/response logging middleware
- Performance tracking (request duration)
- Token usage tracking
- Health check endpoint

## Scalability

This architecture supports:
- Horizontal scaling (stateless API)
- Database read replicas
- Distributed caching (Redis) - easy to swap
- Message queue integration for background jobs
- Multiple Azure OpenAI instances

## Next Steps for Production

1. **Azure Key Vault**: Store secrets securely
2. **Application Insights**: Enhanced monitoring
3. **Redis Cache**: Distributed caching
4. **Azure SQL**: Managed database
5. **Container Support**: Docker/Kubernetes deployment
6. **CI/CD Pipeline**: Automated deployments
7. **Authentication**: Azure AD B2C or OAuth2
8. **API Gateway**: Azure API Management
9. **Vector Database**: Consider Pinecone, Weaviate, or Azure Cognitive Search
10. **Background Jobs**: Hangfire or Azure Functions for async embedding generation

## License
MIT License
