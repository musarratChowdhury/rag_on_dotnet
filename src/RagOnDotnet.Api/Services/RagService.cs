using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using RagOnDotnet.Api.Models;

namespace RagOnDotnet.Api.Services;

public class RagService : IRagService
{
    private readonly Kernel _kernel;
    private readonly IVectorSearchService _vectorSearchService;

    public RagService(Kernel kernel, IVectorSearchService vectorSearchService)
    {
        _kernel = kernel;
        _vectorSearchService = vectorSearchService;
    }

    public async Task<AskResponse> AskAsync(AskRequest request)
    {
        var startTime = DateTime.UtcNow;

        // Step 1: Search for similar documents
        var searchResults = await _vectorSearchService.SearchSimilarAsync(
            request.Question, 
            request.MaxResults, 
            request.SimilarityThreshold);

        if (!searchResults.Any())
        {
            return new AskResponse
            {
                Answer = "I couldn't find any relevant information to answer your question.",
                Sources = new List<SearchResult>(),
                ProcessingTime = DateTime.UtcNow - startTime
            };
        }

        // Step 2: Build context from search results
        var context = BuildContext(searchResults);

        // Step 3: Generate answer using LLM
        var chatCompletionService = _kernel.GetRequiredService<IChatCompletionService>();
        
        var chatHistory = new ChatHistory();
        chatHistory.AddSystemMessage(BuildSystemPrompt());
        chatHistory.AddUserMessage(BuildUserPrompt(request.Question, context));

        var response = await chatCompletionService.GetChatMessageContentAsync(chatHistory);
        var answer = response.Content ?? "I couldn't generate an answer.";

        return new AskResponse
        {
            Answer = answer,
            Sources = searchResults,
            ProcessingTime = DateTime.UtcNow - startTime
        };
    }

    private static string BuildContext(List<SearchResult> searchResults)
    {
        var contextParts = searchResults.Select((result, index) => 
            $"[Source {index + 1}] {result.Title}\n{result.Content}\nSimilarity: {result.Similarity:F3}\n");
        
        return string.Join("\n", contextParts);
    }

    private static string BuildSystemPrompt()
    {
        return @"You are a helpful assistant that answers questions based on the provided context. 
Use only the information from the provided sources to answer the question. 
If the context doesn't contain enough information to answer the question, say so.
Be concise but comprehensive in your answers.
Always cite which sources you used in your response.";
    }

    private static string BuildUserPrompt(string question, string context)
    {
        return $@"Based on the following context, please answer the question: {question}

Context:
{context}

Please provide a clear and accurate answer based on the context above.";
    }
}
