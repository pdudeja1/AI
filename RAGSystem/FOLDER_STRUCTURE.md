# 📁 RAG System - Complete Folder Structure

## Project Structure Overview

```
RAGSystem/
│
├── 📂 Domain/                           # Core Business Layer
│   ├── 📂 Entities/
│   │   ├── 📄 Document.cs              # Document entity
│   │   ├── 📄 DocumentEmbedding.cs     # Embedding entity with vector
│   │   └── 📄 ChatHistory.cs           # Chat conversation entity
│   │
│   └── 📂 Interfaces/
│       ├── 📄 IDocumentRepository.cs           # Document data access contract
│       ├── 📄 IDocumentEmbeddingRepository.cs  # Embedding data access contract
│       └── 📄 IChatHistoryRepository.cs        # Chat history data access contract
│
├── 📂 Application/                      # Application Business Logic Layer
│   ├── 📂 DTOs/
│   │   ├── 📄 ChatDTOs.cs              # Chat request/response models
│   │   ├── 📄 DocumentDTOs.cs          # Document transfer objects
│   │   ├── 📄 EmbeddingDTOs.cs         # Embedding operation models
│   │   └── 📄 CommonDTOs.cs            # Shared response wrappers
│   │
│   ├── 📂 Interfaces/
│   │   ├── 📄 IRagChatService.cs       # RAG chat operations interface
│   │   ├── 📄 IDocumentService.cs      # Document management interface
│   │   ├── 📄 IEmbeddingService.cs     # Embedding generation interface
│   │   ├── 📄 IAzureOpenAIService.cs   # Azure OpenAI client interface
│   │   └── 📄 ICacheService.cs         # Caching interface
│   │
│   └── 📂 Services/
│       ├── 📄 DocumentService.cs       # Document CRUD + caching
│       ├── 📄 EmbeddingService.cs      # Embedding generation + search
│       └── 📄 RagChatService.cs        # RAG orchestration service
│
├── 📂 Infrastructure/                   # External Concerns Layer
│   ├── 📂 Data/
│   │   ├── 📄 DbConnectionFactory.cs   # SQL connection factory
│   │   │
│   │   ├── 📂 Repositories/
│   │   │   ├── 📄 DocumentRepository.cs            # Dapper implementation
│   │   │   ├── 📄 DocumentEmbeddingRepository.cs  # Vector storage with Dapper
│   │   │   └── 📄 ChatHistoryRepository.cs         # Chat history persistence
│   │   │
│   │   └── 📂 Scripts/
│   │       ├── 📄 01_CreateSchema.sql  # Database schema creation
│   │       └── 📄 02_SeedData.sql      # Sample data insertion
│   │
│   └── 📂 Services/
│       ├── 📄 AzureOpenAIService.cs    # Azure OpenAI integration
│       └── 📄 CacheService.cs          # In-memory cache implementation
│
├── 📂 Controllers/                      # API Endpoints Layer
│   ├── 📄 DocumentsController.cs       # Document CRUD + embedding endpoints
│   ├── 📄 ChatController.cs            # RAG chat endpoints
│   └── 📄 SearchController.cs          # Semantic search endpoints
│
├── 📂 Middleware/                       # Cross-Cutting Concerns
│   ├── 📄 RequestLoggingMiddleware.cs  # Request/response logging
│   └── 📄 ExceptionHandlingMiddleware.cs # Global error handling
│
├── 📂 logs/                             # Serilog output directory
│   └── ragsystem-YYYYMMDD.txt
│
├── 📄 Program.cs                        # Application entry point + DI setup
├── 📄 appsettings.json                  # Production configuration
├── 📄 appsettings.Development.json      # Development configuration
├── 📄 RAGSystem.csproj                  # Project file with NuGet packages
│
├── 📄 README.md                         # Complete documentation
├── 📄 ARCHITECTURE.md                   # System design & flow diagrams
├── 📄 QUICKSTART.md                     # Setup guide
├── 📄 FOLDER_STRUCTURE.md               # This file
└── 📄 .gitignore                        # Git ignore rules
```

## Layer Responsibilities

### 🎯 Domain Layer (Core)
**Purpose**: Contains the core business entities and contracts  
**Dependencies**: None (Pure business logic)  
**Key Files**:
- Entities define the data model
- Interfaces define contracts for data access

### 🔧 Application Layer (Use Cases)
**Purpose**: Implements business logic and orchestrates workflows  
**Dependencies**: Domain Layer only  
**Key Files**:
- Services implement business workflows
- DTOs define data transfer contracts
- Interfaces define service contracts

### 🏗️ Infrastructure Layer (Technical Implementation)
**Purpose**: Handles external dependencies and persistence  
**Dependencies**: Domain + Application layers  
**Key Files**:
- Repositories implement data access using Dapper
- Azure OpenAI service wraps AI calls
- Database scripts for schema management

### 🌐 API Layer (Presentation)
**Purpose**: Exposes HTTP endpoints and handles requests  
**Dependencies**: Application layer  
**Key Files**:
- Controllers map HTTP to service calls
- Middleware handles cross-cutting concerns
- Program.cs configures dependency injection

## File Count Summary

| Layer         | Folders | Files | Lines of Code (approx) |
|---------------|---------|-------|------------------------|
| Domain        | 2       | 6     | ~150                   |
| Application   | 3       | 10    | ~800                   |
| Infrastructure| 3       | 7     | ~650                   |
| API/Controllers| 1      | 3     | ~300                   |
| Middleware    | 1       | 2     | ~100                   |
| Configuration | -       | 3     | ~100                   |
| **Total**     | **10**  | **31**| **~2,100**            |

## Technology Stack by Layer

```
┌─────────────────────────────────────────────────┐
│ API Layer                                       │
│ • ASP.NET Core Controllers                      │
│ • Swagger/OpenAPI                               │
│ • Serilog                                       │
└────────────┬────────────────────────────────────┘
             │
┌────────────▼────────────────────────────────────┐
│ Application Layer                               │
│ • C# Services                                   │
│ • DTOs (Records)                                │
└────────────┬────────────────────────────────────┘
             │
┌────────────▼────────────────────────────────────┐
│ Infrastructure Layer                            │
│ • Dapper (SQL Server)                           │
│ • Azure.AI.OpenAI SDK                           │
│ • IMemoryCache                                  │
└────────────┬────────────────────────────────────┘
             │
┌────────────▼────────────────────────────────────┐
│ Domain Layer                                    │
│ • Pure C# classes                               │
│ • Interfaces only                               │
└─────────────────────────────────────────────────┘
```

## NuGet Packages Used

### Core Framework
- `Microsoft.AspNetCore.OpenApi` (10.0.3)
- `Microsoft.Extensions.Caching.Memory` (10.0.3)

### Data Access
- `Dapper` (2.1.35) - Lightweight ORM
- `Microsoft.Data.SqlClient` (5.2.2) - SQL Server driver

### AI Services
- `Azure.AI.OpenAI` (2.1.0) - Azure OpenAI integration

### Logging
- `Serilog.AspNetCore` (8.0.3) - Structured logging
- `Serilog.Sinks.Console` (6.0.0) - Console output
- `Serilog.Sinks.File` (6.0.0) - File output

### API Documentation
- `Swashbuckle.AspNetCore` (7.2.0) - Swagger UI

## Key Design Decisions

### ✅ Clean Architecture
- Clear separation of concerns
- Dependency inversion principle
- Testability through interfaces

### ✅ Dapper over Entity Framework
- Lightweight and fast
- Full SQL control for vector operations
- Better performance for read-heavy workloads

### ✅ In-Memory Caching
- Simple to set up
- No external dependencies
- Easy to swap with Redis later

### ✅ Async/Await Throughout
- Non-blocking I/O operations
- Better resource utilization
- Scalability support

### ✅ Repository Pattern
- Abstraction over data access
- Easy to test with mocks
- Swappable data stores

## Configuration Files

### appsettings.json
Contains:
- Connection strings
- Azure OpenAI configuration
- Logging levels
- Cache settings

### appsettings.Development.json
Development-specific overrides:
- Local database
- Debug logging levels
- Development API keys

## Database Scripts

### 01_CreateSchema.sql
- Creates RAGSystemDB database
- Defines 3 tables with indexes
- Foreign key relationships

### 02_SeedData.sql
- Sample document insertion
- Sample chat history
- For testing and demonstration

## Entry Point Flow

```
Program.cs
    ↓
Configure Serilog
    ↓
Register Services (DI)
    ↓
Configure Middleware Pipeline
    ↓
Map Endpoints
    ↓
Run Application
```

## Middleware Pipeline Order

```
Request
  ↓
ExceptionHandlingMiddleware (catches all errors)
  ↓
RequestLoggingMiddleware (logs duration)
  ↓
Swagger (if development)
  ↓
CORS
  ↓
Authorization
  ↓
Controllers
  ↓
Response
```

## Next Steps for Extension

Want to add more features? Here's where to add them:

| Feature | Layer | Files to Modify |
|---------|-------|-----------------|
| New Entity | Domain | Add to Entities/, create IRepository |
| New Business Logic | Application | Add Service class + Interface |
| New Data Source | Infrastructure | Add Repository implementation |
| New Endpoint | API | Add Controller method |
| New Middleware | API | Add to Middleware/ folder |

## Enterprise Patterns Implemented

✅ Repository Pattern  
✅ Dependency Injection  
✅ Service Layer Pattern  
✅ DTO Pattern  
✅ Factory Pattern (DbConnectionFactory)  
✅ Middleware Pattern  
✅ Options Pattern (Configuration)  
✅ CQRS-lite (Read/Write separation in repos)  

---

**Total Project Size**: ~2,100 lines of production-ready C# code  
**Estimated Setup Time**: 15-30 minutes  
**Scalability**: Supports horizontal scaling, distributed caching, and load balancing
