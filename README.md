# AgenticRAGPOC2

A simple .NET console RAG application that:

- reads PDF files from `Documents/`
- extracts and chunks their text
- creates embeddings with Gemini
- stores vectors in `Data/vector-store.json`
- answers user questions using Semantic Kernel
- can use either `Gemini` or `Groq` as the chat model

## Project Flow

1. Load settings from `appsettings.json`
2. Read PDF files from `Documents/`
3. Extract plain text from each PDF
4. Split text into overlapping chunks
5. Generate embeddings for each chunk
6. Save embedded chunks to the vector store
7. Accept a user query in the console
8. Convert the query into an embedding
9. Retrieve the most similar chunks
10. Let the agent answer using retrieved context or web search

## Prerequisites

- .NET 10 SDK
- A Gemini API key
- Optional: a Groq API key
- Optional: a SerpAPI key for web search

## Setup

1. Copy `appsettings.example.json` to `appsettings.json`
2. Fill in your API keys and model IDs
3. Put PDF files inside `Documents/`
4. Run the application:

```powershell
dotnet run
```

## Configuration

Use `appsettings.json` with these sections:

- `Gemini`
- `Groq`
- `WebSearch`

`Gemini` is required for embeddings. `Groq` is only needed if you want Groq as the chat model. `WebSearch` is optional.

## Important Folders

- `Documents/` - input PDF files
- `Data/` - generated vector store data
- `Models/` - data models and pipeline options
- `Services/` - extraction, chunking, embedding, retrieval, and agent logic
- `Tools/` - Semantic Kernel plugins for vector and web search
- `Helpers/` - path and PDF loading helpers

## Notes

- `appsettings.json` is ignored by git because it contains secrets.
- Files inside `Documents/` can be committed if you want to share the input PDFs with the repository.
- `Data/vector-store.json` is generated locally and should not be committed.
- If PDFs change, the vector store is rebuilt automatically.
