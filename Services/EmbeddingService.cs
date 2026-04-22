using Microsoft.Extensions.AI;

namespace AgenticRAGPOC2.Services;

class EmbeddingService
{
    // Converts text into vector embeddings using AI model
    public Task<Embedding<float>> EmbedTextAsync(IEmbeddingGenerator<string, Embedding<float>> generator, string text)
    {
        return generator.GenerateAsync(text);
    }
}
