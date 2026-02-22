using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OpenAI.Chat;
using OpenAI.Embeddings;
using RAGSystem.Application.Interfaces;

namespace RAGSystem.Infrastructure.Services;

public class AzureOpenAIService : IAzureOpenAIService
{
    private readonly AzureOpenAIClient _client;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AzureOpenAIService> _logger;
    private readonly string _chatDeploymentName;
    private readonly string _embeddingDeploymentName;

    public AzureOpenAIService(
        IConfiguration configuration,
        ILogger<AzureOpenAIService> logger)
    {
        _configuration = configuration;
        _logger = logger;

        var endpoint = _configuration["AzureOpenAI:Endpoint"] 
            ?? throw new InvalidOperationException("Azure OpenAI endpoint not configured");
        var apiKey = _configuration["AzureOpenAI:ApiKey"] 
            ?? throw new InvalidOperationException("Azure OpenAI API key not configured");

        _chatDeploymentName = _configuration["AzureOpenAI:ChatDeploymentName"] ?? "gpt-4";
        _embeddingDeploymentName = _configuration["AzureOpenAI:EmbeddingDeploymentName"] ?? "text-embedding-ada-002";

        _client = new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(apiKey));
    }

    public async Task<float[]> GenerateEmbeddingAsync(string text, CancellationToken cancellationToken = default)
    {
        try
        {
            var embeddingClient = _client.GetEmbeddingClient(_embeddingDeploymentName);
            var embedding = await embeddingClient.GenerateEmbeddingAsync(text, cancellationToken: cancellationToken);

            _logger.LogInformation("Generated embedding for text of length {TextLength}", text.Length);

            return embedding.Value.ToFloats().ToArray();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating embedding");
            throw;
        }
    }

    public async Task<string> GenerateChatCompletionAsync(
        string systemPrompt,
        string userMessage,
        List<(string role, string content)>? conversationHistory = null,
        CancellationToken cancellationToken = default)
    {
        var (response, _) = await GenerateChatCompletionWithTokensAsync(
            systemPrompt,
            userMessage,
            conversationHistory,
            cancellationToken);

        return response;
    }

    public async Task<(string response, int tokensUsed)> GenerateChatCompletionWithTokensAsync(
        string systemPrompt,
        string userMessage,
        List<(string role, string content)>? conversationHistory = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var chatClient = _client.GetChatClient(_chatDeploymentName);
            var messages = new List<ChatMessage>
            {
                new SystemChatMessage(systemPrompt)
            };

            if (conversationHistory != null)
            {
                foreach (var (role, content) in conversationHistory)
                {
                    messages.Add(role.ToLower() switch
                    {
                        "user" => new UserChatMessage(content),
                        "assistant" => new AssistantChatMessage(content),
                        "system" => new SystemChatMessage(content),
                        _ => new UserChatMessage(content)
                    });
                }
            }

            messages.Add(new UserChatMessage(userMessage));

            var chatOptions = new ChatCompletionOptions
            {
                MaxOutputTokenCount = 1000,
                Temperature = 0.7f
            };

            var completion = await chatClient.CompleteChatAsync(messages, chatOptions, cancellationToken);
            
            var response = completion.Value.Content[0].Text;
            var tokensUsed = completion.Value.Usage.TotalTokenCount;

            _logger.LogInformation("Generated chat completion. Tokens used: {TokensUsed}", tokensUsed);

            return (response, tokensUsed);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating chat completion");
            throw;
        }
    }
}
