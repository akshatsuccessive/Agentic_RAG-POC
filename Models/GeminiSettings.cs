namespace AgenticRAGPOC2.Models;

// Google Gemini API settings: API key, chat model, and embedding model IDs
class GeminiSettings
{
    public string ApiKey { get; init; } = string.Empty;
    public string ModelId { get; init; } = null!;
    public string EmbeddingModelId { get; init; } = null!;

    // Validates that all required Gemini API settings are configured
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(ApiKey))
        {
            throw new InvalidOperationException("Gemini:ApiKey is missing in appsettings.json.");
        }

        if (string.IsNullOrWhiteSpace(ModelId))
        {
            throw new InvalidOperationException("Gemini:ModelId is missing in appsettings.json.");
        }

        if (string.IsNullOrWhiteSpace(EmbeddingModelId))
        {
            throw new InvalidOperationException("Gemini:EmbeddingModelId is missing in appsettings.json.");
        }
    }
}
