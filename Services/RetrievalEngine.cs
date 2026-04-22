using AgenticRAGPOC2.Models;

namespace AgenticRAGPOC2.Services;

class RetrievalEngine
{
    // Finds most similar chunks by comparing query embedding with stored chunk embeddings
    public List<SearchMatch> FindTopMatches(IReadOnlyList<PolicyChunk> chunks, ReadOnlySpan<float> questionEmbedding, int topMatches)
    {
        var matches = new List<SearchMatch>(chunks.Count);

        foreach (var chunk in chunks)
        {
            matches.Add(new SearchMatch
            {
                Chunk = chunk,
                Score = CosineSimilarity(questionEmbedding, chunk.Embedding)
            });
        }

        return matches
            .OrderByDescending(match => match.Score)
            .Take(topMatches)
            .ToList();
    }

    // Calculates cosine similarity between two vectors (ranges from -1 to 1, higher is more similar)
    private double CosineSimilarity(ReadOnlySpan<float> left, IReadOnlyList<float> right)
    {
        if (right.Count == 0 || left.Length != right.Count)
        {
            return 0;
        }

        double dot = 0;
        double leftMagnitude = 0;
        double rightMagnitude = 0;

        for (var index = 0; index < left.Length; index++)
        {
            var leftValue = left[index];
            var rightValue = right[index];

            dot += leftValue * rightValue;
            leftMagnitude += leftValue * leftValue;
            rightMagnitude += rightValue * rightValue;
        }

        if (leftMagnitude == 0 || rightMagnitude == 0)
        {
            return 0;
        }

        return dot / (Math.Sqrt(leftMagnitude) * Math.Sqrt(rightMagnitude));
    }
}
