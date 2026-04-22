using System.ComponentModel;
using System.Text;
using System.Text.Json;
using Microsoft.SemanticKernel;

namespace AgenticRAGPOC2.Tools;

class WebSearchPlugin
{
    private readonly HttpClient _httpClient;
    private readonly string? _apiKey;

    public WebSearchPlugin(string? apiKey = null)
    {
        _httpClient = new HttpClient();
        _apiKey = apiKey;
    }

    // Performs web search using SerpAPI for current events and external information
    [KernelFunction]
    [Description("Search the web for current information, news, or topics not covered in company documents. Use this for general knowledge, recent events, or external information.")]
    public async Task<string> SearchWeb([Description("The search query to find information on the web")] string query)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            return "Web search is not configured. Please provide SerpAPI key in appsettings.json under WebSearch:ApiKey. Get your free key at https://serpapi.com/ (100 searches/month free)";
        }

        try
        {
            var url = $"https://serpapi.com/search.json?q={Uri.EscapeDataString(query)}&api_key={_apiKey}&num=5";
            var response = await _httpClient.GetStringAsync(url);
            
            var results = ParseSerpApiResults(response);
            return $"{results}\n\nSource: Web Search";
        }
        catch (Exception ex)
        {
            return $"Web search failed: {ex.Message}. Please check your SerpAPI key at https://serpapi.com/manage-api-key";
        }
    }

    // Extracts title, snippet, and URL from SerpAPI JSON response
    private static string ParseSerpApiResults(string jsonResponse)
    {
        try
        {
            var doc = JsonDocument.Parse(jsonResponse);
            var results = new StringBuilder();

            if (doc.RootElement.TryGetProperty("organic_results", out var organicResults))
            {
                foreach (var item in organicResults.EnumerateArray())
                {
                    var title = item.GetProperty("title").GetString() ?? "";
                    var snippet = item.TryGetProperty("snippet", out var snippetProp) 
                        ? snippetProp.GetString() ?? "" 
                        : "";
                    var link = item.GetProperty("link").GetString() ?? "";
                    
                    results.AppendLine($"Title: {title}");
                    results.AppendLine($"Summary: {snippet}");
                    results.AppendLine($"URL: {link}");
                    results.AppendLine();
                }
            }

            return results.Length > 0 ? results.ToString() : "No web search results found.";
        }
        catch
        {
            return "Failed to parse web search results.";
        }
    }
}
