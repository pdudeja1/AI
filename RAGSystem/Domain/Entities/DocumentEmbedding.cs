namespace RAGSystem.Domain.Entities;

/// <summary>
/// Represents a document chunk with its embedding vector
/// </summary>
public class DocumentEmbedding
{
    public Guid Id { get; set; }
    public Guid DocumentId { get; set; }
    public string ChunkText { get; set; } = string.Empty;
    public int ChunkIndex { get; set; }
    public byte[] EmbeddingVector { get; set; } = Array.Empty<byte>();
    public DateTime CreatedAt { get; set; }
    
    public Document? Document { get; set; }
}
