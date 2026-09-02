# Banking Knowledge Graph AI

An enterprise-style banking fraud investigation prototype using:

- C# / .NET 10
- Neo4j
- Neo4j Knowledge Graph
- Neo4j Vector Search
- GraphRAG
- Ollama
- LLaMA
- nomic-embed-text

The project demonstrates how graph data, vector search and generative
AI can be combined to support fraud investigation.

---

# Architecture

```text
                    User
                     |
                     | Investigation question
                     v
              +--------------+
              |  Program.cs  |
              +------+-------+
                     |
                     v
             +---------------+
             | GraphRagService|
             +-------+-------+
                     |
             +-------+-------+
             |               |
             v               v
       EmbeddingService   Neo4j Graph
             |
             v
          Ollama
             |
             v
    nomic-embed-text
             |
             v
      Question Embedding
             |
             v
      Neo4j Vector Index
             |
             v
       FraudDocument
             |
             v
         FraudCase
             |
             v
        FraudAlert
             |
             v
           Device
             |
             v
         Customers