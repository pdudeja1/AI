using Microsoft.Extensions.Logging;
using RAGSystem.Application.DTOs;
using RAGSystem.Application.Interfaces;
using RAGSystem.Domain.Entities;
using RAGSystem.Domain.Interfaces;

namespace RAGSystem.Application.Services;

public class RagChatService : IRagChatService
{
    private readonly IAzureOpenAIService _openAIService;
    private readonly IDocumentEmbeddingRepository _embeddingRepository;
    private readonly IDocumentRepository _documentRepository;
    private readonly IChatHistoryRepository _chatHistoryRepository;
    private readonly ILogger<RagChatService> _logger;
    private const int MaxHistoryMessages = 10;

    public RagChatService(
        IAzureOpenAIService openAIService,
        IDocumentEmbeddingRepository embeddingRepository,
        IDocumentRepository documentRepository,
        IChatHistoryRepository chatHistoryRepository,
        ILogger<RagChatService> logger)
    {
        _openAIService = openAIService;
        _embeddingRepository = embeddingRepository;
        _documentRepository = documentRepository;
        _chatHistoryRepository = chatHistoryRepository;
        _logger = logger;
    }

    public async Task<ChatResponse> ProcessChatAsync(ChatRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            await SaveUserMessageAsync(request.SessionId, request.Question, cancellationToken);

            var queryEmbedding = await _openAIService.GenerateEmbeddingAsync(request.Question, cancellationToken);
            var relevantChunks = await _embeddingRepository.SearchSimilarAsync(
                queryEmbedding, 
                request.MaxContextChunks, 
                cancellationToken);

            var context = await BuildContextAsync(relevantChunks, cancellationToken);
            var conversationHistory = request.IncludeHistory 
                ? await GetConversationHistoryAsync(request.SessionId, cancellationToken) 
                : null;

            var systemPrompt = BuildSystemPrompt(context);
            var (answer, tokensUsed) = await _openAIService.GenerateChatCompletionWithTokensAsync(
                systemPrompt,
                request.Question,
                conversationHistory,
                cancellationToken);

            await SaveAssistantMessageAsync(request.SessionId, answer, cancellationToken);

            var sourceDocuments = relevantChunks
                .Select(e => e.Document?.Title ?? "Unknown")
                .Distinct()
                .ToList();

            _logger.LogInformation(
                "Chat completed for session {SessionId}. Tokens used: {TokensUsed}", 
                request.SessionId, 
                tokensUsed);

            return new ChatResponse
            {
                Answer = answer,
                SourceDocuments = sourceDocuments,
                SessionId = request.SessionId,
                TokensUsed = tokensUsed
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing chat for session {SessionId}", request.SessionId);
            throw;
        }
    }

    public async Task<bool> ClearSessionHistoryAsync(string sessionId, CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _chatHistoryRepository.DeleteSessionAsync(sessionId, cancellationToken);
            _logger.LogInformation("Cleared chat history for session {SessionId}", sessionId);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error clearing chat history for session {SessionId}", sessionId);
            return false;
        }
    }

    private async Task<string> BuildContextAsync(
        IEnumerable<DocumentEmbedding> embeddings, 
        CancellationToken cancellationToken)
    {
        var contextParts = new List<string>();
        
        foreach (var embedding in embeddings)
        {
            var document = await _documentRepository.GetByIdAsync(embedding.DocumentId, cancellationToken);
            
            if (document != null)
            {
                contextParts.Add($"[Source: {document.Title}]\n{embedding.ChunkText}");
            }
        }

        return string.Join("\n\n---\n\n", contextParts);
    }

    private static string BuildSystemPrompt(string context)
    {
        return $@"You are a helpful AI assistant. Use the following context to answer the user's question.
If the answer cannot be found in the context, say so clearly.
Always cite the source documents when providing information.

Context:
{context}

Instructions:
- Be precise and concise
- Reference source documents in your answer
- If information is not in the context, acknowledge it
- Maintain a professional and helpful tone";
    }

    private async Task<List<(string role, string content)>?> GetConversationHistoryAsync(
        string sessionId, 
        CancellationToken cancellationToken)
    {
        var history = await _chatHistoryRepository.GetBySessionIdAsync(
            sessionId, 
            MaxHistoryMessages, 
            cancellationToken);

        if (!history.Any())
        {
            return null;
        }

        return history
            .OrderBy(h => h.Timestamp)
            .Select(h => (h.Role, h.Message))
            .ToList();
    }

    private async Task SaveUserMessageAsync(string sessionId, string message, CancellationToken cancellationToken)
    {
        var chatHistory = new ChatHistory
        {
            Id = Guid.NewGuid(),
            SessionId = sessionId,
            Role = "user",
            Message = message,
            Timestamp = DateTime.UtcNow
        };

        await _chatHistoryRepository.CreateAsync(chatHistory, cancellationToken);
    }

    private async Task SaveAssistantMessageAsync(string sessionId, string message, CancellationToken cancellationToken)
    {
        var chatHistory = new ChatHistory
        {
            Id = Guid.NewGuid(),
            SessionId = sessionId,
            Role = "assistant",
            Message = message,
            Timestamp = DateTime.UtcNow
        };

        await _chatHistoryRepository.CreateAsync(chatHistory, cancellationToken);
    }
}
