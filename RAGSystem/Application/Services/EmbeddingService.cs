using Microsoft.Extensions.Logging;
using RAGSystem.Application.DTOs;
using RAGSystem.Application.Interfaces;
using RAGSystem.Domain.Entities;
using RAGSystem.Domain.Interfaces;
using System.Text;

namespace RAGSystem.Application.Services;

public class EmbeddingService : IEmbeddingService
{
    private readonly IAzureOpenAIService _openAIService;
    private readonly IDocumentRepository _documentRepository;
    private readonly IDocumentEmbeddingRepository _embeddingRepository;
    private readonly ILogger<EmbeddingService> _logger;
    private const int ChunkSize = 500;
    private const int ChunkOverlap = 50;

    public EmbeddingService(
        IAzureOpenAIService openAIService,
        IDocumentRepository documentRepository,
        IDocumentEmbeddingRepository embeddingRepository,
        ILogger<EmbeddingService> logger)
    {
        _openAIService = openAIService;
        _documentRepository = documentRepository;
        _embeddingRepository = embeddingRepository;
        _logger = logger;
    }

    public async Task<ApiResponse<EmbeddingResponse>> GenerateEmbeddingsAsync(
        EmbeddingRequest request, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            var document = await _documentRepository.GetByIdAsync(request.DocumentId, cancellationToken);
            
            if (document == null)
            {
                return ApiResponse<EmbeddingResponse>.FailureResult("Document not found");
            }

            await _embeddingRepository.DeleteByDocumentIdAsync(request.DocumentId, cancellationToken);

            var chunks = ChunkText(document.Content);
            var embeddings = new List<DocumentEmbedding>();

            for (int i = 0; i < chunks.Count; i++)
            {
                var embeddingVector = await _openAIService.GenerateEmbeddingAsync(chunks[i], cancellationToken);
                
                var embedding = new DocumentEmbedding
                {
                    Id = Guid.NewGuid(),
                    DocumentId = document.Id,
                    ChunkText = chunks[i],
                    ChunkIndex = i,
                    EmbeddingVector = ConvertToBytes(embeddingVector),
                    CreatedAt = DateTime.UtcNow
                };

                embeddings.Add(embedding);
                _logger.LogInformation("Generated embedding for chunk {ChunkIndex} of document {DocumentId}", i, document.Id);
            }

            await _embeddingRepository.CreateBatchAsync(embeddings, cancellationToken);

            var response = new EmbeddingResponse
            {
                DocumentId = request.DocumentId,
                ChunksProcessed = chunks.Count,
                Success = true
            };

            return ApiResponse<EmbeddingResponse>.SuccessResult(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating embeddings for document {DocumentId}", request.DocumentId);
            return ApiResponse<EmbeddingResponse>.FailureResult(
                "Error generating embeddings",
                new List<string> { ex.Message });
        }
    }

    public async Task<ApiResponse<List<SearchResult>>> SearchSimilarDocumentsAsync(
        SearchRequest request, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            var queryEmbedding = await _openAIService.GenerateEmbeddingAsync(request.Query, cancellationToken);
            var similarEmbeddings = await _embeddingRepository.SearchSimilarAsync(queryEmbedding, request.TopK, cancellationToken);

            var results = new List<SearchResult>();
            
            foreach (var embedding in similarEmbeddings)
            {
                var document = await _documentRepository.GetByIdAsync(embedding.DocumentId, cancellationToken);
                
                if (document != null)
                {
                    var similarity = CalculateCosineSimilarity(queryEmbedding, ConvertFromBytes(embedding.EmbeddingVector));
                    
                    results.Add(new SearchResult
                    {
                        DocumentId = document.Id,
                        Title = document.Title,
                        ChunkText = embedding.ChunkText,
                        SimilarityScore = similarity
                    });
                }
            }

            return ApiResponse<List<SearchResult>>.SuccessResult(results.OrderByDescending(r => r.SimilarityScore).ToList());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching similar documents for query: {Query}", request.Query);
            return ApiResponse<List<SearchResult>>.FailureResult("Error searching documents");
        }
    }

    private List<string> ChunkText(string text)
    {
        var chunks = new List<string>();
        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        int startIndex = 0;

        while (startIndex < words.Length)
        {
            // Calculate end index for this chunk
            int endIndex = Math.Min(startIndex + ChunkSize, words.Length);

            // Extract words for this chunk
            var chunkWords = words.Skip(startIndex).Take(endIndex - startIndex);
            chunks.Add(string.Join(' ', chunkWords));

            // Move to next chunk start with overlap
            // Next chunk starts at (current start + ChunkSize - ChunkOverlap)
            startIndex += ChunkSize - ChunkOverlap;

            // If we've processed all words or overlap would go beyond the end, break
            if (endIndex >= words.Length)
                break;
        }

        return chunks;
    }

    private static byte[] ConvertToBytes(float[] vector)
    {
        var bytes = new byte[vector.Length * sizeof(float)];
        Buffer.BlockCopy(vector, 0, bytes, 0, bytes.Length);
        return bytes;
    }

    private static float[] ConvertFromBytes(byte[] bytes)
    {
        var vector = new float[bytes.Length / sizeof(float)];
        Buffer.BlockCopy(bytes, 0, vector, 0, bytes.Length);
        return vector;
    }

    private static float CalculateCosineSimilarity(float[] vectorA, float[] vectorB)
    {
        var dotProduct = vectorA.Zip(vectorB, (a, b) => a * b).Sum();
        var magnitudeA = Math.Sqrt(vectorA.Sum(a => a * a));
        var magnitudeB = Math.Sqrt(vectorB.Sum(b => b * b));
        
        return (float)(dotProduct / (magnitudeA * magnitudeB));
    }
}
