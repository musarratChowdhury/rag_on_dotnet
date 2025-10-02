#!/bin/bash

# Bash script to start the RAG application

echo "Starting RAG on .NET 9 Application..."

# Check if Docker is running
if ! docker version > /dev/null 2>&1; then
    echo "Docker is not running. Please start Docker first."
    exit 1
fi

echo "Docker is running"

# Start PostgreSQL with pgvector
echo "Starting PostgreSQL with pgvector..."
docker-compose up -d

# Wait for PostgreSQL to be ready
echo "Waiting for PostgreSQL to be ready..."
sleep 10

# Check if the database is ready
max_attempts=30
attempt=0
while [ $attempt -lt $max_attempts ]; do
    if docker exec rag_postgres pg_isready -U postgres | grep -q "accepting connections"; then
        echo "PostgreSQL is ready!"
        break
    fi
    
    attempt=$((attempt + 1))
    echo "Waiting for PostgreSQL... (attempt $attempt/$max_attempts)"
    sleep 2
done

if [ $attempt -eq $max_attempts ]; then
    echo "PostgreSQL failed to start within the expected time."
    exit 1
fi

# Navigate to the API project
cd src/RagOnDotnet.Api

# Check if appsettings.json has OpenAI API key configured
if grep -q "your-openai-api-key-here" appsettings.json; then
    echo "WARNING: Please configure your OpenAI API key in appsettings.json"
    echo "Update the 'OpenAI.ApiKey' value with your actual API key."
    echo "Press Enter to continue anyway..."
    read
fi

# Run the application
echo "Starting the .NET application..."
echo "The API will be available at https://localhost:7000"
echo "Swagger UI will be available at https://localhost:7000/swagger"
echo "Press Ctrl+C to stop the application"

dotnet run
