using Pgvector;
using System.ComponentModel.DataAnnotations;

namespace AgenticRagApi.Models;

public class DocumentChunk
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public string Text { get; set; } = string.Empty;
    
    public string Metadata { get; set; } = string.Empty;
    
    // We assume 768 dimensions for Gemini Embeddings by default, but it can be specified if needed.
    public Vector? Embedding { get; set; }
}
