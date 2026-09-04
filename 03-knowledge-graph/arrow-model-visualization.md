# Arrow Model Visualization

## Purpose

This document explains how the Banking Fraud AI database model is visualized using Arrow.

The Arrow diagram provides a visual representation of the Neo4j knowledge graph model before the data is created in the database.

## What the diagram represents

The diagram contains:

* Neo4j node labels
* Node properties
* Primary identifier properties
* Relationship types
* Relationship directions
* Connections between business entities

Each box represents a node label in Neo4j.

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

The properties shown inside each box represent the information stored on that node.

## Relationship representation

Each arrow represents a Neo4j relationship.

For example:

```text
Customer -[:OWNS]-> Account
```

This means that the `Customer` node has an outgoing `OWNS` relationship to the `Account` node.

The relationship direction shown in Arrow must match the direction used in Cypher.

Example:

```cypher
MATCH (customer:Customer {customerId: "C1001"})
MATCH (account:Account {accountId: "A2001"})
MERGE (customer)-[:OWNS]->(account);
```

## How to open the model

1. Open the Arrow application or the shared Arrow session.
2. Open the database model associated with this project.
3. Review the node labels and properties.
4. Review the relationship names and directions.
5. Compare the diagram with `02-ontology/ontology.md`.
6. Use the diagram as a reference while reviewing `04-cypher/database-setup.cypher`.

## Relationship consistency

The Arrow diagram, ontology, and Cypher setup file must use the same relationship names and directions.

For example:

```text
Customer -[:USES]-> Device
Customer -[:HAS_SESSION]-> LoginSession
Account -[:HAS_TRANSACTION]-> Transaction
FraudCase -[:HAS_ALERT]-> FraudAlert
FraudAlert -[:FOR_TRANSACTION]-> Transaction
FraudAlert -[:INVOLVES_DEVICE]-> Device
FraudAlert -[:INVOLVES_LOGIN_SESSION]-> LoginSession
```

If a relationship is changed in the model, the ontology and Cypher setup file must also be updated.

## Arrow model versus Neo4j database

The Arrow diagram is a logical model.

It does not automatically create the nodes or relationships in the Neo4j database.

The actual database is created by executing:

```text
04-cypher/database-setup.cypher
```

The overall process is:

```text
Business requirements
        |
        v
Ontology
        |
        v
Arrow model visualization
        |
        v
Cypher database setup
        |
        v
Neo4j database
```

## FraudAlert and FraudCase representation

The diagram includes both `FraudAlert` and `FraudCase`.

`FraudAlert` represents an individual suspicious event.

`FraudCase` represents an investigation that can contain one or more fraud alerts.

The relationship is:

```text
FraudCase -[:HAS_ALERT]-> FraudAlert
```

The Arrow diagram defines these entities and their relationship, but it does not decide when they are created.

In the application, these nodes may be created when:

* A shared-device rule is triggered.
* A suspicious login rule is triggered.
* A transaction fraud rule is triggered.
* An existing fraud alert is attached to an investigation.

The initial Cypher setup file creates sample `FraudAlert` and `FraudCase` nodes so that the model can be tested.

## Related files

* `01-project-overview/project-overview.md`
* `02-ontology/ontology.md`
* `03-knowledge-graph/knowledge-graph.md`
* `04-cypher/database-setup.cypher`
