# AI Talk - RAG System Web UI

Beautiful, modern web interface for the RAG System API built with ASP.NET Core Razor Pages.

## Features

### 🎨 Modern UI
- Clean, responsive design using Bootstrap 5
- Smooth animations and transitions
- Mobile-friendly interface
- Beautiful gradient color scheme

### 💬 Intelligent Chat
- Real-time conversational AI powered by GPT-4
- Context-aware responses using RAG
- Source citation for transparency
- Session-based conversation history
- Typing indicators

### 📄 Document Management
- Upload and manage documents
- One-click embedding generation
- View, edit, and delete documents
- JSON metadata support
- Bulk document operations

### 🔍 Semantic Search
- AI-powered semantic search
- Similarity scoring
- Visual relevance indicators
- Configurable result count

## Screenshots

### Home Page
Beautiful landing page with feature highlights and quick access to main functions.

### Chat Interface
Real-time chat with the AI assistant, showing user messages, AI responses, and source citations.

### Document Management
Card-based document view with quick actions for embedding generation and deletion.

### Search Interface
Clean search interface with similarity scores and visual progress bars.

## Getting Started

### Prerequisites
- .NET 10 SDK
- RAGSystem API running (see ../RAGSystem)

### Running the Application

1. **Ensure RAGSystem API is running** (default: http://localhost:5185)

2. **Navigate to the aitalk directory**
   ```bash
   cd aitalk
   ```

3. **Run the application**
   ```bash
   dotnet run
   ```

4. **Open in browser**
   ```
   https://localhost:7292 (or the port shown in console)
   ```

## Project Structure

```
aitalk/
├── Models/
│   ├── ChatModels.cs          # Chat request/response models
│   └── DocumentModels.cs      # Document DTOs
│
├── Services/
│   └── RagSystemApiClient.cs  # HTTP client for RAG API
│
├── Pages/
│   ├── Index.cshtml           # Home page
│   ├── Chat.cshtml            # Chat interface
│   ├── Chat.cshtml.cs         # Chat page logic
│   ├── Documents.cshtml       # Document management
│   ├── Documents.cshtml.cs    # Document page logic
│   ├── Search.cshtml          # Search interface
│   ├── Search.cshtml.cs       # Search page logic
│   └── Shared/
│       └── _Layout.cshtml     # Shared layout
│
├── appsettings.json           # Configuration
└── Program.cs                 # Application startup
```

## Configuration

Update `appsettings.json` to point to your RAG System API:

```json
{
  "RagSystemApi": {
    "BaseUrl": "http://localhost:5185"
  }
}
```

## Features in Detail

### Chat Page (`/chat`)
- Session-based conversations
- Real-time message display
- Source document citations
- Configurable context chunks
- Clear history functionality
- Auto-scroll to latest message

### Documents Page (`/documents`)
- Card-based document display
- Modal for adding new documents
- One-click embedding generation
- Delete confirmation dialog
- Success/error notifications
- Metadata support (JSON format)

### Search Page (`/search`)
- Semantic search input
- Configurable result count (5, 10, 20)
- Similarity score visualization
- Progress bars for match percentage
- Highlighted results
- Empty state for no results

### Home Page (`/`)
- Hero section with CTA buttons
- Feature cards
- "How It Works" section
- Quick navigation to main features

## API Integration

The application communicates with the RAGSystem API through the `RagSystemApiClient` service:

### Chat Operations
```csharp
await apiClient.SendChatMessageAsync(new ChatRequest
{
    SessionId = "session-123",
    Question = "What is AI?",
    MaxContextChunks = 5
});
```

### Document Operations
```csharp
// Create document
await apiClient.CreateDocumentAsync(new CreateDocumentRequest
{
    Title = "My Document",
    Content = "Content here...",
    Source = "Website"
});

// Generate embeddings
await apiClient.GenerateEmbeddingsAsync(documentId);
```

### Search Operations
```csharp
await apiClient.SearchDocumentsAsync("machine learning", topK: 10);
```

## Customization

### Colors
Update the CSS variables in `_Layout.cshtml`:

```css
:root {
    --primary-color: #667eea;
    --secondary-color: #764ba2;
}
```

### API Timeout
Modify in `Program.cs`:

```csharp
builder.Services.AddHttpClient<RagSystemApiClient>(client =>
{
    client.Timeout = TimeSpan.FromMinutes(2); // Adjust as needed
});
```

## Error Handling

The application includes comprehensive error handling:
- API connection errors
- Validation errors
- Network timeouts
- User-friendly error messages
- Console logging for debugging

## Development Tips

### Hot Reload
The application supports hot reload for rapid development:
```bash
dotnet watch run
```

### Debugging
Enable detailed logging in `appsettings.Development.json`:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug"
    }
  }
}
```

## Deployment

### Production Considerations

1. **HTTPS**: Ensure HTTPS is properly configured
2. **API URL**: Update production API URL in appsettings
3. **Authentication**: Consider adding authentication (Azure AD B2C)
4. **Rate Limiting**: Implement client-side rate limiting
5. **Caching**: Add browser caching for static assets

### Docker Support
Create a `Dockerfile`:
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY ./publish .
ENTRYPOINT ["dotnet", "aitalk.dll"]
```

## Browser Support
- Chrome (latest)
- Firefox (latest)
- Edge (latest)
- Safari (latest)

## Performance
- Lazy loading for images
- Minified CSS/JS in production
- Efficient API calls with async/await
- Client-side form validation

## Accessibility
- Semantic HTML
- ARIA labels
- Keyboard navigation support
- Screen reader friendly

## Future Enhancements
- [ ] Real-time chat with SignalR
- [ ] File upload for documents (PDF, DOCX)
- [ ] User authentication and profiles
- [ ] Chat history persistence
- [ ] Export chat transcripts
- [ ] Dark mode support
- [ ] Progressive Web App (PWA)
- [ ] Multiple language support

## Troubleshooting

### Cannot connect to RAG API
- Ensure RAGSystem API is running on http://localhost:5185
- Check firewall settings
- Verify appsettings.json configuration

### Slow embedding generation
- This is normal for large documents
- Embeddings are generated asynchronously
- Check RAGSystem API logs for progress

### Session not persisting
- Check browser cookies are enabled
- Verify session configuration in Program.cs

## Support
For issues or questions:
1. Check the RAGSystem API is running
2. Review console logs in browser developer tools
3. Check application logs

## License
MIT License - feel free to use and modify
