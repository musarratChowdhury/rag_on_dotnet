# RAG on .NET - Text-only RAG with Semantic Kernel and PostgreSQL

This project demonstrates how to build a Retrieval-Augmented Generation (RAG) system using .NET 9, Semantic Kernel, and PostgreSQL with pgvector extension.

## Features

- **Document Ingestion**: Store text documents with automatic embedding generation
- **Vector Search**: Find similar documents using cosine similarity in PostgreSQL
- **AI-Powered Q&A**: Generate answers using OpenAI's GPT models via Semantic Kernel
- **RESTful API**: Clean API endpoints for document management and question answering

## Architecture

```
User Question → Embedding → Vector Search → Context Retrieval → LLM → Answer
```

1. **Document Storage**: Text documents are stored in PostgreSQL with their embeddings
2. **Query Processing**: User questions are converted to embeddings
3. **Vector Search**: Similar documents are found using pgvector's cosine similarity
4. **Context Building**: Retrieved documents are used as context for the LLM
5. **Answer Generation**: Semantic Kernel generates answers using OpenAI's GPT models

## Prerequisites

- .NET 9 SDK
- Docker and Docker Compose (for PostgreSQL with pgvector)
- OpenAI API Key

## Quick Start

### 1. Clone and Setup

```bash
git clone <repository-url>
cd rag_on_dotnet
```

### 2. Start PostgreSQL with pgvector

```bash
docker-compose up -d
```

This will start PostgreSQL with the pgvector extension enabled.

### 3. Configure OpenAI API Key

Update `src/RagOnDotnet.Api/appsettings.json`:

```json
{
  "OpenAI": {
    "ApiKey": "your-openai-api-key-here",
    "ModelId": "gpt-3.5-turbo",
    "EmbeddingModelId": "text-embedding-ada-002"
  }
}
```

### 4. Run the Application

```bash
cd src/RagOnDotnet.Api
dotnet run
```

The API will be available at `https://localhost:7000` (or the port shown in the console).

### 5. Seed Sample Data

```bash
curl -X POST "https://localhost:7000/api/documents/seed"
```

### 6. Ask Questions

```bash
curl -X GET "https://localhost:7000/api/rag/ask?question=What%20is%20your%20company%20about?"
```

Or use the Swagger UI at `https://localhost:7000/swagger`.

## API Endpoints

### Documents

- `GET /api/documents` - Get all documents
- `GET /api/documents/{id}` - Get document by ID
- `POST /api/documents` - Add new document
- `DELETE /api/documents/{id}` - Delete document
- `POST /api/documents/seed` - Seed sample data

### RAG

- `GET /api/rag/ask?question={question}` - Ask a simple question
- `POST /api/rag/ask` - Ask a question with advanced parameters

## Example Usage

### Add a Document

```bash
curl -X POST "https://localhost:7000/api/documents" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Product Features",
    "content": "Our product includes AI-powered analytics, real-time processing, and automated insights.",
    "category": "Product"
  }'
```

### Ask a Question

```bash
curl -X POST "https://localhost:7000/api/rag/ask" \
  -H "Content-Type: application/json" \
  -d '{
    "question": "What features does your product have?",
    "maxResults": 3,
    "similarityThreshold": 0.8
  }'
```

## Configuration

### Database Connection

Update the connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5435;Database=rag_dotnet;Username=postgres;Password=root"
  }
}
```

### OpenAI Models

You can customize the models used:

```json
{
  "OpenAI": {
    "ModelId": "gpt-4",                    // Chat completion model
    "EmbeddingModelId": "text-embedding-3-small"  // Embedding model
  }
}
```

## Project Structure

```
src/RagOnDotnet.Api/
├── Controllers/          # API controllers
├── Data/                # Entity Framework context
├── Models/              # Data models and DTOs
├── Services/            # Business logic services
├── Program.cs           # Application startup
└── appsettings.json     # Configuration

database/
└── setup.sql           # Database setup script

docker-compose.yml      # PostgreSQL with pgvector
```

## Key Components

### Services

- **EmbeddingService**: Generates embeddings using OpenAI's embedding API
- **VectorSearchService**: Performs vector similarity search in PostgreSQL
- **RagService**: Orchestrates the RAG pipeline
- **DocumentService**: Manages document CRUD operations

### Models

- **Document**: Represents a text document
- **DocumentEmbedding**: Stores document embeddings with vector data
- **AskRequest/AskResponse**: API request/response models

## Vector Search

The system uses PostgreSQL's pgvector extension for efficient vector similarity search:

```sql
-- Cosine similarity search
SELECT *, 1 - (embedding <=> query_vector) as similarity
FROM document_embeddings
WHERE 1 - (embedding <=> query_vector) > threshold
ORDER BY embedding <=> query_vector
LIMIT max_results;
```

## Performance Considerations

- **Embedding Caching**: Embeddings are generated once and stored
- **Vector Indexing**: Uses IVFFlat index for fast similarity search
- **Batch Processing**: Multiple documents can be processed efficiently
- **Async Operations**: All I/O operations are asynchronous

## Troubleshooting

### Common Issues

1. **PostgreSQL Connection**: Ensure Docker container is running
2. **OpenAI API Key**: Verify the API key is correct and has sufficient credits
3. **pgvector Extension**: Check that the extension is properly installed

### Logs

Check the application logs for detailed error information:

```bash
dotnet run --verbosity detailed
```

## Next Steps

- Add document chunking for large documents
- Implement document update functionality
- Add user authentication and authorization
- Support for multiple embedding models
- Add document metadata filtering
- Implement conversation history

## License

This project is for educational purposes. Please ensure you comply with OpenAI's usage policies when using their APIs.
