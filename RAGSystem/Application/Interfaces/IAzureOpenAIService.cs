namespace RAGSystem.Application.Interfaces;

/// <summary>
/// Service for Azure OpenAI operations
/// </summary>
public interface IAzureOpenAIService
{
    Task<float[]> GenerateEmbeddingAsync(string text, CancellationToken cancellationToken = default);
    Task<string> GenerateChatCompletionAsync(
        string systemPrompt,
        string userMessage,
        List<(string role, string content)>? conversationHistory = null,
        CancellationToken cancellationToken = default);
    Task<(string response, int tokensUsed)> GenerateChatCompletionWithTokensAsync(
        string systemPrompt,
        string userMessage,
        List<(string role, string content)>? conversationHistory = null,
        CancellationToken cancellationToken = default);
}
