namespace AgenticRAGPOC2.Models;

// One retrieval hit: a policy chunk plus its similarity score vs the query embedding
class SearchMatch{
    public required PolicyChunk Chunk { get; init; }
    public required double Score { get; init; }
}
