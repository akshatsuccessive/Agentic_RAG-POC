#pragma warning disable SKEXP0070

using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.Google;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using AgenticRAGPOC2;
using AgenticRAGPOC2.Helpers;
using AgenticRAGPOC2.Models;
using AgenticRAGPOC2.Services;
using AgenticRAGPOC2.Tools;

// Initialize project paths for Documents folder and vector store location
var projectRoot = ProjectPaths.FindProjectRoot(AppContext.BaseDirectory);
var documentsDirectory = Path.Combine(projectRoot, "Documents");
var dataDirectory = Path.Combine(projectRoot, "Data");
var vectorStorePath = Path.Combine(dataDirectory, "vector-store.json");

Directory.CreateDirectory(dataDirectory);

// Load configuration from appsettings.json
var configuration = new ConfigurationBuilder()
    .SetBasePath(projectRoot)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .Build();

// Load and validate API settings for web search and Gemini
var webSearchSettings = configuration.GetSection("WebSearch").Get<WebSearchSettings>() ?? new WebSearchSettings();
webSearchSettings.Validate();

var geminiSettings = configuration.GetSection("Gemini").Get<GeminiSettings>() ?? new GeminiSettings();
geminiSettings.Validate();

// Initialize core RAG services for text extraction, chunking, embedding, and retrieval
var pdfTextExtractor = new PdfTextExtractor();
var textChunker = new TextChunker();
var embeddingService = new EmbeddingService();
var retrievalEngine = new RetrievalEngine();

// Set up embedding generator using Gemini API for vector creation
var embeddingKernelBuilder = Kernel.CreateBuilder();
embeddingKernelBuilder.Services.AddGoogleAIEmbeddingGenerator(
    modelId: geminiSettings.EmbeddingModelId,
    apiKey: geminiSettings.ApiKey,
    apiVersion: GoogleAIVersion.V1_Beta);
var embeddingKernel = embeddingKernelBuilder.Build();
var embeddingGenerator = embeddingKernel.GetRequiredService<IEmbeddingGenerator<string, Embedding<float>>>();

// Load PDF files from Documents folder
if (!PdfDocumentLoader.TryGetOrderedPdfFiles(documentsDirectory, out var pdfFiles))
{
    return;
}

// Build or load vector store from PDFs (Steps 1-4: extract, chunk, embed, store)
var vectorStoreService = new VectorStoreService(pdfTextExtractor, textChunker, embeddingService);
var vectorStore = await vectorStoreService.LoadOrCreateAsync(
    pdfFiles,
    vectorStorePath,
    embeddingGenerator,
    geminiSettings.EmbeddingModelId,
    RagPipelineOptions.ChunkSizeWords,
    RagPipelineOptions.ChunkOverlapWords);

// Prompt user to select chat completion model (Gemini or Groq)
int modelChoice;
while (true)
{
    Console.WriteLine("Select chat model:");
    Console.WriteLine("  1 - Gemini");
    Console.WriteLine("  2 - Groq");
    Console.Write("Enter choice: ");
    var selection = int.Parse(Console.ReadLine()!);

    switch (selection)
    {
        case 1:
            modelChoice = 1;
            break;
        case 2:
            modelChoice = 2;
            break;
        default:
            Console.WriteLine("Invalid choice. Please enter 1 or 2.");
            continue;
    }

    break;
}

// Configure Semantic Kernel with selected chat model and embedding generator
var kernelBuilder = Kernel.CreateBuilder();

switch (modelChoice)
{
    case 1:
        // Configure Gemini for chat completion and embeddings
        kernelBuilder.AddGoogleAIGeminiChatCompletion(
            modelId: geminiSettings.ModelId,
            apiKey: geminiSettings.ApiKey,
            apiVersion: GoogleAIVersion.V1_Beta);
        kernelBuilder.Services.AddGoogleAIEmbeddingGenerator(
            modelId: geminiSettings.EmbeddingModelId,
            apiKey: geminiSettings.ApiKey,
            apiVersion: GoogleAIVersion.V1_Beta);
        break;

    case 2:
        // Configure Groq for chat completion, Gemini for embeddings
        var groqSettings = configuration.GetSection("Groq").Get<GroqSettings>() ?? new GroqSettings();
        groqSettings.Validate();
        kernelBuilder.AddOpenAIChatCompletion(
            modelId: groqSettings.ModelId,
            apiKey: groqSettings.ApiKey,
            endpoint: new Uri("https://api.groq.com/openai/v1"));
        kernelBuilder.Services.AddGoogleAIEmbeddingGenerator(
            modelId: geminiSettings.EmbeddingModelId,
            apiKey: geminiSettings.ApiKey,
            apiVersion: GoogleAIVersion.V1_Beta);
        break;
}

var kernel = kernelBuilder.Build();
embeddingGenerator = kernel.GetRequiredService<IEmbeddingGenerator<string, Embedding<float>>>();

// Register plugins for vector search (policy docs) and web search
var vectorSearchPlugin = new VectorSearchPlugin(vectorStore, embeddingGenerator, embeddingService, retrievalEngine);
var webSearchPlugin = new WebSearchPlugin(webSearchSettings.ApiKey);

kernel.Plugins.AddFromObject(vectorSearchPlugin, "VectorSearch");
kernel.Plugins.AddFromObject(webSearchPlugin, "WebSearch");

// Initialize AI agent with configured kernel and plugins
var agent = new AgentService(kernel);

// Start interactive chat loop for user queries
Console.WriteLine();
Console.WriteLine("Ask a question below — the agent will answer.");
Console.WriteLine("Type 'exit' to quit.");
Console.WriteLine();

while (true)
{
    Console.Write("You: ");
    var input = Console.ReadLine();

    if (string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    if (string.IsNullOrWhiteSpace(input))
    {
        continue;
    }

    Console.WriteLine();
    Console.Write("Agent: ");

    // Process query: agent decides which tool to use (vector search or web search)
    var response = await agent.ProcessQueryAsync(input);
    Console.WriteLine(response);
    Console.WriteLine();
}
