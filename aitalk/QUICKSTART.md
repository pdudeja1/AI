# Quick Setup Guide for AI Talk

## Step 1: Ensure RAGSystem API is Running

First, make sure the RAGSystem API is running:

```bash
cd RAGSystem
dotnet run
```

You should see:
```
[INF] Now listening on: http://localhost:5185
```

## Step 2: Run AI Talk Web UI

Open a **new terminal** and run:

```bash
cd aitalk
dotnet restore
dotnet run
```

## Step 3: Access the Application

Open your browser and navigate to:
```
https://localhost:7292 
# (or the HTTPS port shown in your terminal)
```

## Step 4: Start Using the System

### Option A: Upload Your First Document

1. Click **"Manage Documents"** or navigate to `/documents`
2. Click **"Add Document"**
3. Fill in:
   - **Title**: "Introduction to AI"
   - **Source**: "Tutorial"
   - **Content**: Paste or type your content
4. Check **"Generate embeddings immediately"**
5. Click **"Save Document"**
6. Wait for embeddings to be generated (may take 10-30 seconds)

### Option B: Start Chatting

1. Click **"Start Chatting"** or navigate to `/chat`
2. Type a question (make sure you have documents uploaded first!)
3. Click **"Send"** or press **Enter**
4. View AI's response with source citations

### Option C: Search Documents

1. Navigate to `/search`
2. Enter a search query
3. View semantic search results with similarity scores

## Architecture Overview

```
┌─────────────────┐         ┌──────────────────┐
│   AI Talk UI    │  HTTP   │  RAGSystem API   │
│  (Port 7292)    │ ──────► │  (Port 5185)     │
│  Razor Pages    │         │  ASP.NET Core    │
└─────────────────┘         └──────────────────┘
                                      │
                                      ▼
                            ┌──────────────────┐
                            │   SQL Server     │
                            │  (Embeddings)    │
                            └──────────────────┘
                                      │
                                      ▼
                            ┌──────────────────┐
                            │  Azure OpenAI    │
                            │  (GPT-4 + Ada)   │
                            └──────────────────┘
```

## Default Ports

| Application | HTTP | HTTPS |
|-------------|------|-------|
| RAGSystem API | 5185 | 7100 |
| AI Talk UI | 5292 | 7292 |

## Common Issues

### Issue: "Cannot connect to RAG API"

**Solution**: Ensure RAGSystem is running on http://localhost:5185

Check `aitalk/appsettings.json`:
```json
{
  "RagSystemApi": {
    "BaseUrl": "http://localhost:5185"
  }
}
```

### Issue: "No documents found"

**Solution**: Upload documents first via the Documents page

### Issue: Chat returns "No relevant context"

**Solution**: 
1. Ensure documents have been uploaded
2. Click "Generate" embeddings on each document
3. Wait for embedding generation to complete

## Development Tips

### Run with Hot Reload
```bash
dotnet watch run
```

### View Logs
Both applications log to console. Keep both terminals open to see:
- API requests/responses
- Embedding generation progress
- Error messages

### Debug Mode
Update `appsettings.Development.json`:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug"
    }
  }
}
```

## Next Steps

1. ✅ Upload sample documents
2. ✅ Generate embeddings
3. ✅ Try chat functionality
4. ✅ Test semantic search
5. 📚 Read full documentation in README.md

## Stopping the Applications

Press **Ctrl+C** in each terminal to stop:
1. Stop AI Talk UI first
2. Then stop RAGSystem API

## Production Deployment

For production deployment:
1. Configure proper HTTPS certificates
2. Update API base URL to production endpoint
3. Add authentication/authorization
4. Use environment-specific appsettings

---

**You're all set! 🚀 Enjoy using AI Talk!**
