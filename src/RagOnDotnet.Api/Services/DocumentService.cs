using Microsoft.EntityFrameworkCore;
using RagOnDotnet.Api.Data;
using RagOnDotnet.Api.Models;

namespace RagOnDotnet.Api.Services;

public class DocumentService : IDocumentService
{
    private readonly RagDbContext _context;
    private readonly IEmbeddingService _embeddingService;

    public DocumentService(RagDbContext context, IEmbeddingService embeddingService)
    {
        _context = context;
        _embeddingService = embeddingService;
    }

    public async Task<Document> AddDocumentAsync(string title, string content, string? category = null)
    {
        var document = new Document
        {
            Title = title,
            Content = content,
            Category = category,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Documents.Add(document);
        await _context.SaveChangesAsync();

        // Generate and store embedding
        var embedding = await _embeddingService.GenerateEmbeddingAsync(content);
        var documentEmbedding = new DocumentEmbedding
        {
            DocumentId = document.Id,
            Embedding = embedding,
            Model = "text-embedding-ada-002",
            CreatedAt = DateTime.UtcNow
        };

        _context.DocumentEmbeddings.Add(documentEmbedding);
        await _context.SaveChangesAsync();

        return document;
    }

    public async Task<List<Document>> GetAllDocumentsAsync()
    {
        return await _context.Documents
            .Include(d => d.Embeddings)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync();
    }

    public async Task<Document?> GetDocumentByIdAsync(int id)
    {
        return await _context.Documents
            .Include(d => d.Embeddings)
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task<bool> DeleteDocumentAsync(int id)
    {
        var document = await _context.Documents.FindAsync(id);
        if (document == null)
            return false;

        _context.Documents.Remove(document);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task SeedSampleDataAsync()
    {
        // Check if we already have documents
        if (await _context.Documents.AnyAsync())
            return;

        var sampleDocuments = new[]
        {
            new { Title = "Company Overview", Content = "Our company is a leading technology firm specializing in artificial intelligence and machine learning solutions. We were founded in 2010 and have grown to over 500 employees worldwide. Our mission is to democratize AI and make it accessible to businesses of all sizes.", Category = "Company" },
            new { Title = "Product Features", Content = "Our flagship product includes advanced natural language processing capabilities, real-time data analytics, and automated decision-making tools. The platform supports multiple languages and integrates seamlessly with existing business systems. Key features include sentiment analysis, text classification, and predictive modeling.", Category = "Product" },
            new { Title = "Pricing Information", Content = "We offer flexible pricing plans to suit different business needs. Our Starter plan is $99/month for small teams, Professional plan is $299/month for growing businesses, and Enterprise plan starts at $999/month with custom features and dedicated support. All plans include 24/7 customer support and regular updates.", Category = "Pricing" },
            new { Title = "Technical Support", Content = "Our technical support team is available 24/7 to help with any issues. You can reach us via email at support@company.com, phone at +1-800-SUPPORT, or through our online chat system. We also provide comprehensive documentation, video tutorials, and a knowledge base with frequently asked questions.", Category = "Support" },
            new { Title = "API Documentation", Content = "Our RESTful API allows developers to integrate our AI capabilities into their applications. The API supports authentication via API keys, rate limiting, and comprehensive error handling. Endpoints include text analysis, image processing, and data prediction. All responses are in JSON format with detailed status codes.", Category = "Technical" },
            new { Title = "Security and Compliance", Content = "We take security seriously and are SOC 2 Type II compliant. All data is encrypted in transit and at rest using industry-standard encryption. We are GDPR compliant and offer data residency options. Regular security audits and penetration testing ensure our platform remains secure.", Category = "Security" },
            new { Title = "Getting Started Guide", Content = "To get started with our platform, first create an account and verify your email. Then, set up your first project by choosing a template or starting from scratch. Upload your data, configure your AI models, and start training. Our onboarding wizard will guide you through each step with helpful tips and best practices.", Category = "Getting Started" },
            new { Title = "Best Practices", Content = "For optimal results, ensure your training data is clean and representative of your use case. Use data augmentation techniques to improve model performance. Regularly monitor model performance and retrain when necessary. Implement proper validation and testing procedures before deploying to production.", Category = "Best Practices" }
        };

        foreach (var doc in sampleDocuments)
        {
            await AddDocumentAsync(doc.Title, doc.Content, doc.Category);
        }
    }

}
