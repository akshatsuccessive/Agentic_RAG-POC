namespace AgenticRAGPOC2.Models;

// SerpAPI web search configuration (API key)
class WebSearchSettings
{
    public string? ApiKey { get; set; }

    // Checks if web search API key is configured and warns if missing
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(ApiKey))
        {
            Console.WriteLine("Warning: WebSearch:ApiKey not configured. Web search will be disabled.");
        }
    }
}
