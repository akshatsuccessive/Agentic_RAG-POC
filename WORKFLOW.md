# Workflow

## 1. Startup

1. Find the project root
2. Load `appsettings.json`
3. Validate Gemini and optional service settings
4. Prepare the `Data/` folder

## 2. Document Ingestion

1. Read PDF files from `Documents/`
2. Extract text from each PDF
3. Clean and normalize the text
4. Split text into overlapping chunks

## 3. Vector Store Creation

1. Create an embedding for every chunk
2. Attach the embedding to the chunk metadata
3. Save all chunks into `Data/vector-store.json`
4. Reuse the saved store if source files and settings have not changed

## 4. Model Selection

1. Ask the user to choose `Gemini` or `Groq`
2. Build the Semantic Kernel with the selected chat model
3. Keep Gemini as the embedding model

## 5. Query Handling

1. Read the user query from the console
2. Convert the query into an embedding
3. Compare it with stored chunk embeddings
4. Return the top matching chunks
5. Let the agent answer with the retrieved context

## 6. Tool Routing

The agent chooses between:

- `VectorSearch` for internal policy and document questions
- `WebSearch` for current or external information
- direct answering for general conversation

## 7. Exit

1. Continue the chat loop until the user enters `exit`
2. End the application cleanly
