namespace AgenticRAGPOC2.Models;

// RAG pipeline defaults: chunk size, overlap, and number of top retrieval matches
static class RagPipelineOptions
{
    public const int ChunkSizeWords = 180;
    public const int ChunkOverlapWords = 40;
    public const int TopMatches = 5;
}
