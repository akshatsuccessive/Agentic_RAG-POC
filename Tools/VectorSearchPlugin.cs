using System.ComponentModel;
using Microsoft.Extensions.AI;
using Microsoft.SemanticKernel;
using AgenticRAGPOC2.Models;
using AgenticRAGPOC2.Services;

namespace AgenticRAGPOC2.Tools;

class VectorSearchPlugin
{
    private readonly VectorStoreSnapshot _vectorStore;
    private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddingGenerator;
    private readonly EmbeddingService _embeddingService;
    private readonly RetrievalEngine _retrievalEngine;

    public VectorSearchPlugin(
        VectorStoreSnapshot vectorStore, 
        IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
        EmbeddingService embeddingService,
        RetrievalEngine retrievalEngine)
    {
        _vectorStore = vectorStore;
        _embeddingGenerator = embeddingGenerator;
        _embeddingService = embeddingService;
        _retrievalEngine = retrievalEngine;
    }

    // Searches policy documents by converting query to embedding and finding similar chunks
    [KernelFunction]
    [Description("Search the company policy documents database for information. Use this when the user asks about company policies, procedures, benefits, or any internal documentation.")]
    public async Task<string> SearchPolicyDocuments([Description("The search query to find relevant policy information")] string query)
    {
        // Step 1: Convert user query to vector embedding
        var embedding = await _embeddingService.EmbedTextAsync(_embeddingGenerator, query);
        // Step 2: Search vector database for most similar chunks using cosine similarity
        var matches = _retrievalEngine.FindTopMatches(_vectorStore.Chunks, embedding.Vector.Span, RagPipelineOptions.TopMatches);

        if (matches.Count == 0)
        {
            return "No relevant policy documents found for the query.";
        }

        // Step 3: Format and return top matching chunks with source information
        var sourceFileNames = matches
            .Select(match => match.Chunk.SourceFileName)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var results = new List<string>();
        foreach (var match in matches)
        {
            results.Add($"[Source: {match.Chunk.SourceFileName}, Chunk {match.Chunk.ChunkNumber}, Similarity: {match.Score:F4}]\n{match.Chunk.Text}");
        }

        var sourceLine = $"Sources: {string.Join(", ", sourceFileNames)}";
        return $"{string.Join("\n\n---\n\n", results)}\n\n{sourceLine}";
    }
}
