using Microsoft.AspNetCore.Mvc;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Embeddings;
using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace EnterpriseRagApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SeedController : ControllerBase
{
    private readonly QdrantClient _qdrantClient;
    private readonly ITextEmbeddingGenerationService _embeddingService;

    public SeedController(QdrantClient qdrantClient, Kernel kernel)
    {
        _qdrantClient = qdrantClient;
        _embeddingService = kernel.GetRequiredService<ITextEmbeddingGenerationService>();
    }

    [HttpPost]
    public async Task<IActionResult> SeedDatabase()
    {
        string collectionName = "hr_manual_chunks";

        // 1. Check if collection exists, if not, create it!
        bool exists = await _qdrantClient.CollectionExistsAsync(collectionName);
        if (!exists)
        {
            await _qdrantClient.CreateCollectionAsync(
                collectionName, 
                new VectorParams { Size = 384, Distance = Distance.Cosine }
            );
        }

        // 2. Our sample HR manual text
        var chunks = new[]
        {
            "The company remote work policy allows employees to work from home up to 3 days a week. Core hours are 10 AM to 3 PM.",
            "Employees get 20 days of Paid Time Off (PTO) per year. PTO rolls over up to a maximum of 5 days.",
            "The maternity leave policy offers 16 weeks of fully paid leave for primary caregivers."
        };

        // 3. Convert text to Number Vectors and save to Qdrant
        var points = new List<PointStruct>();
        for (int i = 0; i < chunks.Length; i++)
        {
            var embedding = await _embeddingService.GenerateEmbeddingAsync(chunks[i]);
            
            var point = new PointStruct
            {
                Id = (ulong)(i + 1),
                Vectors = embedding.ToArray(),
                Payload = { ["text"] = chunks[i] }
            };
            points.Add(point);
        }

        await _qdrantClient.UpsertAsync(collectionName, points);

        return Ok("Database seeded successfully! The AI now knows the HR policies.");
    }
}