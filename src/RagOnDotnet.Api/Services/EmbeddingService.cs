using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Embeddings;

namespace RagOnDotnet.Api.Services;

public class EmbeddingService : IEmbeddingService
{
    private readonly Kernel _kernel;

    public EmbeddingService(Kernel kernel)
    {
        _kernel = kernel;
    }

    public async Task<float[]> GenerateEmbeddingAsync(string text)
    {
#pragma warning disable SKEXP0001 // Type is for evaluation purposes only and is subject to change or removal in future updates.
        var embeddingService = _kernel.GetRequiredService<ITextEmbeddingGenerationService>();
        var embeddings = await embeddingService.GenerateEmbeddingsAsync([text]);
#pragma warning restore SKEXP0001 // Type is for evaluation purposes only and is subject to change or removal in future updates.
        return embeddings.First().ToArray();
    }

    public async Task<List<float[]>> GenerateEmbeddingsAsync(List<string> texts)
    {
#pragma warning disable SKEXP0001 // Type is for evaluation purposes only and is subject to change or removal in future updates.
        var embeddingService = _kernel.GetRequiredService<ITextEmbeddingGenerationService>();
        var embeddings = await embeddingService.GenerateEmbeddingsAsync(texts);
#pragma warning restore SKEXP0001 // Type is for evaluation purposes only and is subject to change or removal in future updates.
        return embeddings.Select(e => e.ToArray()).ToList();
    }
}
