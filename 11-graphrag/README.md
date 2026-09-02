# GraphRAG

This module combines:

1. Vector similarity search
2. Neo4j graph traversal
3. Structured fraud investigation evidence

## Flow

```text
User Question
      |
      v
Embedding Service
      |
      v
Ollama
      |
      | nomic-embed-text
      v
Question Embedding
      |
      v
Neo4j Vector Index
      |
      v
FraudDocument
      |
      | caseId
      v
FraudCase
      |
      | HAS_ALERT
      v
FraudAlert
      |
      | INVOLVES_DEVICE
      v
Device
      |
      | USED BY
      v
Customers
      |
      v
Structured Graph Evidence