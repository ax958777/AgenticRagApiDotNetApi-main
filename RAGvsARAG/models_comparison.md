# AI Models Comparison: Chat vs. Embeddings

Welcome to this interactive presentation! Swipe or click through the slides below to explore the differences between Chat and Embedding models, and compare the most popular options available today.

````carousel
# 🤖 Chat Models vs 🧩 Embedding Models
What's the difference?

| Feature | Chat Models (LLMs) | Embedding Models |
| :--- | :--- | :--- |
| **Purpose** | Generate human-like text, reason, answer questions | Convert text into numerical vectors (arrays of numbers) |
| **Input** | Prompts, conversation history | Raw text, documents, images |
| **Output** | Text, Code, Structured Data (JSON) | High-dimensional Vector (e.g., `[0.12, -0.05, 0.88...]`) |
| **Primary Use Case** | Chatbots, summarization, analysis | Search, RAG, clustering, similarity matching |
| **Example** | *Gemini 1.5 Pro, GPT-4o* | *text-embedding-004, text-embedding-3-large* |

<!-- slide -->
# 🧠 Popular Chat Models

> [!TIP]
> Chat models are the "brains" of your application. They read the context and formulate a response.

### The Heavyweights
*   **Google Gemini 1.5 Pro**: Features a massive 1M-2M token context window, excellent reasoning, and multimodal capabilities natively.
*   **OpenAI GPT-4o**: Highly capable, fast, and excellent at tool-calling and reasoning.
*   **Anthropic Claude 3.5 Sonnet**: Extremely fast and currently considered state-of-the-art for coding and complex reasoning tasks.
*   **Meta Llama 3 (Open Source)**: Leading open-weights model, excellent for self-hosting and fine-tuning.

<!-- slide -->
# 📊 Chat Models Comparison

| Model | Provider | Context Window | Best For | Open Source? |
| :--- | :--- | :--- | :--- | :--- |
| **Gemini 1.5 Pro** | Google | 1M - 2M tokens | Massive document analysis, multimodal | ❌ No |
| **GPT-4o** | OpenAI | 128k tokens | General reasoning, everyday assistant | ❌ No |
| **Claude 3.5 Sonnet** | Anthropic | 200k tokens | Coding, complex logic, writing | ❌ No |
| **Llama 3 (70B)** | Meta | 8k tokens | Cost-efficiency, self-hosting | ✅ Yes |

<!-- slide -->
# 🧩 Popular Embedding Models

> [!NOTE]
> Embedding models are the "librarians" of your application. They organize information so your vector database can find it quickly via semantic search.

### Top Choices
*   **Google `text-embedding-004`**: High performance, lower dimensionality options, great balance of cost and retrieval accuracy.
*   **OpenAI `text-embedding-3-large`**: Very high performance on MTEB benchmarks, supports dimension truncation.
*   **Voyage AI (`voyage-large-2-instruct`)**: Specialized embedding startup, currently topping many retrieval benchmarks.
*   **BGE-M3 (BAAI)**: Open source, multi-lingual, multi-granularity. Fantastic for local deployments.

<!-- slide -->
# 📈 Embedding Models Comparison

| Model | Provider | Dimensions | Max Tokens | MTEB Score (approx) |
| :--- | :--- | :--- | :--- | :--- |
| **text-embedding-004** | Google | 768 | 2,048 | Excellent |
| **text-embedding-3-large** | OpenAI | Up to 3072 | 8,191 | Excellent |
| **Voyage-large-2** | Voyage AI | 1024 | 16,000 | State-of-the-art |
| **BGE-M3** | BAAI | 1024 | 8,192 | Great (Open Source) |

<!-- slide -->
# 🏗️ How They Work Together (RAG)

In an Agentic RAG system (like the one you are building), both models play critical roles:

```mermaid
graph TD
    User([User Question]) -->|1. Question| E[Embedding Model]
    E -->|2. Vector| DB[(Vector DB<br>Postgres)]
    DB -->|3. Similar Docs| Context[Relevant Context]
    User -->|4. Question| C[Chat Model]
    Context -->|4. Context| C
    C -->|5. Final Answer| Answer([Final Answer])
    
    style E fill:#d4edda,stroke:#28a745,stroke-width:2px
    style C fill:#cce5ff,stroke:#007bff,stroke-width:2px
```

1. The **Embedding Model** translates the question into a vector to find matching documents.
2. The **Chat Model** reads the matching documents and writes a human-friendly response.
````
