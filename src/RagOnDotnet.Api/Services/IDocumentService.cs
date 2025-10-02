using RagOnDotnet.Api.Models;

namespace RagOnDotnet.Api.Services;

public interface IDocumentService
{
    Task<Document> AddDocumentAsync(string title, string content, string? category = null);
    Task<List<Document>> GetAllDocumentsAsync();
    Task<Document?> GetDocumentByIdAsync(int id);
    Task<bool> DeleteDocumentAsync(int id);
    Task SeedSampleDataAsync();
}
