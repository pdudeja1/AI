namespace RAGSystem.Domain.Entities;

/// <summary>
/// Represents a chat conversation history
/// </summary>
public class ChatHistory
{
    public Guid Id { get; set; }
    public string SessionId { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty; // user, assistant, system
    public string Message { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string? Metadata { get; set; }
}
