# RAG System - High-Level Flow Diagram

## System Architecture Diagram

```
┌──────────────────────────────────────────────────────────────────────┐
│                         Client Applications                          │
│              (Web App, Mobile App, Third-party APIs)                 │
└────────────────────────────┬─────────────────────────────────────────┘
                             │
                             │ HTTPS
                             ↓
┌──────────────────────────────────────────────────────────────────────┐
│                        API Gateway Layer                             │
│  ┌────────────────┐  ┌──────────────┐  ┌──────────────────────┐    │
│  │ Rate Limiter   │→│  CORS Policy  │→│  Exception Handler    │    │
│  │ (100 req/min)  │  │              │  │  (Global Middleware)  │    │
│  └────────────────┘  └──────────────┘  └──────────────────────┘    │
│                                                                      │
│  ┌────────────────────────────────────────────────────────────┐    │
│  │              Request Logging Middleware                     │    │
│  │  (Correlation ID, Duration, Status Tracking)               │    │
│  └────────────────────────────────────────────────────────────┘    │
└────────────────────────────┬─────────────────────────────────────────┘
                             │
                             ↓
┌──────────────────────────────────────────────────────────────────────┐
│                        Controllers Layer                             │
│  ┌──────────────────┐  ┌──────────────┐  ┌──────────────────────┐  │
│  │   Documents      │  │     Chat     │  │       Search         │  │
│  │   Controller     │  │  Controller  │  │     Controller       │  │
│  │                  │  │              │  │                      │  │
│  │ • CRUD Ops       │  │ • RAG Chat   │  │ • Semantic Search    │  │
│  │ • Generate       │  │ • History    │  │ • Vector Similarity  │  │
│  │   Embeddings     │  │   Mgmt       │  │                      │  │
│  └────────┬─────────┘  └──────┬───────┘  └──────┬───────────────┘  │
└───────────┼────────────────────┼──────────────────┼──────────────────┘
            │                    │                  │
            ↓                    ↓                  ↓
┌──────────────────────────────────────────────────────────────────────┐
│                      Application Services Layer                      │
│  ┌──────────────────┐  ┌──────────────┐  ┌──────────────────────┐  │
│  │   Document       │  │   RAG Chat   │  │    Embedding         │  │
│  │   Service        │  │   Service    │  │    Service           │  │
│  │                  │  │              │  │                      │  │
│  │ • Orchestration  │  │ • Context    │  │ • Text Chunking      │  │
│  │ • Caching        │  │   Building   │  │ • Vector Gen         │  │
│  │ • Validation     │  │ • History    │  │ • Similarity Calc    │  │
│  └────────┬─────────┘  └──────┬───────┘  └──────┬───────────────┘  │
└───────────┼────────────────────┼──────────────────┼──────────────────┘
            │                    │                  │
            │            ┌───────┴───────┐         │
            │            │               │         │
            ↓            ↓               ↓         ↓
┌──────────────────────────────────────────────────────────────────────┐
│                    Infrastructure Services Layer                     │
│  ┌──────────────────┐  ┌──────────────┐  ┌──────────────────────┐  │
│  │  Cache Service   │  │  Azure       │  │   Repositories       │  │
│  │  (In-Memory)     │  │  OpenAI      │  │   (Dapper)           │  │
│  │                  │  │  Service     │  │                      │  │
│  │ • Get/Set        │  │              │  │ • Document Repo      │  │
│  │ • Expiration     │  │ • Chat       │  │ • Embedding Repo     │  │
│  │ • Invalidation   │  │   Completion │  │ • ChatHistory Repo   │  │
│  │                  │  │ • Embeddings │  │                      │  │
│  └────────┬─────────┘  └──────┬───────┘  └──────┬───────────────┘  │
└───────────┼────────────────────┼──────────────────┼──────────────────┘
            │                    │                  │
            ↓                    ↓                  ↓
┌──────────────────────┐  ┌─────────────────────────────────────────┐
│   Memory Cache       │  │        Azure OpenAI Service            │
│   • 30 min TTL       │  │  ┌────────────────┐ ┌──────────────┐  │
│   • LRU Eviction     │  │  │  GPT-4 Model   │ │ Embedding    │  │
│                      │  │  │  (Chat)        │ │ Model        │  │
└──────────────────────┘  │  └────────────────┘ └──────────────┘  │
                          └─────────────────────────────────────────┘
                                              
            ┌──────────────────────────────────────┐
            │         SQL Server Database          │
            │  ┌────────────────────────────────┐  │
            │  │  Documents Table               │  │
            │  │  • Metadata & Content          │  │
            │  └────────────────────────────────┘  │
            │  ┌────────────────────────────────┐  │
            │  │  DocumentEmbeddings Table      │  │
            │  │  • Vector Storage (VARBINARY)  │  │
            │  │  • Chunk Text & Index          │  │
            │  └────────────────────────────────┘  │
            │  ┌────────────────────────────────┐  │
            │  │  ChatHistory Table             │  │
            │  │  • Session Management          │  │
            │  │  • Conversation Context        │  │
            │  └────────────────────────────────┘  │
            └──────────────────────────────────────┘
```

## RAG Chat Flow (Detailed)

```
┌──────────────────────────────────────────────────────────────────────┐
│                         User Sends Question                          │
│               POST /api/chat { question, sessionId }                 │
└────────────────────────────┬─────────────────────────────────────────┘
                             │
                             ↓
                    ┌────────────────┐
                    │  Rate Limiter  │ ──────→ [429 if exceeded]
                    └────────┬───────┘
                             │
                             ↓
                    ┌────────────────┐
                    │ Chat Controller│
                    └────────┬───────┘
                             │
                             ↓
                    ┌────────────────────┐
                    │  RagChatService    │
                    └────────┬───────────┘
                             │
                ┌────────────┼────────────┐
                │            │            │
                ↓            ↓            ↓
        ┌──────────┐  ┌──────────┐  ┌──────────────┐
        │  Save    │  │ Generate │  │ Get Session  │
        │  User    │  │ Query    │  │ History      │
        │  Message │  │ Embedding│  │ (if enabled) │
        └──────────┘  └────┬─────┘  └──────────────┘
                           │
                           ↓
                ┌──────────────────────┐
                │ Azure OpenAI         │
                │ Embedding API        │
                │ (text-embedding-ada) │
                └──────────┬───────────┘
                           │
                           ↓ [1536-dim vector]
                ┌──────────────────────┐
                │ Vector Similarity    │
                │ Search in DB         │
                │ (Cosine Similarity)  │
                └──────────┬───────────┘
                           │
                           ↓ [Top 5 chunks]
                ┌──────────────────────┐
                │ Build Context        │
                │ from Retrieved       │
                │ Chunks               │
                └──────────┬───────────┘
                           │
                           ↓
                ┌──────────────────────┐
                │ Construct Prompt:    │
                │ • System Prompt      │
                │ • Context (chunks)   │
                │ • Conversation Hist  │
                │ • User Question      │
                └──────────┬───────────┘
                           │
                           ↓
                ┌──────────────────────┐
                │ Azure OpenAI         │
                │ Chat Completion API  │
                │ (GPT-4)              │
                └──────────┬───────────┘
                           │
                           ↓ [AI Response + Tokens]
                ┌──────────────────────┐
                │ Save Assistant       │
                │ Message to History   │
                └──────────┬───────────┘
                           │
                           ↓
                ┌──────────────────────┐
                │ Return Response:     │
                │ • Answer             │
                │ • Source Docs        │
                │ • Token Count        │
                │ • Session ID         │
                └──────────┬───────────┘
                           │
                           ↓
                    ┌──────────────┐
                    │   Client     │
                    └──────────────┘
```

## Document Ingestion Flow

```
┌──────────────────────────────────────────────────────────────────────┐
│                     Upload Document via API                          │
│        POST /api/documents { title, content, source }                │
└────────────────────────────┬─────────────────────────────────────────┘
                             │
                             ↓
                    ┌────────────────────┐
                    │ Documents          │
                    │ Controller         │
                    └────────┬───────────┘
                             │
                             ↓
                    ┌────────────────────┐
                    │ Document Service   │
                    │ • Validate         │
                    │ • Create Entity    │
                    └────────┬───────────┘
                             │
                             ↓
                    ┌────────────────────┐
                    │ Document Repo      │
                    │ INSERT into DB     │
                    └────────┬───────────┘
                             │
                             ↓ [Document ID]
                    ┌────────────────────┐
                    │ Return Document ID │
                    └────────────────────┘
                             
                             
                    ┌────────────────────┐
                    │ Trigger Embedding  │
                    │ Generation         │
                    │ POST /documents/   │
                    │  {id}/embeddings   │
                    └────────┬───────────┘
                             │
                             ↓
                    ┌────────────────────┐
                    │ Embedding Service  │
                    │ • Fetch Document   │
                    └────────┬───────────┘
                             │
                             ↓
                    ┌────────────────────┐
                    │ Chunk Text         │
                    │ • 500 words/chunk  │
                    │ • 50 word overlap  │
                    └────────┬───────────┘
                             │
                             ↓ [Array of chunks]
                    ┌────────────────────┐
                    │ For Each Chunk:    │
                    └────────┬───────────┘
                             │
                             ↓
                    ┌────────────────────┐
                    │ Azure OpenAI       │
                    │ Generate Embedding │
                    │ (1536 dimensions)  │
                    └────────┬───────────┘
                             │
                             ↓
                    ┌────────────────────┐
                    │ Convert to         │
                    │ VARBINARY          │
                    └────────┬───────────┘
                             │
                             ↓
                    ┌────────────────────┐
                    │ Batch Insert       │
                    │ All Embeddings     │
                    │ (Transaction)      │
                    └────────┬───────────┘
                             │
                             ↓
                    ┌────────────────────┐
                    │ Return Success     │
                    │ • Document ID      │
                    │ • Chunks Processed │
                    └────────────────────┘
```

## Dependency Flow

```
Controllers
    ↓ depends on
Application Services
    ↓ depends on
Infrastructure Services + Domain Interfaces
    ↓ implements
Domain Layer (Entities, Interfaces)
```

## Cross-Cutting Concerns

```
┌──────────────────────────────────────┐
│         Every API Request            │
└────────────┬─────────────────────────┘
             │
             ↓
    ┌────────────────┐
    │ Rate Limiter   │ (First)
    └────────┬───────┘
             ↓
    ┌────────────────┐
    │ Exception      │ (Wraps all)
    │ Handler        │
    └────────┬───────┘
             ↓
    ┌────────────────┐
    │ Request        │ (Logging)
    │ Logger         │
    └────────┬───────┘
             ↓
    ┌────────────────┐
    │ CORS           │
    └────────┬───────┘
             ↓
    ┌────────────────┐
    │ Authorization  │
    └────────┬───────┘
             ↓
    ┌────────────────┐
    │ Controller     │
    │ Action         │
    └────────────────┘
```

## Data Access Pattern

```
Service Layer
    ↓
Repository Interface (Domain)
    ↓
Repository Implementation (Infrastructure)
    ↓
DbConnectionFactory
    ↓
Dapper (Micro-ORM)
    ↓
SQL Server
```

This architecture provides:
- **Scalability**: Stateless design, horizontal scaling ready
- **Maintainability**: Clear separation of concerns
- **Testability**: Dependency injection throughout
- **Performance**: Caching, async operations, efficient data access
- **Security**: Rate limiting, input validation, parameterized queries
- **Observability**: Comprehensive logging and monitoring
