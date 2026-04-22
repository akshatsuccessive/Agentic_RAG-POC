namespace AgenticRAGPOC2.Models;

// Groq chat completion API settings (API key and model id)
class GroqSettings
{
    public string ApiKey { get; init; } = string.Empty;
    public string ModelId { get; init; } = string.Empty;

    // Validates that all required Groq API settings are configured
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(ApiKey))
        {
            throw new InvalidOperationException("Groq:ApiKey is missing in appsettings.json.");
        }

        if (string.IsNullOrWhiteSpace(ModelId))
        {
            throw new InvalidOperationException("Groq:ModelId is missing in appsettings.json.");
        }
    }
}
