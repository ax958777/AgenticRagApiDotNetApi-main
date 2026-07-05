#pragma warning disable CS0618
using AgenticRagApi.Data;
using AgenticRagApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.SemanticKernel.Embeddings;
using Pgvector;
using Pgvector.EntityFrameworkCore;

namespace AgenticRagApi.Services;

public class KnowledgeService
{
    private readonly AppDbContext _dbContext;
    private readonly ITextEmbeddingGenerationService _embeddingService;

    public KnowledgeService(AppDbContext dbContext, ITextEmbeddingGenerationService embeddingService)
    {
        _dbContext = dbContext;
        _embeddingService = embeddingService;
    }

    //Add knowledge Ingestion method :Add knowledge ingestion method
    //Embedding: Converting text chunks into vectors so Postgres can understand them mathematically
    //Chunking: Splitting large documents into smaller, manageable pieces
    public async Task IngestDocumentAsync(string text, string metadata)
    {
        // Generate embedding
        var embeddingResult = await _embeddingService.GenerateEmbeddingAsync(text);
        
        // Convert to Pgvector Vector
        var vector = new Vector(embeddingResult.ToArray());

        var chunk = new DocumentChunk
        {
            Text = text,
            Metadata = metadata,
            Embedding = vector
        };

        _dbContext.DocumentChunks.Add(chunk);
        await _dbContext.SaveChangesAsync();
    }

    //Add Search method: Search method: Query the DB to find the most similar chunks
    //Semantic Search: Using vector similarity to find relevant information
    //OrderBy: Orders the results by the distance between the query vector and the document chunk vector
    //Embedding!.L2Distance: Calculate the distance between two vectors
    //Embedding!.CosineDistance: Calculate the cosine similarity between two vectors

    public async Task<List<DocumentChunk>> SearchAsync(string query, int maxResults = 3)
    {
        var queryEmbeddingResult = await _embeddingService.GenerateEmbeddingAsync(query);
        var queryVector = new Vector(queryEmbeddingResult.ToArray());

        var results = await _dbContext.DocumentChunks
            .Where(c => c.Embedding != null)
            .OrderBy(c => c.Embedding!.L2Distance(queryVector))
            .Take(maxResults)
            .ToListAsync();

        return results;
    }
}
