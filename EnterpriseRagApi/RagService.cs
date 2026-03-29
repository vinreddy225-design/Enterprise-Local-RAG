using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Embeddings;
using Microsoft.SemanticKernel.ChatCompletion;
using Qdrant.Client;

public class RagService
{
    private readonly Kernel _kernel;
    private readonly QdrantClient _qdrantClient;
    private readonly ITextEmbeddingGenerationService _embeddingService;
    private readonly IChatCompletionService _chatService;

    public RagService(Kernel kernel, QdrantClient qdrantClient)
    {
        _kernel = kernel;
        _qdrantClient = qdrantClient;
        _embeddingService = kernel.GetRequiredService<ITextEmbeddingGenerationService>();
        _chatService = kernel.GetRequiredService<IChatCompletionService>();
    }

    public async Task<string> AskQuestionAsync(string userQuestion)
    {
        // 1. Convert user question to vector embedding using local all-minilm
        var queryEmbedding = await _embeddingService.GenerateEmbeddingAsync(userQuestion);

        // 2. Search Qdrant Vector DB for the top 3 most relevant chunks
        // (Note: If your Qdrant is empty right now, this will just return nothing, which is fine for testing!)
        var searchResults = await _qdrantClient.SearchAsync(
            collectionName: "hr_manual_chunks",
            vector: queryEmbedding.ToArray(),
            limit: 3
        );

        // 3. Extract the text from the vector DB results
        var contextText = searchResults.Count > 0 
            ? string.Join("\n\n", searchResults.Select(r => r.Payload["text"].StringValue))
            : "No context found in the database.";

        // 4. Build the prompt for Local Phi-3
        var chatHistory = new ChatHistory("You are a helpful enterprise HR assistant. Answer the user's question using ONLY the provided context. If the answer is not in the context, say 'I don't know'.");
        
        chatHistory.AddUserMessage($@"
            Context from HR Manual:
            {contextText}

            User Question: {userQuestion}
        ");

        // 5. Get the answer from the local LLM
        var response = await _chatService.GetChatMessageContentAsync(chatHistory, kernel: _kernel);
        
        return response.Content ?? "Sorry, I couldn't generate a response.";
    }
}