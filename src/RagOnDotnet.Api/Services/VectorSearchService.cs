using Microsoft.EntityFrameworkCore;
using RagOnDotnet.Api.Data;
using RagOnDotnet.Api.Models;
using Pgvector;

namespace RagOnDotnet.Api.Services;

public class VectorSearchService : IVectorSearchService
{
    private readonly RagDbContext _context;
    private readonly IEmbeddingService _embeddingService;

    public VectorSearchService(RagDbContext context, IEmbeddingService embeddingService)
    {
        _context = context;
        _embeddingService = embeddingService;
    }

    public async Task<List<SearchResult>> SearchSimilarAsync(float[] queryEmbedding, int maxResults = 5, double similarityThreshold = 0.7)
    {
        // Use raw SQL for vector similarity search with cosine similarity
        // This is more reliable than trying to use LINQ with vector operations
        var vectorString = "[" + string.Join(",", queryEmbedding) + "]";
        
        var sql = @"
            SELECT 
                d.Id as DocumentId,
                d.Title,
                d.Content,
                d.Category,
                1 - (de.Embedding <=> @queryVector::vector) as Similarity
            FROM ""Documents"" d
            INNER JOIN ""DocumentEmbeddings"" de ON d.Id = de.""DocumentId""
            WHERE 1 - (de.Embedding <=> @queryVector::vector) > @threshold
            ORDER BY de.Embedding <=> @queryVector::vector
            LIMIT @maxResults";

        var results = await _context.Database
            .SqlQueryRaw<SearchResult>(sql,
                new Npgsql.NpgsqlParameter("@queryVector", vectorString),
                new Npgsql.NpgsqlParameter("@threshold", similarityThreshold),
                new Npgsql.NpgsqlParameter("@maxResults", maxResults))
            .ToListAsync();

        return results;
    }

    public async Task<List<SearchResult>> SearchSimilarAsync(string query, int maxResults = 5, double similarityThreshold = 0.7)
    {
        var queryEmbedding = await _embeddingService.GenerateEmbeddingAsync(query);
        return await SearchSimilarAsync(queryEmbedding, maxResults, similarityThreshold);
    }
}
