namespace aitalk.Models;

public record ChatRequest
{
    public string SessionId { get; init; } = string.Empty;
    public string Question { get; init; } = string.Empty;
    public int MaxContextChunks { get; init; } = 5;
    public bool IncludeHistory { get; init; } = true;
}

public record ChatResponse
{
    public string Answer { get; init; } = string.Empty;
    public List<string> SourceDocuments { get; init; } = new();
    public string SessionId { get; init; } = string.Empty;
    public int TokensUsed { get; init; }
}

public record ChatMessage
{
    public string Role { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public DateTime Timestamp { get; init; }
}
