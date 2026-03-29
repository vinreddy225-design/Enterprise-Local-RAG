using Microsoft.SemanticKernel;
using Qdrant.Client;

var builder = WebApplication.CreateBuilder(args);

// 1. Configure Semantic Kernel to use Local Ollama
#pragma warning disable SKEXP0070 // Suppress experimental warning for Ollama
var kernelBuilder = builder.Services.AddKernel();

kernelBuilder.AddOllamaChatCompletion(
    modelId: "phi3",
    endpoint: new Uri("http://localhost:11434")
);

kernelBuilder.AddOllamaTextEmbeddingGeneration(
    modelId: "all-minilm",
    endpoint: new Uri("http://localhost:11434")
);
#pragma warning restore SKEXP0070

// 2. Configure Local Qdrant Vector DB
builder.Services.AddSingleton(sp => new QdrantClient("localhost", 6334));

// 3. Standard API Setup
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy => policy.WithOrigins("http://localhost:5173") // Vite default port
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<RagService>();
var app = builder.Build();

app.UseCors("AllowFrontend");
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

app.Run();