# Quick Start Guide

## Prerequisites
- .NET 10 SDK
- SQL Server (2019+)
- Azure OpenAI Service account
- Visual Studio 2022 or VS Code

## Step-by-Step Setup

### 1. Clone and Restore
```bash
git clone <your-repo>
cd RAGSystem
dotnet restore
```

### 2. Database Setup
```bash
# Create database
sqlcmd -S localhost -E -i Infrastructure/Data/Scripts/01_CreateSchema.sql

# Seed sample data (optional)
sqlcmd -S localhost -E -d RAGSystemDB -i Infrastructure/Data/Scripts/02_SeedData.sql
```

### 3. Configure Azure OpenAI
1. Go to Azure Portal
2. Create Azure OpenAI resource
3. Deploy models:
   - `gpt-4` (or gpt-35-turbo)
   - `text-embedding-ada-002`
4. Copy endpoint and API key

### 4. Update Configuration
Edit `appsettings.Development.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=RAGSystemDB;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "AzureOpenAI": {
    "Endpoint": "https://YOUR-RESOURCE.openai.azure.com/",
    "ApiKey": "YOUR-API-KEY",
    "ChatDeploymentName": "gpt-4",
    "EmbeddingDeploymentName": "text-embedding-ada-002"
  }
}
```

### 5. Run the Application
```bash
dotnet run
```

### 6. Test the API
Open browser: `https://localhost:5185`

Swagger UI will load automatically.

## API Usage Examples

### Create a Document
```bash
curl -X POST https://localhost:5185/api/documents \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Introduction to AI",
    "content": "Artificial Intelligence is transforming the world...",
    "source": "AI Textbook"
  }'
```

### Generate Embeddings
```bash
# Use the document ID from previous step
curl -X POST https://localhost:5185/api/documents/{document-id}/embeddings
```

### Chat with RAG
```bash
curl -X POST https://localhost:5185/api/chat \
  -H "Content-Type: application/json" \
  -d '{
    "sessionId": "session-123",
    "question": "What is artificial intelligence?",
    "maxContextChunks": 5
  }'
```

### Semantic Search
```bash
curl -X POST https://localhost:5185/api/search/semantic \
  -H "Content-Type: application/json" \
  -d '{
    "query": "machine learning concepts",
    "topK": 10
  }'
```

## Common Issues

### Issue: Connection to SQL Server fails
**Solution**: 
- Ensure SQL Server is running
- Check connection string
- Verify TrustServerCertificate=True is set

### Issue: Azure OpenAI returns 401
**Solution**:
- Verify API key is correct
- Check endpoint URL format
- Ensure models are deployed

### Issue: Rate limit exceeded
**Solution**:
- Default is 100 requests/minute per IP
- Adjust in appsettings.json under RateLimiting section

## Next Steps
1. Read `README.md` for full documentation
2. Review `ARCHITECTURE.md` for system design
3. Explore the code structure
4. Add authentication
5. Deploy to Azure

## Production Checklist
- [ ] Move secrets to Azure Key Vault
- [ ] Configure Application Insights
- [ ] Set up Redis for distributed caching
- [ ] Configure Azure SQL with geo-replication
- [ ] Add authentication (Azure AD B2C)
- [ ] Set up CI/CD pipeline
- [ ] Configure API rate limits per user
- [ ] Add integration tests
- [ ] Configure HTTPS certificates
- [ ] Set up monitoring alerts
