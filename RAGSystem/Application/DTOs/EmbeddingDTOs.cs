namespace RAGSystem.Application.DTOs;

public record EmbeddingRequest
{
    public Guid DocumentId { get; init; }
}

public record EmbeddingResponse
{
    public Guid DocumentId { get; init; }
    public int ChunksProcessed { get; init; }
    public bool Success { get; init; }
    public string? ErrorMessage { get; init; }
}

public record SearchRequest
{
    public string Query { get; init; } = string.Empty;
    public int TopK { get; init; } = 10;
}

public record SearchResult
{
    public Guid DocumentId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string ChunkText { get; init; } = string.Empty;
    public float SimilarityScore { get; init; }
}
