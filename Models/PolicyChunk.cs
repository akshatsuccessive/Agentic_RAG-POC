namespace AgenticRAGPOC2.Models;

// A slice of source document text with word indices, id, and embedding vector
class PolicyChunk{
    public required string Id { get; init; }
    public required string SourceFileName { get; init; }
    public required int ChunkNumber { get; init; }
    public required int StartWordIndex { get; init; }
    public required int EndWordIndex { get; init; }
    public required string Text { get; init; }
    public float[] Embedding { get; set; } = [];
}
