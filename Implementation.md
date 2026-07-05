
Agentic RAG System in .NET 10 with Neon Postgres and Gemini
This document outlines the proposed architecture and implementation plan for building an Agentic RAG (Retrieval-Augmented Generation) system.

LLM Choice: Gemini
You asked if I would prefer Gemini. Yes, absolutely. Gemini 3.1 Pro is an excellent choice for an Agentic RAG system. It has exceptional reasoning capabilities (essential for the "Agentic" part, deciding when and how to search the knowledge base), a massive context window (ideal for processing multiple retrieved documents), and fast inference. We will integrate Gemini into the .NET ecosystem.

Architecture Overview
Framework: .NET 10 ASP.NET Core Web API
Database: Neon Postgres (Serverless Postgres)
We will use the pgvector extension for storing and querying embeddings.
Integration via Entity Framework Core (Npgsql.EntityFrameworkCore.PostgreSQL and pgvector.EntityFrameworkCore).
AI Orchestration: Microsoft Semantic Kernel (or Microsoft.Extensions.AI)
Semantic Kernel provides robust support for AI Agents, allowing the LLM to autonomously decide when to query the Postgres knowledge base.
LLM Integration: Gemini API for both Embeddings (to vectorize knowledge base entries) and Chat Completion (the Agent).
Open Questions
IMPORTANT

Please review and provide input on the following questions before we begin implementation:

AI Framework Preference: I propose using Microsoft Semantic Kernel as it has built-in primitives for Agents and RAG. Are you comfortable with this, or would you prefer a custom agent loop using the newer, lower-level Microsoft.Extensions.AI abstractions?
Neon Connection String: Do you already have a Neon Postgres database set up, or would you like me to provide instructions/scripts for setting up a local Postgres container with pgvector for development until you connect it to Neon?
Project Name: What would you like to name the .NET solution and project? (e.g., AgenticRagApi)
Proposed Implementation Steps
1. Project Initialization
Create a new .NET 10 Web API project.
Install necessary NuGet packages:
Microsoft.SemanticKernel
Microsoft.SemanticKernel.Connectors.Google (for Gemini)
Microsoft.EntityFrameworkCore.Design
Npgsql.EntityFrameworkCore.PostgreSQL
pgvector.EntityFrameworkCore
2. Database and Vector Setup
Define Entity Framework models for the Knowledge Base (e.g., DocumentChunk with text, metadata, and a Vector column).
Configure the DbContext to use the vector extension in Postgres.
Create EF Core migrations.
3. AI Services Configuration
Configure Semantic Kernel with Gemini for text generation and embeddings.
Implement an Embedding service that takes uploaded documents, chunks them, generates vectors using Gemini, and saves them to Neon Postgres.
4. Agentic RAG Implementation
Implement a Semantic Kernel Plugin / Tool that can query the Neon Postgres database using vector similarity search (cosine similarity).
Configure an Agent that is given a system prompt and access to the Postgres Search tool. The agent will autonomously decide when to use the tool based on user queries.
Expose REST API endpoints:
POST /api/knowledge: To ingest new documents into the Neon Postgres DB.
POST /api/chat: To interact with the Agentic RAG system.
Verification Plan
Automated/Manual Verification
I will run dotnet build to ensure the project compiles successfully.
I can create a docker-compose file for a local Postgres+pgvector instance for isolated testing if requested.
I will verify the EF Core migration script successfully creates the vector types.



Agentic RAG System Walkthrough
I've successfully built the Agentic RAG .NET 10 Web API (AgenticRagApi) incorporating Microsoft Semantic Kernel, Gemini, and EF Core for Neon Postgres.

Changes Made
Initialized .NET 10 Web API project AgenticRagApi.
Configured Entity Framework Core with the pgvector extension.
Defined the DocumentChunk model for vectorized storage.
Integrated Semantic Kernel utilizing Gemini 1.5 Pro for Agentic chat and text-embedding-004 for vector embeddings.
Implemented KnowledgeService to handle document ingestion and Cosine/L2 similarity search.
Created KnowledgeRetrievalPlugin which provides the Agent with a tool to seamlessly query the Postgres DB for company knowledge when answering user questions.
Built minimal API endpoints /api/knowledge and /api/chat.
Generated the initial EF Core migrations.
What was Tested
Built the .NET application and validated compilation.
Generated the InitialCreate database migration using the EF Core CLI dotnet-ef.
Validation Results
The project successfully compiles without errors.
EF Migrations script properly created the database schema mapping with pgvector dependencies.
Next Steps
NOTE

Set the correct Configuration secrets (DefaultConnection, Gemini:ApiKey). You can use appsettings.Development.json or dotnet user-secrets.
Run dotnet ef database update to push the initial schema into your Neon Database instance.
Run the project dotnet run to interact with your Agent!