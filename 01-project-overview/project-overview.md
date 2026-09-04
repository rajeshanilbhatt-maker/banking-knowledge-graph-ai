# Banking Fraud AI — Project Overview

## 1. Introduction

Banking Fraud AI is a learning project that demonstrates how a banking fraud investigation system can be built using a knowledge graph and a local large language model.

The project uses Neo4j to represent connected banking entities and C# to control database access and application logic.

Ollama is used as the local LLM server. The LLM generates Cypher queries based on the graph schema and the user's question.

## 2. Business problem

Fraud investigations often require connecting information from multiple areas:

* Customer information
* Account ownership
* Transactions
* Beneficiaries
* Devices
* Login sessions
* Fraud alerts
* Fraud cases

A suspicious transaction may be connected to a device used by several customers. Those customers may own different accounts and may have different transaction histories.

The investigation therefore requires relationship traversal rather than only looking at one record.

## 3. Project objective

The project aims to build a fraud investigation assistant that can:

* Store banking entities in Neo4j.
* Represent relationships between entities.
* Identify connected customers and accounts.
* Investigate suspicious transactions.
* Investigate shared devices and login sessions.
* Generate read-only Cypher from natural-language questions.
* Execute approved queries through a C# application.
* Display the results to the user.

## 4. Business scenario

The application contains a sample banking domain.

A customer can own accounts, have an address, complete KYC verification, use devices, create login sessions, and have beneficiaries.

An account can contain transactions.

A transaction can be sent to a beneficiary.

A beneficiary can point to another account.

A fraud case contains fraud alerts.

A fraud alert can be associated with a transaction, device, or login session.

## 5. High-level architecture

```text
                    +------------------+
                    |       User       |
                    +---------+--------+
                              |
                              v
                    +------------------+
                    |   C# Application |
                    +----+--------+----+
                         |        |
              Question  |        | Execute Cypher
                         v        v
                +------------+  +------------------+
                |   Ollama   |  | Cypher Validation |
                | Local LLM  |  +--------+---------+
                +------------+           |
                                         v
                                +------------------+
                                |   Neo4jService   |
                                +--------+---------+
                                         |
                                         v
                                +------------------+
                                | Neo4j Database   |
                                +------------------+
```

## 6. Application responsibilities

### C# application

The C# application is responsible for:

* Reading configuration.
* Connecting to Neo4j.
* Sending prompts to Ollama.
* Receiving generated Cypher.
* Validating the query.
* Executing the query.
* Displaying results.
* Handling errors.

### Ollama

Ollama is responsible for:

* Running the local LLM.
* Receiving the user question and graph schema.
* Generating a Cypher query.

Ollama does not directly access Neo4j.

### Neo4j

Neo4j is responsible for:

* Storing graph data.
* Enforcing constraints.
* Maintaining relationships.
* Executing Cypher.
* Returning query results.

## 7. Technology stack

```text
Operating system:
macOS, Windows, or Linux

Application:
C# and .NET 10

Database:
Neo4j

Database driver:
Neo4j.Driver

Local database tooling:
Neo4j Desktop

Local LLM server:
Ollama

LLM model:
LLaMA 3.2

Query language:
Cypher

Source control:
GitHub
```

## 8. Cross-platform design

The project is designed so that the application code is not tied to macOS.

Ollama supports macOS, Windows, and Linux. Users install Ollama according to their operating system, but the application communicates with the same local Ollama API concept.

The following parts may differ by operating system:

* Installation method
* Terminal or shell syntax
* Environment-variable configuration
* Location of local application files
* Hardware acceleration behaviour

The following parts remain conceptually the same:

* Pulling the model
* Running the model
* Calling the Ollama API
* Sending the generated Cypher to the C# application

## 9. Development flow

```text
Business requirements
        |
        v
Ontology
        |
        v
Knowledge graph model
        |
        v
JSON data model
        |
        v
Cypher database setup
        |
        v
Neo4j database
        |
        v
C# application
        |
        v
Ollama integration
        |
        v
Natural-language fraud investigation
```

## 10. Current implementation boundary

The initial implementation does not include:

* Embeddings
* Vector indexes
* Document retrieval
* RAG
* GraphRAG
* Autonomous agents
* Production authentication
* Cloud deployment

These will be added only after the structured graph and Cypher execution are working correctly.

## 11. Future enhancements

### Embeddings

Convert text into numerical vectors for semantic similarity.

### Vector search

Find semantically similar documents or entities.

### RAG

Retrieve relevant information before asking the LLM to generate an answer.

### GraphRAG

Combine graph traversal with retrieved text and LLM reasoning.

### AI agents

Allow an agent to plan a controlled investigation using approved tools.

## 12. Security considerations

The LLM should never receive:

* Neo4j passwords
* Connection secrets
* Cloud credentials
* Unrestricted database access

The application should validate generated Cypher and execute it using a restricted database identity.

## 13. Expected result

At the end of the initial phase, a user should be able to ask a question such as:

> Find customers connected to fraud case FC8001.

The application should:

1. Generate a Cypher query.
2. Validate the query.
3. Execute it in Neo4j.
4. Return the connected customers.

## 14. Fraud alert and fraud case lifecycle

The ontology defines the structure of `FraudAlert` and `FraudCase`, but it does not decide when those nodes are created.

Fraud alerts and fraud cases are created by application logic, fraud-detection rules, or event-processing workflows.

### Shared-device detection

When a login event occurs, the application can evaluate whether the device is already associated with another customer.

Example:

```text
Customer C1001 uses Device D7001
Customer C1002 uses Device D7001
```

If the shared-device rule is triggered:

```text
Login event
    |
    v
Shared-device rule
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
    |
    v
Optionally connect FraudAlert to LoginSession
```

The resulting graph may contain:

```text
FraudCase FC8001
    |
    | HAS_ALERT
    v
FraudAlert F7001
    |
    +-- INVOLVES_DEVICE --> Device D7001
    |
    +-- INVOLVES_LOGIN_SESSION --> LoginSession S9001
```

### Transaction-rule detection

When a transaction is received, the application can evaluate fraud rules.

Examples of future rules may include:

* A transaction exceeds a configured threshold.
* A transaction is sent to a suspicious beneficiary.
* A transaction is connected to a previously flagged account.
* A transaction occurs through a suspicious device.
* A transaction matches an unusual behavioural pattern.

When a rule is triggered:

```text
Transaction event
    |
    v
Fraud rule evaluation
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

The resulting graph may contain:

```text
FraudCase FC8001
    |
    | HAS_ALERT
    v
FraudAlert F7002
    |
    | FOR_TRANSACTION
    v
Transaction T3001
```

### Who creates these nodes?

The nodes are not created by the ontology document.

They are created by one of the following application components:

* Transaction-processing service
* Login-event processing service
* Fraud-rule engine
* Event-driven worker
* Fraud investigation API
* Scheduled fraud-detection process

The current learning project uses manually inserted seed data so that the graph can be tested before the event-processing workflow is implemented.

### Seed data versus runtime data

The database setup file creates sample fraud alerts and fraud cases for demonstration.

In a future implementation:

* The database setup file creates constraints and base sample data.
* The application creates real transactions and login sessions.
* Fraud rules evaluate those events.
* The application creates fraud alerts when rules are triggered.
* The application creates a new fraud case or attaches the alert to an existing case.
