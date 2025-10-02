using Microsoft.AspNetCore.Mvc;
using RagOnDotnet.Api.Models;
using RagOnDotnet.Api.Services;

namespace RagOnDotnet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly IDocumentService _documentService;

    public DocumentsController(IDocumentService documentService)
    {
        _documentService = documentService;
    }

    /// <summary>
    /// Get all documents in the knowledge base
    /// </summary>
    /// <returns>List of all documents</returns>
    [HttpGet]
    public async Task<ActionResult<List<Document>>> GetAllDocuments()
    {
        try
        {
            var documents = await _documentService.GetAllDocumentsAsync();
            return Ok(documents);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred while retrieving documents: {ex.Message}");
        }
    }

    /// <summary>
    /// Get a specific document by ID
    /// </summary>
    /// <param name="id">Document ID</param>
    /// <returns>Document details</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<Document>> GetDocument(int id)
    {
        try
        {
            var document = await _documentService.GetDocumentByIdAsync(id);
            if (document == null)
            {
                return NotFound($"Document with ID {id} not found");
            }
            return Ok(document);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred while retrieving the document: {ex.Message}");
        }
    }

    /// <summary>
    /// Add a new document to the knowledge base
    /// </summary>
    /// <param name="request">Document details</param>
    /// <returns>Created document</returns>
    [HttpPost]
    public async Task<ActionResult<Document>> AddDocument([FromBody] AddDocumentRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Content))
        {
            return BadRequest("Title and content are required");
        }

        try
        {
            var document = await _documentService.AddDocumentAsync(request.Title, request.Content, request.Category);
            return CreatedAtAction(nameof(GetDocument), new { id = document.Id }, document);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred while adding the document: {ex.Message}");
        }
    }

    /// <summary>
    /// Delete a document from the knowledge base
    /// </summary>
    /// <param name="id">Document ID</param>
    /// <returns>Success status</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteDocument(int id)
    {
        try
        {
            var success = await _documentService.DeleteDocumentAsync(id);
            if (!success)
            {
                return NotFound($"Document with ID {id} not found");
            }
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred while deleting the document: {ex.Message}");
        }
    }

    /// <summary>
    /// Seed the database with sample documents for testing
    /// </summary>
    /// <returns>Success status</returns>
    [HttpPost("seed")]
    public async Task<ActionResult> SeedSampleData()
    {
        try
        {
            await _documentService.SeedSampleDataAsync();
            return Ok("Sample data seeded successfully");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred while seeding sample data: {ex.Message}");
        }
    }
}

public class AddDocumentRequest
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Category { get; set; }
}
