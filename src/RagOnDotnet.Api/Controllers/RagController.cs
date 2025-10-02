using Microsoft.AspNetCore.Mvc;
using RagOnDotnet.Api.Models;
using RagOnDotnet.Api.Services;

namespace RagOnDotnet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RagController : ControllerBase
{
    private readonly IRagService _ragService;

    public RagController(IRagService ragService)
    {
        _ragService = ragService;
    }

    /// <summary>
    /// Ask a question and get an AI-generated answer based on the document knowledge base
    /// </summary>
    /// <param name="request">The question and search parameters</param>
    /// <returns>AI-generated answer with sources</returns>
    [HttpPost("ask")]
    public async Task<ActionResult<AskResponse>> Ask([FromBody] AskRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
        {
            return BadRequest("Question cannot be empty");
        }

        try
        {
            var response = await _ragService.AskAsync(request);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred while processing your question: {ex.Message}");
        }
    }

    /// <summary>
    /// Ask a simple question with default parameters
    /// </summary>
    /// <param name="question">The question to ask</param>
    /// <returns>AI-generated answer with sources</returns>
    [HttpGet("ask")]
    public async Task<ActionResult<AskResponse>> AskSimple([FromQuery] string question)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return BadRequest("Question cannot be empty");
        }

        var request = new AskRequest
        {
            Question = question,
            MaxResults = 5,
            SimilarityThreshold = 0.7
        };

        try
        {
            var response = await _ragService.AskAsync(request);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred while processing your question: {ex.Message}");
        }
    }
}
