#pragma warning disable CS0618
using AgenticRagApi.Data;
using AgenticRagApi.Plugins;
using AgenticRagApi.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
//postgres DB connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Host=localhost;Database=postgres;Username=postgres;Password=postgres";
//postgres DB configuration
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString, o => o.UseVector()));
//add knowledge service to DI
builder.Services.AddScoped<KnowledgeService>();

var geminiApiKey = builder.Configuration["Gemini:ApiKey"] ?? "dummy-api-key";
//LLM Model
var geminiModelId = builder.Configuration["Gemini:ChatModelId"] ?? "gemini-1.5-pro";
//Embedding Model
var geminiEmbeddingModelId = builder.Configuration["Gemini:EmbeddingModelId"] ?? "text-embedding-004";
//Adding kernel to DI
builder.Services.AddKernel()
    .AddGoogleAIGeminiChatCompletion(geminiModelId, geminiApiKey)
    .AddGoogleAIEmbeddingGeneration(geminiEmbeddingModelId, geminiApiKey);
//Adding plugins(Skills) to the kernel
builder.Services.AddTransient<KnowledgeRetrievalPlugin>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();

app.MapPost("/api/knowledge", async (KnowledgeIngestRequest request, KnowledgeService knowledgeService) =>
{
    await knowledgeService.IngestDocumentAsync(request.Text, request.Metadata);
    return Results.Ok(new { Message = "Document ingested successfully" });
});

app.MapPost("/api/chat", async (ChatRequest request, Kernel kernel, KnowledgeRetrievalPlugin knowledgePlugin) =>
{
    kernel.Plugins.AddFromObject(knowledgePlugin);
    var chatService = kernel.GetRequiredService<IChatCompletionService>();
    var settings = new PromptExecutionSettings
    {
        FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
    };
    var history = new ChatHistory();
    history.AddSystemMessage("You are an intelligent AI assistant. Use the KnowledgeRetrievalPlugin to answer questions. If you don't know the answer, say you don't know.");
    history.AddUserMessage(request.Message);
    /*
    //Agentic RAG is a Decision Engine
    //In the Agentic RAG system we built (specifically using Semantic Kernel and the FunctionChoiceBehavior.Auto() setting), 
    //the workflow is dynamic:
    //You ask a question.
    //The LLM (Gemini) intercepts the question and thinks.
    //It looks at the tools it has available (our KnowledgeRetrievalPlugin).
    //It makes a decision: "Does this question require me to search the company knowledge base?"
    If you say "Hi!", the Agent just says "Hello!" back. No database queried.
    If you ask, "What is our company's refund policy?", the Agent actively decides to invoke the SearchKnowledgeBase tool.
    Why Agentic RAG is more powerful:
    Multi-hop Reasoning: If you ask a complex question, an Agent can search the database, read the results, realize it needs more information, and execute a second search query autonomously.
    Tool Orchestration: You could add more tools later (e.g., CheckInventoryPlugin or GetLiveWeatherPlugin). The Agent can autonomously decide to search the Postgres Knowledge Base for "shipping policies" and then query the live inventory system to give a perfectly synthesized answer.
    Self-Correction: If the database returns irrelevant results, a standard RAG pipeline will just hallucinate or say "I don't know." An Agentic RAG system can realize the results were bad, rewrite its own search query, and try the database again.
    By exposing the Postgres vector search as a Plugin/Tool rather than a hardcoded step, you've transformed the LLM from a simple text-summarizer 
    into an autonomous researcher.
    */
    var response = await chatService.GetChatMessageContentAsync(history, settings, kernel);
    //Agent loop: 
    //The chatService takes the conversation history.
    //It talks to the LLM (Gemini).
    //The LLM decides if it needs to use a tool to answer the user's question.
    //If it does, the chatService automatically reaches back into the kernel to run the KnowledgeRetrievalPlugin.
    //It then feeds the search results back to the LLM to get the final answer.
    //It repeats this process until the LLM decides it has enough information to formulate the final response.
    return Results.Ok(new { Response = response.Content });
});

app.MapPost("/api/seed", async (KnowledgeService knowledgeService) =>
{
    var fictionData = new[]
    {
        new KnowledgeIngestRequest("Galactic Beans allows refunds on stale coffee within 14 space-days. Proof of purchase via neural link is required.", "Refund Policy"),
        new KnowledgeIngestRequest("Founded in 2099 on Mars by Captain Java, Galactic Beans started as a small rover cart selling hot espresso to terraformers.", "Company History"),
        new KnowledgeIngestRequest("The secret menu includes the 'Nebula Frappuccino', which contains actual stardust and triple espresso. Do not serve to unaugmented humans.", "Secret Menu"),
        new KnowledgeIngestRequest("Employees get unlimited free dark matter energy drinks during their shifts. Health insurance covers teleportation sickness.", "Employee Benefits")
    };

    foreach (var item in fictionData)
    {
        await knowledgeService.IngestDocumentAsync(item.Text, item.Metadata);
    }

    return Results.Ok(new { Message = "Fictional data seeded successfully!" });
});

app.Run();

public record KnowledgeIngestRequest(string Text, string Metadata);
public record ChatRequest(string Message);
