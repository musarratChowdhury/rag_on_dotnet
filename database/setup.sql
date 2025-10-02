-- Create database
CREATE DATABASE rag_dotnet;

-- Connect to the database
\c rag_dotnet;

-- Enable the pgvector extension
CREATE EXTENSION IF NOT EXISTS vector;

-- Verify the extension is installed
SELECT * FROM pg_extension WHERE extname = 'vector';
