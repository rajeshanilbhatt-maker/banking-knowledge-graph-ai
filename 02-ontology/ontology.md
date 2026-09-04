# Banking Fraud AI — Ontology

## 1. Purpose

This document defines the ontology for the Banking Fraud AI project.

The ontology is created from the business requirements before the Neo4j database is implemented.

It identifies:

* Business entities
* Entity properties
* Relationships
* Relationship directions
* Business meanings
* Investigation paths

## 2. What is an ontology?

An ontology is a formal description of the important concepts in a domain and the relationships between those concepts.

In this project, the ontology describes the banking fraud domain.

For example:

```text
Customer owns Account.
Account has Transaction.
Transaction is sent to Beneficiary.
FraudAlert is associated with Transaction.
```

The ontology describes what the entities and relationships mean. It does not contain the complete database data.

## 3. Ontology versus database schema

| Ontology                      | Database schema                       |
| ----------------------------- | ------------------------------------- |
| Describes business concepts   | Describes database implementation     |
| Defines entity meanings       | Defines tables, nodes, and properties |
| Defines relationships         | Defines relationship storage          |
| Independent of sample data    | Contains implementation details       |
| Used before database creation | Used during database implementation   |

## 4. Ontology versus knowledge graph

The ontology defines the model.

The knowledge graph contains actual instances of that model.

Example ontology:

```text
Customer -[:OWNS]-> Account
```

Example knowledge graph data:

```text
Customer C1001 -[:OWNS]-> Account A2001
```

## 5. Business requirements

The project is based on the following requirements:

1. A customer can own one or more accounts.
2. A customer can have an address.
3. A customer can have a KYC record.
4. A customer can use one or more devices.
5. A customer can have login sessions.
6. A customer can have beneficiaries.
7. An account can have transactions.
8. A transaction can be sent to a beneficiary.
9. A beneficiary can point to an account.
10. A device can have login sessions.
11. A fraud case can contain fraud alerts.
12. A fraud alert can be associated with a transaction.
13. A fraud alert can involve a device.
14. A fraud alert can involve a login session.
15. A regulation can be documented by a regulatory document.

## 6. Business actors

### Customer

A banking customer who owns accounts and performs banking activities.

### Fraud investigator

A person who investigates suspicious transactions, devices, login sessions, and fraud cases.

### Banking system

The system that stores customers, accounts, transactions, and related information.

### Regulatory authority

An external authority represented through regulations and regulatory documents.

## 7. Entity identification

The business requirements contain the following entities:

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

## 8. Node definitions

### Customer

Represents a banking customer.

Properties:

```text
customerId
name
```

### Address

Represents a customer address.

Properties:

```text
addressId
```

### KYC

Represents customer verification information.

Properties:

```text
verificationStatus
```

### Account

Represents a bank account.

Properties:

```text
accountId
```

### Transaction

Represents a banking transaction.

Properties:

```text
transactionId
```

### Beneficiary

Represents a beneficiary associated with a customer or transaction.

Properties:

```text
beneficiaryId
```

### Device

Represents a device used by a customer.

Properties:

```text
deviceId
```

### LoginSession

Represents a login session.

Properties:

```text
sessionId
```

### FraudAlert

Represents an alert raised by the fraud detection process.

Properties:

```text
alertId
```

### FraudCase

Represents a fraud investigation case.

Properties:

```text
caseId
```

### Regulation

Represents a regulation.

Properties:

```text
regulationId
```

### RegulatoryDocument

Represents a document describing or supporting a regulation.

Properties:

```text
documentId
```

## 9. Relationship identification

Relationships are derived from the business requirements.

### Requirement

A customer owns an account.

### Ontology relationship

```text
Customer -[:OWNS]-> Account
```

---

### Requirement

A customer has an address.

### Ontology relationship

```text
Customer -[:HAS_ADDRESS]-> Address
```

---

### Requirement

A customer has a KYC record.

### Ontology relationship

```text
Customer -[:HAS_KYC]-> KYC
```

---

### Requirement

A customer uses a device.

### Ontology relationship

```text
Customer -[:USES]-> Device
```

---

### Requirement

A customer has a login session.

### Ontology relationship

```text
Customer -[:HAS_SESSION]-> LoginSession
```

---

### Requirement

A customer has a beneficiary.

### Ontology relationship

```text
Customer -[:HAS_BENEFICIARY]-> Beneficiary
```

---

### Requirement

An account has a transaction.

### Ontology relationship

```text
Account -[:HAS_TRANSACTION]-> Transaction
```

---

### Requirement

A transaction is sent to a beneficiary.

### Ontology relationship

```text
Transaction -[:TO]-> Beneficiary
```

---

### Requirement

A beneficiary points to an account.

### Ontology relationship

```text
Beneficiary -[:POINTS_TO]-> Account
```

---

### Requirement

A device has a login session.

### Ontology relationship

```text
Device -[:HAS_SESSION]-> LoginSession
```

---

### Requirement

A fraud case contains a fraud alert.

### Ontology relationship

```text
FraudCase -[:HAS_ALERT]-> FraudAlert
```

---

### Requirement

A fraud alert is associated with a transaction.

### Ontology relationship

```text
FraudAlert -[:FOR_TRANSACTION]-> Transaction
```

---

### Requirement

A fraud alert involves a device.

### Ontology relationship

```text
FraudAlert -[:INVOLVES_DEVICE]-> Device
```

---

### Requirement

A fraud alert involves a login session.

### Ontology relationship

```text
FraudAlert -[:INVOLVES_LOGIN_SESSION]-> LoginSession
```

---

### Requirement

A regulation is documented by a regulatory document.

### Ontology relationship

```text
Regulation -[:DOCUMENTED_BY]-> RegulatoryDocument
```

## 10. Complete ontology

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

## 11. Requirement-to-ontology mapping

| Business requirement            | Ontology                                               |
| ------------------------------- | ------------------------------------------------------ |
| Customer owns accounts          | `Customer -[:OWNS]-> Account`                          |
| Customer has address            | `Customer -[:HAS_ADDRESS]-> Address`                   |
| Customer has KYC                | `Customer -[:HAS_KYC]-> KYC`                           |
| Customer uses device            | `Customer -[:USES]-> Device`                           |
| Customer has session            | `Customer -[:HAS_SESSION]-> LoginSession`              |
| Customer has beneficiary        | `Customer -[:HAS_BENEFICIARY]-> Beneficiary`           |
| Account has transactions        | `Account -[:HAS_TRANSACTION]-> Transaction`            |
| Transaction goes to beneficiary | `Transaction -[:TO]-> Beneficiary`                     |
| Beneficiary points to account   | `Beneficiary -[:POINTS_TO]-> Account`                  |
| Device has session              | `Device -[:HAS_SESSION]-> LoginSession`                |
| Case has alert                  | `FraudCase -[:HAS_ALERT]-> FraudAlert`                 |
| Alert is for transaction        | `FraudAlert -[:FOR_TRANSACTION]-> Transaction`         |
| Alert involves device           | `FraudAlert -[:INVOLVES_DEVICE]-> Device`              |
| Alert involves session          | `FraudAlert -[:INVOLVES_LOGIN_SESSION]-> LoginSession` |
| Regulation has document         | `Regulation -[:DOCUMENTED_BY]-> RegulatoryDocument`    |

## 12. Important investigation paths

### Fraud case to customer through a transaction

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

### Fraud case to customer through a device

```text
FraudCase
  → HAS_ALERT
  → FraudAlert
  → INVOLVES_DEVICE
  → Device
  ← USES
  ← Customer
```

### Fraud case to customer through a login session

```text
FraudCase
  → HAS_ALERT
  → FraudAlert
  → INVOLVES_LOGIN_SESSION
  → LoginSession
  ← HAS_SESSION
  ← Customer
```

## 13. Ontology rules

1. Relationship names must represent business meaning.
2. Relationship directions must remain consistent.
3. Entity identifiers must be stable.
4. A direct relationship must not be added only because it makes a query shorter.
5. If a relationship is not supported by the requirements, it must not be added to the current ontology.
6. The ontology must be agreed before implementing the database.
7. The knowledge graph must follow the ontology.

## 14. Scope limitations

The ontology does not currently define:

* Transaction amount
* Transaction timestamp
* Account balance
* Device location
* Login IP address
* Fraud severity
* Alert status
* Case status
* Regulation content
* Regulatory document content

These properties can be added later when they are confirmed as part of the business requirements.

## 15. Final summary

The ontology is the bridge between business requirements and the knowledge graph.

```text
Business requirements
        |
        v
Identify entities
        |
        v
Identify properties
        |
        v
Identify relationships
        |
        v
Define relationship direction
        |
        v
Create ontology
        |
        v
Implement knowledge graph
```
