# Banking Fraud AI — Knowledge Graph

## 1. Purpose

This document explains how the Banking Fraud AI ontology is represented as a Neo4j knowledge graph.

The ontology defines the concepts and relationships.

The knowledge graph stores actual data using:

* Nodes
* Labels
* Properties
* Relationships
* Relationship directions

## 2. What is a knowledge graph?

A knowledge graph represents entities and the relationships between them.

In Neo4j:

* A node represents an entity.
* A label identifies the type of entity.
* A property stores information about the entity.
* A relationship connects two nodes.
* A relationship type describes the meaning of the connection.

Example:

```text
(Customer {customerId: "C1001"})
    -[:OWNS]->
(Account {accountId: "A2001"})
```

## 3. Why use a knowledge graph?

Fraud investigations often require multiple relationship traversals.

For example:

```text
FraudCase
  → FraudAlert
  → Transaction
  → Account
  → Customer
```

A graph makes these connections explicit and allows investigators to explore related entities.

## 4. Ontology versus knowledge graph

### Ontology

Defines the model:

```text
Customer -[:OWNS]-> Account
```

### Knowledge graph

Contains actual instances:

```text
(:Customer {customerId: "C1001"})
    -[:OWNS]->
(:Account {accountId: "A2001"})
```

## 5. Node labels

The graph contains the following node labels:

```text
Customer
Address
KYC
Account
Transaction
Beneficiary
Device
LoginSession
FraudAlert
FraudCase
Regulation
RegulatoryDocument
```

## 6. Node properties

| Node label           | Properties           |
| -------------------- | -------------------- |
| `Customer`           | `customerId`, `name` |
| `Address`            | `addressId`          |
| `KYC`                | `verificationStatus` |
| `Account`            | `accountId`          |
| `Transaction`        | `transactionId`      |
| `Beneficiary`        | `beneficiaryId`      |
| `Device`             | `deviceId`           |
| `LoginSession`       | `sessionId`          |
| `FraudAlert`         | `alertId`            |
| `FraudCase`          | `caseId`             |
| `Regulation`         | `regulationId`       |
| `RegulatoryDocument` | `documentId`         |

## 7. Relationship model

```text
Customer -[:OWNS]-> Account

Customer -[:HAS_ADDRESS]-> Address

Customer -[:HAS_KYC]-> KYC

Customer -[:USES]-> Device

Customer -[:HAS_SESSION]-> LoginSession

Customer -[:HAS_BENEFICIARY]-> Beneficiary

Account -[:HAS_TRANSACTION]-> Transaction

Transaction -[:TO]-> Beneficiary

Beneficiary -[:POINTS_TO]-> Account

Device -[:HAS_SESSION]-> LoginSession

FraudCase -[:HAS_ALERT]-> FraudAlert

FraudAlert -[:FOR_TRANSACTION]-> Transaction

FraudAlert -[:INVOLVES_DEVICE]-> Device

FraudAlert -[:INVOLVES_LOGIN_SESSION]-> LoginSession

Regulation -[:DOCUMENTED_BY]-> RegulatoryDocument
```

## 8. Customer graph

```text
Customer
   |
   +-- OWNS ------------> Account
   |
   +-- HAS_ADDRESS -----> Address
   |
   +-- HAS_KYC ---------> KYC
   |
   +-- USES ------------> Device
   |
   +-- HAS_SESSION -----> LoginSession
   |
   +-- HAS_BENEFICIARY -> Beneficiary
```

## 9. Account and transaction graph

```text
Account
   |
   +-- HAS_TRANSACTION --> Transaction
                              |
                              +-- TO --> Beneficiary
                                            |
                                            +-- POINTS_TO --> Account
```

## 10. Fraud investigation graph

```text
FraudCase
   |
   +-- HAS_ALERT --> FraudAlert
                       |
                       +-- FOR_TRANSACTION ------> Transaction
                       |
                       +-- INVOLVES_DEVICE ------> Device
                       |
                       +-- INVOLVES_LOGIN_SESSION -> LoginSession
```

## 11. Shared-device investigation

A device can be used by multiple customers.

Example:

```text
Customer C1001 -[:USES]-> Device D7001
Customer C1002 -[:USES]-> Device D7001
```

This creates a shared-device connection:

```text
Customer C1001
      |
      v
   Device D7001
      ^
      |
Customer C1002
```

The application can use this connection to identify customers who share a device.

## 12. Fraud-case-to-customer traversal

### Through a transaction

```text
FraudCase
  → HAS_ALERT
  → FraudAlert
  → FOR_TRANSACTION
  → Transaction
  ← HAS_TRANSACTION
  ← Account
  ← OWNS
  ← Customer
```

### Through a device

```text
FraudCase
  → HAS_ALERT
  → FraudAlert
  → INVOLVES_DEVICE
  → Device
  ← USES
  ← Customer
```

### Through a login session

```text
FraudCase
  → HAS_ALERT
  → FraudAlert
  → INVOLVES_LOGIN_SESSION
  → LoginSession
  ← HAS_SESSION
  ← Customer
```

## 13. Example graph data

```text
Customer C1001
  OWNS Account A2001
  OWNS Account A2003
  USES Device D7001
  USES Device D7002

Customer C1002
  OWNS Account A2002
  USES Device D7001
  USES Device D7003

FraudCase FC8001
  HAS_ALERT FraudAlert F7001

FraudAlert F7001
  FOR_TRANSACTION Transaction T3001
  INVOLVES_DEVICE Device D7001
```

This means both customers may be connected to the fraud case through the shared device and through the suspicious transaction path.

## 14. Example Cypher representation

```cypher
CREATE (customer:Customer {
    customerId: "C1001",
    name: "John Smith"
});

CREATE (account:Account {
    accountId: "A2001"
});

CREATE (customer)-[:OWNS]->(account);
```

## 15. Graph traversal example

```cypher
MATCH (case:FraudCase {caseId: "FC8001"})
      -[:HAS_ALERT]->(alert:FraudAlert)
      -[:FOR_TRANSACTION]->(transaction:Transaction)
      <-[:HAS_TRANSACTION]-(account:Account)
      <-[:OWNS]-(customer:Customer)
RETURN DISTINCT
    case.caseId AS caseId,
    customer.customerId AS customerId,
    customer.name AS customerName,
    account.accountId AS accountId,
    transaction.transactionId AS transactionId;
```

## 16. Why relationship direction matters

Neo4j relationships have a direction.

For example:

```text
Customer -[:OWNS]-> Account
```

The reverse traversal is still possible:

```cypher
MATCH (account:Account)<-[:OWNS]-(customer:Customer)
RETURN customer, account;
```

The ontology must define the canonical direction, even though Cypher can traverse a relationship in either direction.

## 17. Graph modelling rules

1. Use one node label for each defined entity type.
2. Use stable identifiers for important entities.
3. Use relationship types that express business meaning.
4. Keep relationship directions consistent with the ontology.
5. Avoid unnecessary duplicate relationships.
6. Use constraints for unique identifiers.
7. Use indexes where they improve lookup performance.
8. Keep business data separate from application logic.
9. Validate the graph after loading data.
10. Do not introduce unsupported relationships.

## 18. Current graph limitations

The current graph does not yet include:

* Transaction amount
* Transaction date
* Account balance
* Device location
* IP address
* Fraud severity
* Alert status
* Case status
* Document content
* Embeddings
* Vector indexes

These can be introduced in later phases.

## 19. Final summary

```text
Ontology
    |
    v
Node labels
    |
    v
Node properties
    |
    v
Relationship types
    |
    v
Neo4j nodes and relationships
    |
    v
Cypher investigation queries
```
