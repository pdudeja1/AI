namespace RAGSystem.Application.DTOs;

public record CreateDocumentRequest
{
    public string Title { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public string Source { get; init; } = string.Empty;
    public string? Metadata { get; init; }
}

public record CreateDocumentFromUrlRequest
{
    public string Url { get; init; } = string.Empty;
    public int NestingLevel { get; init; } = 0;
    public int MaxPages { get; init; } = 10;
    public bool GenerateEmbeddings { get; init; } = true;
}

public record DocumentDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public string Source { get; init; } = string.Empty;
    public string? Metadata { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public bool IsActive { get; init; }
}

public record DocumentListDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Source { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public bool IsActive { get; init; }
    public int EmbeddingCount { get; init; }
    public bool HasEmbeddings => EmbeddingCount > 0;
}

public record UpdateDocumentRequest
{
    public string Title { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public string? Metadata { get; init; }
}

public record WebScrapingResult
{
    public string Title { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public List<string> PagesCrawled { get; init; } = new();
    public int TotalPages { get; init; }
    public bool Success { get; init; }
    public string? ErrorMessage { get; init; }
}
