# Banking Fraud AI

A learning project that combines **Neo4j knowledge graphs, C#, and local large language models** to investigate suspicious banking activity.

The project starts with a structured banking domain model and gradually evolves into a natural-language fraud investigation assistant.

## 1. Project overview

Banks need to investigate suspicious transactions, shared devices, login sessions, beneficiaries, and customer relationships.

Traditional relational queries can answer many questions, but fraud investigations often require traversing several connected entities.

For example:

> Which customers are connected to a fraud case through a suspicious transaction or a shared device?

A knowledge graph represents these connections explicitly and allows the application to investigate relationships across multiple hops.

## 2. Project objective

The objective is to build an application that can:

1. Represent banking entities in Neo4j.
2. Store relationships between customers, accounts, transactions, devices, and fraud alerts.
3. Execute Cypher queries for fraud investigation.
4. Accept questions in natural language.
5. Use a local LLM to generate read-only Cypher.
6. Validate the generated Cypher.
7. Execute the query against Neo4j.
8. Return the investigation results.
9. Extend the solution later with embeddings, RAG, GraphRAG, and AI agents.

## 3. Current scope

The current implementation focuses on:

* Business requirements
* Ontology design
* Knowledge graph modelling
* Arrow database model visualization
* Neo4j database creation
* Cypher queries
* C# and Neo4j integration
* Local Ollama integration
* Natural-language-to-Cypher generation

The following are future phases:

* Text embeddings
* Vector indexes
* Semantic search
* RAG
* GraphRAG
* LLM answer generation
* AI agents
* Production authentication and authorization
* Cloud deployment

## 4. Business scenario

The sample banking domain contains:

* Customers
* Addresses
* KYC records
* Bank accounts
* Transactions
* Beneficiaries
* Devices
* Login sessions
* Fraud alerts
* Fraud cases
* Regulations
* Regulatory documents

The graph helps investigators discover relationships such as:

* A customer owns several accounts.
* An account has several transactions.
* A transaction is sent to a beneficiary.
* A beneficiary points to another account.
* Multiple customers use the same device.
* A device is associated with login sessions.
* A fraud alert is associated with a transaction, device, or login session.
* A fraud case contains fraud alerts.

## 5. High-level architecture

```text
User
  |
  | Natural-language question
  v
C# Application
  |
  +--> CypherGenerationService
  |        |
  |        v
  |      Ollama
  |      Local LLM
  |
  +--> CypherExecutionService
           |
           v
      Read-only validation
           |
           v
      Neo4jService
           |
           v
      Neo4j Database
```

The LLM generates Cypher but does not directly connect to Neo4j.

The LLM does not receive Neo4j credentials.

The C# application controls database access.

## 6. Application flow

```text
User asks a question
        |
        v
C# sends the question and graph schema to Ollama
        |
        v
Ollama generates Cypher
        |
        v
C# validates that the query is read-only
        |
        v
C# executes the query through Neo4j.Driver
        |
        v
Neo4j returns records
        |
        v
C# displays the results
```

## 7. Technology stack

| Technology    | Purpose                                  |
| ------------- | ---------------------------------------- |
| C#            | Application development                  |
| .NET 10       | Application runtime                      |
| Neo4j         | Knowledge graph database                 |
| Neo4j.Driver  | C# database connectivity                 |
| Neo4j Desktop | Local Neo4j development                  |
| Arrows        | Graph model design and visualization     |
| Ollama        | Local LLM server                         |
| LLaMA model   | Natural-language-to-Cypher generation    |
| Cypher        | Neo4j query language                     |
| GitHub        | Source-code and documentation repository |

## 8. Database model visualization using Arrows

The project uses **Arrows** to visualize the logical Neo4j database model before creating the database.

The Arrows diagram shows:

* Node labels
* Node properties
* Primary identifier properties
* Relationship types
* Relationship directions
* Connections between business entities

Each box in the diagram represents a Neo4j node label.

For example:

```text
Customer
Account
Transaction
FraudAlert
FraudCase
Device
LoginSession
```

The properties inside each box represent the information stored on that node.

### Why Arrows is used

Arrows helps us understand the graph model visually before writing or executing Cypher.

The modelling process is:

```text
Business requirements
        |
        v
Ontology
        |
        v
Arrows graph model
        |
        v
Cypher database setup
        |
        v
Neo4j database
```

The Arrows diagram is a **logical design reference**. It does not replace the executable database setup script.

The actual nodes and relationships are created by executing:

```text
04-cypher/database-setup.cypher
```

### How to use Arrows

1. Open the Arrows application or the shared Arrows session.
2. Open the model associated with this project.
3. Review the node labels and their properties.
4. Review the relationship names and directions.
5. Compare the model with `02-ontology/ontology.md`.
6. Compare the model with `03-knowledge-graph/knowledge-graph.md`.
7. Use the diagram as a reference while reviewing `04-cypher/database-setup.cypher`.

### Relationship direction

The relationship direction in Arrows must match the direction used in Cypher.

For example, the model contains:

```text
Customer -[:OWNS]-> Account
```

The corresponding Cypher is:

```cypher
MATCH (customer:Customer {customerId: "C1001"})
MATCH (account:Account {accountId: "A2001"})
MERGE (customer)-[:OWNS]->(account);
```

Another example is:

```text
FraudCase -[:HAS_ALERT]-> FraudAlert
```

The corresponding Cypher is:

```cypher
MATCH (fraudCase:FraudCase {caseId: "FC8001"})
MATCH (fraudAlert:FraudAlert {alertId: "F7001"})
MERGE (fraudCase)-[:HAS_ALERT]->(fraudAlert);
```

### Model consistency

The following files must remain consistent:

```text
02-ontology/ontology.md
        |
        v
03-knowledge-graph/knowledge-graph.md
        |
        v
Arrows model
        |
        v
04-cypher/database-setup.cypher
```

If a node label, property, or relationship is changed in the model, the ontology and Cypher setup file must also be updated.

### Arrows model versus Neo4j database

The Arrows model is not the live Neo4j database.

It is used to design and communicate the graph structure.

The Cypher setup file is responsible for creating the actual database objects:

* Constraints
* Nodes
* Relationships
* Sample fraud alerts
* Sample fraud cases

The project does not depend on Arrows at runtime.

The C# application communicates with Neo4j through `Neo4j.Driver`, not through Arrows.

## 9. FraudAlert and FraudCase lifecycle

The ontology defines what `FraudAlert` and `FraudCase` represent. It does not decide when those nodes are created.

In the real application, these nodes will be created by application logic or fraud-detection rules.

### Shared-device rule

When a login event occurs, the application can check whether the same device is used by multiple customers.

```text
Login event
    |
    v
Shared-device rule
    |
    v
Rule is triggered
    |
    v
Create FraudAlert
    |
    v
Create or find FraudCase
    |
    v
Connect FraudCase to FraudAlert
    |
    v
Connect FraudAlert to Device
```

### Transaction rule

When a transaction is received, the application can evaluate fraud rules.

```text
Transaction event
    |
    v
Fraud-rule evaluation
    |
    v
Rule is triggered
    |
    v
Create FraudAlert
    |
    v
Create or find FraudCase
    |
    v
Connect FraudAlert to Transaction
```

A fraud case may contain multiple fraud alerts:

```text
FraudCase
    |
    +-- HAS_ALERT --> FraudAlert 1
    |
    +-- HAS_ALERT --> FraudAlert 2
    |
    +-- HAS_ALERT --> FraudAlert 3
```

The initial Cypher setup file creates sample `FraudAlert` and `FraudCase` nodes so that the graph can be tested.

## 10. Technology and operating-system support

Ollama provides installations for:

* macOS
* Windows
* Linux

The user should install the version appropriate for their operating system.

The C# application does not need a separate Windows-specific or macOS-specific LLM integration. It communicates with Ollama through its local API.

### macOS

```bash
ollama pull llama3.2
ollama run llama3.2
```

### Windows

Install Ollama for Windows, then run:

```powershell
ollama pull llama3.2
ollama run llama3.2
```

### Linux

Install Ollama for Linux, then run:

```bash
ollama pull llama3.2
ollama run llama3.2
```

The exact installation procedure should be followed from the official Ollama documentation for the selected operating system.

## 11. Local configuration

The application uses environment variables rather than hard-coded credentials.

```text
NEO4J_URI=bolt://127.0.0.1:7687
NEO4J_USERNAME=neo4j
NEO4J_PASSWORD=<local-password>
OLLAMA_LLM_MODEL=llama3.2
```

The Ollama API is expected to be available locally.

The Neo4j connection details may differ if the user runs Neo4j on another machine or uses a cloud deployment.

## 12. Repository structure

```text
banking-knowledge-graph-ai/
│
├── README.md
├── Program.cs
├── BankingFraudAI.csproj
│
├── Services/
│   ├── Neo4jService.cs
│   ├── CypherGenerationService.cs
│   └── CypherExecutionService.cs
│
├── 01-project-overview/
│   └── project-overview.md
│
├── 02-ontology/
│   └── ontology.md
│
├── 03-knowledge-graph/
│   ├── knowledge-graph.md
│   └── arrow-model-visualization.md
│
├── 04-cypher/
│   └── database-setup.cypher
│
└── 05-data-model/
    └── data-model.json
```

## 13. Project phases

### Phase 1: Business requirements

Define the banking fraud investigation problem.

### Phase 2: Ontology

Identify entities, properties, and relationships from the business requirements.

### Phase 3: Knowledge graph

Convert the ontology into Neo4j nodes and relationships.

### Phase 4: Arrow model visualization

Create a visual representation of the graph model using Arrows.

Validate node labels, properties, relationship names, and relationship directions.

### Phase 5: Database setup

Create constraints, indexes, nodes, relationships, and validation queries.

### Phase 6: C# integration

Connect the application to Neo4j using `Neo4j.Driver`.

### Phase 7: Local LLM integration

Use Ollama to generate Cypher from natural-language questions.

### Phase 8: RAG and GraphRAG

Add document content, embeddings, vector search, and graph-based retrieval.

### Phase 9: AI agents

Introduce controlled agents that can plan investigations and execute approved tools.

## 14. Security principles

The current local implementation is for learning and development.

Important principles:

* Never send database credentials to the LLM.
* Do not allow the LLM to connect directly to Neo4j.
* Validate generated Cypher before execution.
* Use read-only database permissions for investigation queries.
* Do not execute arbitrary write queries generated by an LLM.
* Keep secrets outside source control.
* Use stronger authentication and authorization before production deployment.

## 15. Future production architecture

```text
User
  |
  v
Authenticated API
  |
  v
Application authorization
  |
  v
Cypher generation and validation
  |
  v
Read-only Neo4j identity
  |
  v
Neo4j
```

A production deployment may use:

* OAuth/OIDC or JWT for user authentication
* Managed Identity where supported
* Key Vault or another secret-management service
* Least-privilege database roles
* Query allowlists or a proper Cypher parser
* Logging and monitoring
* Query timeouts and result limits

## 16. Related documentation

* `01-project-overview/project-overview.md` — complete project explanation
* `02-ontology/ontology.md` — business requirements converted into an ontology
* `03-knowledge-graph/knowledge-graph.md` — ontology represented as a Neo4j graph
* `03-knowledge-graph/arrow-model-visualization.md` — how to use the Arrows model
* `04-cypher/database-setup.cypher` — database creation and sample data
* `05-data-model/data-model.json` — machine-readable graph model

## 17. Current status

The project currently begins with structured graph data.

The Arrows model is used to visualize and validate the logical graph design.

The Cypher setup file creates the actual Neo4j constraints, nodes, and relationships.

Embeddings, vector search, RAG, GraphRAG, and agents are intentionally kept outside the initial implementation so that the graph model and database behaviour can be understood first.
