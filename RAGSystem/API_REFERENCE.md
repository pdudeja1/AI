# 🚀 RAG System API Reference

## Base URL
```
Development: https://localhost:5001
Production: https://your-domain.com
```

## Authentication
Currently, no authentication is implemented. In production, add:
- Azure AD B2C
- OAuth2/JWT tokens
- API key authentication

---

## 📄 Documents API

### 1. Get All Documents (Paginated)
```http
GET /api/documents?pageNumber=1&pageSize=10
```

**Query Parameters:**
- `pageNumber` (int, optional, default: 1) - Page number
- `pageSize` (int, optional, default: 10, max: 100) - Items per page

**Response:**
```json
{
  "success": true,
  "data": {
    "items": [
      {
        "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
        "title": "Introduction to AI",
        "source": "AI Textbook",
        "createdAt": "2024-01-15T10:30:00Z",
        "isActive": true
      }
    ],
    "pageNumber": 1,
    "pageSize": 10,
    "totalCount": 25,
    "totalPages": 3
  },
  "errorMessage": null,
  "errors": []
}
```

### 2. Get Document by ID
```http
GET /api/documents/{id}
```

**Path Parameters:**
- `id` (guid) - Document ID

**Response:**
```json
{
  "success": true,
  "data": {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "title": "Introduction to AI",
    "content": "Artificial Intelligence is...",
    "source": "AI Textbook",
    "metadata": "{\"author\":\"John Doe\"}",
    "createdAt": "2024-01-15T10:30:00Z",
    "updatedAt": null,
    "isActive": true
  },
  "errorMessage": null
}
```

**Status Codes:**
- `200 OK` - Document found
- `404 Not Found` - Document doesn't exist

### 3. Create Document
```http
POST /api/documents
Content-Type: application/json
```

**Request Body:**
```json
{
  "title": "Machine Learning Basics",
  "content": "Machine learning is a subset of artificial intelligence...",
  "source": "ML Course",
  "metadata": "{\"category\":\"education\"}"
}
```

**Response:**
```json
{
  "success": true,
  "data": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "errorMessage": null
}
```

**Status Codes:**
- `201 Created` - Document created successfully
- `400 Bad Request` - Validation failed

### 4. Update Document
```http
PUT /api/documents/{id}
Content-Type: application/json
```

**Request Body:**
```json
{
  "title": "Updated Title",
  "content": "Updated content...",
  "metadata": "{\"version\":\"2.0\"}"
}
```

**Response:**
```json
{
  "success": true,
  "data": true,
  "errorMessage": null
}
```

**Status Codes:**
- `200 OK` - Updated successfully
- `404 Not Found` - Document doesn't exist

### 5. Delete Document
```http
DELETE /api/documents/{id}
```

**Response:**
```json
{
  "success": true,
  "data": true,
  "errorMessage": null
}
```

**Note:** This performs a soft delete (sets `IsActive = false`)

### 6. Search Documents by Title
```http
GET /api/documents/search?query=machine%20learning
```

**Query Parameters:**
- `query` (string) - Search term (case-insensitive)

**Response:**
```json
{
  "success": true,
  "data": [
    {
      "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "title": "Machine Learning Basics",
      "source": "ML Course",
      "createdAt": "2024-01-15T10:30:00Z",
      "isActive": true
    }
  ]
}
```

### 7. Generate Embeddings for Document
```http
POST /api/documents/{id}/embeddings
```

**Path Parameters:**
- `id` (guid) - Document ID

**Response:**
```json
{
  "success": true,
  "data": {
    "documentId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "chunksProcessed": 15,
    "success": true,
    "errorMessage": null
  }
}
```

**Processing Details:**
- Text is chunked into 500-word segments with 50-word overlap
- Each chunk is embedded using Azure OpenAI
- Embeddings are stored as VARBINARY in SQL Server
- Process may take several seconds for large documents

---

## 💬 Chat API

### 1. Send Chat Message (RAG-enabled)
```http
POST /api/chat
Content-Type: application/json
```

**Request Body:**
```json
{
  "sessionId": "session-123",
  "question": "What is machine learning?",
  "maxContextChunks": 5,
  "includeHistory": true
}
```

**Request Fields:**
- `sessionId` (string, required) - Unique session identifier
- `question` (string, required) - User's question
- `maxContextChunks` (int, optional, default: 5) - Number of relevant chunks to retrieve
- `includeHistory` (bool, optional, default: true) - Include conversation history

**Response:**
```json
{
  "answer": "Machine learning is a subset of artificial intelligence that enables systems to learn and improve from experience without being explicitly programmed...",
  "sourceDocuments": [
    "Machine Learning Basics",
    "AI Fundamentals"
  ],
  "sessionId": "session-123",
  "tokensUsed": 450
}
```

**Response Fields:**
- `answer` - AI-generated response with context
- `sourceDocuments` - List of documents used for context
- `sessionId` - Echo of the session ID
- `tokensUsed` - Total tokens consumed (prompt + completion)

**Status Codes:**
- `200 OK` - Response generated successfully
- `400 Bad Request` - Missing required fields
- `500 Internal Server Error` - Azure OpenAI error

**RAG Flow:**
1. User question is embedded
2. Top K similar document chunks are retrieved
3. Chunks are used as context for GPT
4. Response cites source documents

### 2. Clear Chat History
```http
DELETE /api/chat/sessions/{sessionId}
```

**Path Parameters:**
- `sessionId` (string) - Session identifier

**Response:**
```
204 No Content
```

**Status Codes:**
- `204 No Content` - History cleared
- `404 Not Found` - Session doesn't exist

---

## 🔍 Search API

### 1. Semantic Search
```http
POST /api/search/semantic
Content-Type: application/json
```

**Request Body:**
```json
{
  "query": "deep learning neural networks",
  "topK": 10
}
```

**Request Fields:**
- `query` (string, required) - Search query
- `topK` (int, optional, default: 10, max: 50) - Number of results

**Response:**
```json
{
  "success": true,
  "data": [
    {
      "documentId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "title": "Deep Learning Guide",
      "chunkText": "Neural networks are computing systems inspired by biological neural networks...",
      "similarityScore": 0.92
    },
    {
      "documentId": "7ba85f64-5717-4562-b3fc-2c963f66afa9",
      "title": "AI Architectures",
      "chunkText": "Deep learning uses multiple layers to progressively extract features...",
      "similarityScore": 0.87
    }
  ]
}
```

**Response Fields:**
- `documentId` - Source document ID
- `title` - Document title
- `chunkText` - Relevant text chunk
- `similarityScore` - Cosine similarity (0-1, higher is better)

**Status Codes:**
- `200 OK` - Search completed
- `400 Bad Request` - Invalid parameters

---

## 🏥 Health Check API

### 1. Health Check
```http
GET /health
```

**Response:**
```
Healthy
```

**Status Codes:**
- `200 OK` - Service is healthy

---

## Error Responses

All error responses follow this format:

```json
{
  "success": false,
  "data": null,
  "errorMessage": "Document not found",
  "errors": [
    "The document with ID 3fa85f64-5717-4562-b3fc-2c963f66afa6 does not exist"
  ]
}
```

### Common HTTP Status Codes

| Code | Meaning | When |
|------|---------|------|
| 200 | OK | Request successful |
| 201 | Created | Resource created |
| 204 | No Content | Successful deletion |
| 400 | Bad Request | Validation failed |
| 404 | Not Found | Resource doesn't exist |
| 429 | Too Many Requests | Rate limit exceeded |
| 500 | Internal Server Error | Server error |

---

## Rate Limiting

**Default Limits:**
- 100 requests per minute per IP address
- Queue limit: 10 requests

**Configuration:**
Modify in `appsettings.json`:
```json
{
  "RateLimiting": {
    "PermitLimit": 100,
    "Window": 60,
    "QueueLimit": 10
  }
}
```

**Response when rate limited:**
```
Status: 429 Too Many Requests
Retry-After: 60
```

---

## Swagger/OpenAPI

Interactive API documentation available at:
```
https://localhost:5001/
```

Features:
- Try out API endpoints
- View request/response schemas
- See example values
- Export OpenAPI specification

---

## Example Workflows

### Workflow 1: Add and Search a Document

```bash
# Step 1: Create document
curl -X POST https://localhost:5001/api/documents \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Python Guide",
    "content": "Python is a high-level programming language...",
    "source": "Tutorial"
  }'

# Response: { "success": true, "data": "doc-id-here" }

# Step 2: Generate embeddings
curl -X POST https://localhost:5001/api/documents/{doc-id}/embeddings

# Step 3: Semantic search
curl -X POST https://localhost:5001/api/search/semantic \
  -H "Content-Type: application/json" \
  -d '{
    "query": "programming languages",
    "topK": 5
  }'
```

### Workflow 2: RAG Chat Session

```bash
# Step 1: Start chat
curl -X POST https://localhost:5001/api/chat \
  -H "Content-Type: application/json" \
  -d '{
    "sessionId": "user-session-001",
    "question": "What is Python?",
    "maxContextChunks": 5
  }'

# Step 2: Continue conversation
curl -X POST https://localhost:5001/api/chat \
  -H "Content-Type: application/json" \
  -d '{
    "sessionId": "user-session-001",
    "question": "Can you give me an example?",
    "includeHistory": true
  }'

# Step 3: Clear history when done
curl -X DELETE https://localhost:5001/api/chat/sessions/user-session-001
```

---

## Client SDKs (Pseudo-code)

### JavaScript/TypeScript

```typescript
const client = new RagSystemClient('https://localhost:5001');

// Create document
const docId = await client.documents.create({
  title: 'My Document',
  content: 'Content here...',
  source: 'Web'
});

// Generate embeddings
await client.documents.generateEmbeddings(docId);

// Chat
const response = await client.chat.send({
  sessionId: 'session-123',
  question: 'What is AI?',
  maxContextChunks: 5
});

console.log(response.answer);
console.log(response.sourceDocuments);
```

### Python

```python
from rag_client import RagSystemClient

client = RagSystemClient('https://localhost:5001')

# Create document
doc_id = client.documents.create(
    title='My Document',
    content='Content here...',
    source='Web'
)

# Generate embeddings
client.documents.generate_embeddings(doc_id)

# Chat
response = client.chat.send(
    session_id='session-123',
    question='What is AI?',
    max_context_chunks=5
)

print(response.answer)
print(response.source_documents)
```

---

## Best Practices

### 1. Session Management
- Use unique session IDs per user
- Clear old sessions periodically
- Include timestamp in session ID

### 2. Document Chunking
- Default 500 words works for most content
- Adjust for technical documents (smaller chunks)
- Include overlap to maintain context

### 3. Embedding Generation
- Generate embeddings asynchronously for large documents
- Monitor Azure OpenAI quota
- Batch process multiple documents

### 4. Search Optimization
- Start with topK=5-10 for chat
- Increase for comprehensive search
- Filter by source/metadata for targeted results

### 5. Error Handling
- Always check `success` field in response
- Implement exponential backoff for retries
- Handle rate limiting gracefully

---

## Performance Considerations

| Operation | Avg Response Time | Notes |
|-----------|-------------------|-------|
| Get Document | 50-100ms | Cached after first read |
| Create Document | 100-200ms | DB write |
| Generate Embeddings | 2-10s | Depends on document size |
| Semantic Search | 200-500ms | Vector similarity calc |
| Chat (RAG) | 2-5s | Includes embedding + GPT call |

---

## Monitoring & Logging

All requests are logged with:
- Request ID (correlation)
- Duration
- Status code
- User IP (for rate limiting)

Log location: `logs/ragsystem-YYYYMMDD.txt`

Example log entry:
```
2024-01-15 10:30:45 [Information] Starting request abc-123 POST /api/chat
2024-01-15 10:30:48 [Information] Completed request abc-123 POST /api/chat - Status: 200 - Duration: 3200ms
```

---

## Support

For issues or questions:
1. Check logs in `logs/` directory
2. Review Swagger documentation
3. Verify Azure OpenAI configuration
4. Check database connectivity

---

**API Version:** 1.0  
**Last Updated:** 2024  
**OpenAPI Spec:** Available at `/swagger/v1/swagger.json`
