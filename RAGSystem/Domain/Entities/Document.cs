namespace RAGSystem.Domain.Entities;

/// <summary>
/// Represents a document stored in the RAG system
/// </summary>
public class Document
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Metadata { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; }
    public string Source { get; set; } = string.Empty;
}
