using Microsoft.EntityFrameworkCore;
using RagOnDotnet.Api.Data;
using RagOnDotnet.Api.Services;
using Microsoft.SemanticKernel;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add Entity Framework
builder.Services.AddDbContext<RagDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"), 
        npgsqlOptions => npgsqlOptions.UseVector()));

// Add Semantic Kernel
builder.Services.AddScoped<Kernel>(provider =>
{
    var kernel = Kernel.CreateBuilder()
        .AddOpenAIChatCompletion(
            modelId: builder.Configuration["OpenAI:ModelId"] ?? "gpt-3.5-turbo",
            apiKey: builder.Configuration["OpenAI:ApiKey"] ?? throw new InvalidOperationException("OpenAI API key not configured"));
    
#pragma warning disable SKEXP0011 // Type is for evaluation purposes only and is subject to change or removal in future updates.
    kernel = kernel.AddOpenAITextEmbeddingGeneration(
        modelId: builder.Configuration["OpenAI:EmbeddingModelId"] ?? "text-embedding-ada-002",
        apiKey: builder.Configuration["OpenAI:ApiKey"] ?? throw new InvalidOperationException("OpenAI API key not configured"));
#pragma warning restore SKEXP0011 // Type is for evaluation purposes only and is subject to change or removal in future updates.
    
    return kernel.Build();
});

// Add custom services
builder.Services.AddScoped<IEmbeddingService, EmbeddingService>();
builder.Services.AddScoped<IVectorSearchService, VectorSearchService>();
builder.Services.AddScoped<IRagService, RagService>();
builder.Services.AddScoped<IDocumentService, DocumentService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Ensure database is created and configure vector columns
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<RagDbContext>();
    context.Database.EnsureCreated();
    
    // Convert embedding column to vector type and create index
    try
    {
        context.Database.ExecuteSqlRaw("SELECT convert_embedding_to_vector();");
    }
    catch (Exception ex)
    {
        // Log the error but don't fail the application startup
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogWarning("Failed to convert embedding column to vector type: {Error}", ex.Message);
    }
}

app.Run();
