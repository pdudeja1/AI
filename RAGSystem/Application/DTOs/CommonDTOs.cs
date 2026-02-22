namespace RAGSystem.Application.DTOs;

public record ApiResponse<T>
{
    public bool Success { get; init; }
    public T? Data { get; init; }
    public string? ErrorMessage { get; init; }
    public List<string> Errors { get; init; } = new();
    
    public static ApiResponse<T> SuccessResult(T data) => new()
    {
        Success = true,
        Data = data
    };
    
    public static ApiResponse<T> FailureResult(string errorMessage, List<string>? errors = null) => new()
    {
        Success = false,
        ErrorMessage = errorMessage,
        Errors = errors ?? new List<string>()
    };
}

public record PaginatedResponse<T>
{
    public List<T> Items { get; init; } = new();
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
