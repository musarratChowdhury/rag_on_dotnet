-- Initialize pgvector extension and create necessary functions
-- This script should be run after the database is created

-- Enable the pgvector extension
CREATE EXTENSION IF NOT EXISTS vector;

-- Create a function to convert string embeddings to vector type
CREATE OR REPLACE FUNCTION convert_embedding_to_vector()
RETURNS void AS $$
BEGIN
    -- This function will be called by the application to ensure proper vector setup
    -- The actual conversion is handled by Entity Framework migrations
    RAISE NOTICE 'Vector extension is ready for use';
END;
$$ LANGUAGE plpgsql;

-- Create index for vector similarity search (this will be created by EF migrations)
-- CREATE INDEX CONCURRENTLY IF NOT EXISTS idx_document_embeddings_vector 
-- ON "DocumentEmbeddings" USING ivfflat (Embedding vector_cosine_ops) WITH (lists = 100);
