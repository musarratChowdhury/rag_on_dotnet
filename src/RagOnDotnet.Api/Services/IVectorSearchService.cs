using RagOnDotnet.Api.Models;

namespace RagOnDotnet.Api.Services;

public interface IVectorSearchService
{
    Task<List<SearchResult>> SearchSimilarAsync(float[] queryEmbedding, int maxResults = 5, double similarityThreshold = 0.7);
    Task<List<SearchResult>> SearchSimilarAsync(string query, int maxResults = 5, double similarityThreshold = 0.7);
}
