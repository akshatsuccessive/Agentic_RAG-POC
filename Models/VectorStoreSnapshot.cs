namespace AgenticRAGPOC2.Models;

// Serialized vector store: document manifest, embedded chunks, and build metadata
class VectorStoreSnapshot{
    public DateTime GeneratedAtUtc { get; set; }
    public string EmbeddingModelId { get; set; } = "";
    public int ChunkSizeWords { get; set; }
    public int ChunkOverlapWords { get; set; }
    public List<DocumentFingerprint> Documents { get; set; } = [];
    public List<PolicyChunk> Chunks { get; set; } = [];
}
