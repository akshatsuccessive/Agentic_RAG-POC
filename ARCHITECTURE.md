# Architecture

## System Overview

This is a Retrieval-Augmented Generation (RAG) application built with .NET 10 and Microsoft Semantic Kernel. It enables an AI agent to answer questions using both internal documents and web search.

## Core Components

### 1. Services Layer

#### PdfTextExtractor
- Extracts raw text from PDF files using PdfPig
- Normalizes whitespace and removes formatting artifacts

#### TextChunker
- Splits documents into overlapping word-based chunks
- Default: 180 words per chunk with 40-word overlap
- Preserves context across chunk boundaries

#### EmbeddingService
- Converts text into vector embeddings using Gemini API
- Wraps the embedding generator for consistent interface

#### VectorStoreService
- Manages the lifecycle of the vector database
- Loads existing store or rebuilds when documents change
- Detects changes using document fingerprints (path, size, timestamp)

#### RetrievalEngine
- Finds most similar chunks using cosine similarity
- Compares query embeddings against stored chunk embeddings
- Returns top-N matches ranked by similarity score

#### AgentService
- Orchestrates the AI conversation flow
- Maintains chat history across turns
- Routes queries to appropriate tools (vector search or web search)

### 2. Models Layer

#### Configuration Models
- `GeminiSettings` - Google Gemini API credentials and model IDs
- `GroqSettings` - Groq API credentials and model ID
- `WebSearchSettings` - SerpAPI key for web search

#### Data Models
- `PolicyChunk` - A text chunk with embedding, metadata, and position info
- `SearchMatch` - A retrieval result with chunk and similarity score
- `VectorStoreSnapshot` - Serialized vector database with all chunks and metadata
- `DocumentFingerprint` - Change detection signature for source files
- `RagPipelineOptions` - Global constants for chunking and retrieval

### 3. Tools Layer

#### VectorSearchPlugin
- Semantic Kernel plugin for searching policy documents
- Converts user query to embedding
- Retrieves and formats top matching chunks
- Returns results with source attribution

#### WebSearchPlugin
- Semantic Kernel plugin for web search via SerpAPI
- Used for current events and external information
- Parses and formats web search results

### 4. Helpers Layer

#### ProjectPaths
- Locates the project root by finding .csproj file
- Ensures consistent path resolution across environments

#### PdfDocumentLoader
- Discovers PDF files in Documents folder
- Validates folder existence
- Returns sorted list of file paths

## Data Flow

### Indexing Phase

```
PDF Files → PdfTextExtractor → TextChunker → EmbeddingService → VectorStoreService
                                                                          ↓
                                                                   vector-store.json
```

1. Read PDF files from `Documents/`
2. Extract and clean text
3. Split into overlapping chunks
4. Generate embeddings for each chunk
5. Save to persistent JSON store

### Query Phase

```
User Query → AgentService → Tool Selection
                               ↓
                    ┌──────────┴──────────┐
                    ↓                     ↓
            VectorSearchPlugin     WebSearchPlugin
                    ↓                     ↓
            RetrievalEngine          SerpAPI
                    ↓                     ↓
            Context Chunks          Web Results
                    └──────────┬──────────┘
                               ↓
                         AI Response
```

1. User enters a question
2. Agent analyzes query intent
3. Agent selects appropriate tool:
   - VectorSearch for internal docs
   - WebSearch for external info
   - Direct response for creative tasks
4. Tool executes and returns context
5. Agent generates final answer with sources

## Design Decisions

### Why Overlapping Chunks?
Overlapping ensures important context isn't split across chunk boundaries. A 40-word overlap preserves continuity while keeping chunks semantically coherent.

### Why Document Fingerprints?
Instead of rebuilding the vector store on every run, fingerprints detect changes. Only rebuild if:
- Files are added/removed
- File content changes (size or timestamp)
- Chunking parameters change
- Embedding model changes

### Why JSON for Vector Store?
Simple, readable, portable, and sufficient for small-to-medium document sets. For production scale, consider a dedicated vector database.

### Why Two Embedding Generators?
The app creates embeddings twice:
1. During indexing (batch processing)
2. During query (single embedding per question)

Both use the same model to ensure vector space compatibility.

### Why Semantic Kernel?
Semantic Kernel provides:
- Unified interface for multiple LLM providers
- Built-in function calling (tool use)
- Chat history management
- Plugin architecture

## Technology Stack

- **.NET 10** - Runtime and base framework
- **Microsoft Semantic Kernel** - AI orchestration
- **Google Gemini** - Embeddings and optional chat
- **Groq** - Optional fast chat inference
- **PdfPig** - PDF text extraction
- **SerpAPI** - Web search integration

## Extension Points

To extend this application:

1. **Add new document types**: Create extractors for Word, HTML, or markdown
2. **Add new tools**: Implement Semantic Kernel plugins for databases, APIs, etc.
3. **Improve chunking**: Use semantic chunking instead of word-count windows
4. **Add reranking**: Add a cross-encoder reranking step after retrieval
5. **Support streaming**: Stream agent responses for better UX
6. **Add memory**: Persist conversation history across sessions
