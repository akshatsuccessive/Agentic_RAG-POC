using System.Text.RegularExpressions;
using AgenticRAGPOC2.Models;

namespace AgenticRAGPOC2.Services;

class TextChunker
{
    // Splits text into overlapping chunks with specified word count for better semantic retrieval
    public List<PolicyChunk> CreateChunks(string text, string sourceFileName, int chunkSizeWords, int chunkOverlapWords)
    {
        var cleanedText = text.Trim();
        if (string.IsNullOrWhiteSpace(cleanedText))
        {
            return [];
        }

        var words = Regex.Split(cleanedText, @"\s+")
            .Where(word => !string.IsNullOrWhiteSpace(word))
            .ToArray();

        if (words.Length == 0)
        {
            return [];
        }

        var step = Math.Max(1, chunkSizeWords - chunkOverlapWords);
        var chunks = new List<PolicyChunk>();
        var chunkNumber = 1;

        for (var start = 0; start < words.Length; start += step)
        {
            var endExclusive = Math.Min(start + chunkSizeWords, words.Length);
            var chunkWords = words[start..endExclusive];
            var chunkText = string.Join(' ', chunkWords).Trim();

            if (!string.IsNullOrWhiteSpace(chunkText))
            {
                chunks.Add(new PolicyChunk
                {
                    Id = $"{Path.GetFileNameWithoutExtension(sourceFileName)}-chunk-{chunkNumber}",
                    SourceFileName = sourceFileName,
                    ChunkNumber = chunkNumber,
                    StartWordIndex = start,
                    EndWordIndex = endExclusive - 1,
                    Text = chunkText,
                    Embedding = []
                });

                chunkNumber++;
            }

            if (endExclusive >= words.Length)
            {
                break;
            }
        }

        return chunks;
    }
}
