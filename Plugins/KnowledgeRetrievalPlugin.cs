using AgenticRagApi.Services;
using Microsoft.SemanticKernel;
using System.ComponentModel;

namespace AgenticRagApi.Plugins;

public class KnowledgeRetrievalPlugin
{
    private readonly KnowledgeService _knowledgeService;

    public KnowledgeRetrievalPlugin(KnowledgeService knowledgeService)
    {
        _knowledgeService = knowledgeService;
    }

    [KernelFunction("SearchKnowledgeBase")]
    [Description("Searches the company knowledge base for information. Use this whenever the user asks questions about the company or requires data you do not know.")]
    public async Task<string> SearchKnowledgeBaseAsync(
        [Description("The search query")] string query)
    {
        var results = await _knowledgeService.SearchAsync(query);
        
        if (results.Count == 0)
        {
            return "No relevant information found in the knowledge base.";
        }

        var resultStrings = results.Select(r => $"Source: {r.Metadata}\nContent: {r.Text}");
        return string.Join("\n\n---\n\n", resultStrings);
    }
}
