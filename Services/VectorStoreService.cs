using System.Text.Json;
using Microsoft.Extensions.AI;
using AgenticRAGPOC2.Helpers;
using AgenticRAGPOC2.Models;

namespace AgenticRAGPOC2.Services;

class VectorStoreService
{
    private readonly PdfTextExtractor _pdfTextExtractor;
    private readonly TextChunker _textChunker;
    private readonly EmbeddingService _embeddingService;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public VectorStoreService(PdfTextExtractor pdfTextExtractor, TextChunker textChunker, EmbeddingService embeddingService)
    {
        _pdfTextExtractor = pdfTextExtractor;
        _textChunker = textChunker;
        _embeddingService = embeddingService;
    }

    // Loads existing vector store from disk or creates new one by processing PDF documents
    public async Task<VectorStoreSnapshot> LoadOrCreateAsync(
        IReadOnlyList<string> pdfFiles,
        string vectorStorePath,
        IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
        string embeddingModelId,
        int chunkSizeWords,
        int chunkOverlapWords)
    {
        var projectRoot = ProjectPaths.FindProjectRoot(AppContext.BaseDirectory);
        var manifest = pdfFiles
            .Select(path => DocumentFingerprint.Create(path, projectRoot))
            .ToList();

        if (File.Exists(vectorStorePath))
        {
            try
            {
                var existingJson = await File.ReadAllTextAsync(vectorStorePath);
                var existingStore = JsonSerializer.Deserialize<VectorStoreSnapshot>(existingJson, JsonOptions);

                if (existingStore is not null &&
                    existingStore.EmbeddingModelId == embeddingModelId &&
                    existingStore.ChunkSizeWords == chunkSizeWords &&
                    existingStore.ChunkOverlapWords == chunkOverlapWords &&
                    existingStore.Documents.SequenceEqual(manifest))
                {
                    return existingStore;
                }
            }
            catch
            {
                Console.WriteLine("Existing vector store could not be read. Rebuilding it...");
            }
        }

        Console.WriteLine("Creating vector store...");

        var allChunks = new List<PolicyChunk>();

        foreach (var pdfFile in pdfFiles)
        {
            var relativePath = Path.GetRelativePath(projectRoot, pdfFile);
            // Step 1: Extract text from PDF file
            Console.WriteLine($"Step 1 - PDF ingestion: {relativePath}");

            var documentText = _pdfTextExtractor.ExtractText(pdfFile);
            // Step 2: Split extracted text into overlapping chunks
            var chunks = _textChunker.CreateChunks(documentText, Path.GetFileName(pdfFile), chunkSizeWords, chunkOverlapWords);

            Console.WriteLine($"Step 2 - Overlap chunking: created {chunks.Count} chunks from {Path.GetFileName(pdfFile)}");
            // Step 3: Generate embeddings for each chunk
            Console.WriteLine("Step 3 - Creating embeddings for each chunk...");

            for (var index = 0; index < chunks.Count; index++)
            {
                var embedding = await _embeddingService.EmbedTextAsync(embeddingGenerator, chunks[index].Text);
                chunks[index].Embedding = embedding.Vector.ToArray();
            }

            // Step 4: Store embedded chunks in vector database
            Console.WriteLine($"Step 4 - Added {chunks.Count} embedded chunks to the in-memory vector store.\n");
            allChunks.AddRange(chunks);
        }

        var snapshot = new VectorStoreSnapshot
        {
            GeneratedAtUtc = DateTime.UtcNow,
            EmbeddingModelId = embeddingModelId,
            ChunkSizeWords = chunkSizeWords,
            ChunkOverlapWords = chunkOverlapWords,
            Documents = manifest,
            Chunks = allChunks
        };

        var json = JsonSerializer.Serialize(snapshot, JsonOptions);
        await File.WriteAllTextAsync(vectorStorePath, json);

        Console.WriteLine($"Vector store saved: {vectorStorePath}\n");

        return snapshot;
    }
}
