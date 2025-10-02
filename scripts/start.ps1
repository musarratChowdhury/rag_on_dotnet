# PowerShell script to start the RAG application

Write-Host "Starting RAG on .NET 9 Application..." -ForegroundColor Green

# Check if Docker is running
try {
    docker version | Out-Null
    Write-Host "Docker is running" -ForegroundColor Green
} catch {
    Write-Host "Docker is not running. Please start Docker Desktop first." -ForegroundColor Red
    exit 1
}

# Start PostgreSQL with pgvector
Write-Host "Starting PostgreSQL with pgvector..." -ForegroundColor Yellow
docker-compose up -d

# Wait for PostgreSQL to be ready
Write-Host "Waiting for PostgreSQL to be ready..." -ForegroundColor Yellow
Start-Sleep -Seconds 10

# Check if the database is ready
$maxAttempts = 30
$attempt = 0
do {
    try {
        $result = docker exec rag_postgres pg_isready -U postgres
        if ($result -match "accepting connections") {
            Write-Host "PostgreSQL is ready!" -ForegroundColor Green
            break
        }
    } catch {
        # Continue waiting
    }
    
    $attempt++
    Write-Host "Waiting for PostgreSQL... (attempt $attempt/$maxAttempts)" -ForegroundColor Yellow
    Start-Sleep -Seconds 2
} while ($attempt -lt $maxAttempts)

if ($attempt -eq $maxAttempts) {
    Write-Host "PostgreSQL failed to start within the expected time." -ForegroundColor Red
    exit 1
}

# Navigate to the API project
Set-Location "src/RagOnDotnet.Api"

# Check if appsettings.json has OpenAI API key configured
$appSettings = Get-Content "appsettings.json" | ConvertFrom-Json
if ($appSettings.OpenAI.ApiKey -eq "your-openai-api-key-here") {
    Write-Host "WARNING: Please configure your OpenAI API key in appsettings.json" -ForegroundColor Red
    Write-Host "Update the 'OpenAI.ApiKey' value with your actual API key." -ForegroundColor Yellow
    Write-Host "Press any key to continue anyway..." -ForegroundColor Yellow
    $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
}

# Run the application
Write-Host "Starting the .NET application..." -ForegroundColor Green
Write-Host "The API will be available at https://localhost:7000" -ForegroundColor Cyan
Write-Host "Swagger UI will be available at https://localhost:7000/swagger" -ForegroundColor Cyan
Write-Host "Press Ctrl+C to stop the application" -ForegroundColor Yellow

dotnet run
