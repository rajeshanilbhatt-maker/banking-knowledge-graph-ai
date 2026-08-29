# GlobalBank - Knowledge Graph Ontology v1

## Purpose

This document defines the first version of the business ontology for the GlobalBank Knowledge Graph.

The ontology identifies the main business concepts, their relationships, properties, and business rules required to support:

- Customer 360
- Transaction analysis
- Fraud detection
- Risk investigation
- Beneficiary analysis
- Regulatory investigation
- Future RAG and GraphRAG capabilities

This ontology describes the business domain independently of the Neo4j implementation.

## Domain Overview

GlobalBank operates several business systems:

- Customer Onboarding
- Account Management
- Transaction Processing
- Beneficiary Management
- Fraud and Risk Management
- Regulatory and Compliance

The Knowledge Graph connects information from these systems so that relationships between customers, accounts, transactions, devices, login sessions, beneficiaries, fraud alerts, fraud cases, regulations, and regulatory documents can be analysed.

## Entities

### Customer

Represents an individual or organisation that has a relationship with GlobalBank.

Important properties:

- customerId
- name
- email
- phone
- status
- dateOfBirth

### Address

Represents a physical address associated with a customer.

Important properties:

- addressId
- addressLine1
- addressLine2
- city
- postcode
- country

### KYC

Represents Know Your Customer verification information associated with a customer.

Important properties:

- kycId
- verificationStatus
- verificationDate
- verificationType
- riskLevel

### Account

Represents a bank account held by a customer at GlobalBank.

Important properties:

- accountId
- accountNumber
- accountType
- currency
- status
- balance
- openDate
- closeDate

Design decision:

The current balance represents the current state of the Account.

Transactions represent historical financial activity.

The Account balance is therefore not duplicated on every Transaction.

### Transaction

Represents a financial movement associated with an Account.

Examples include:

- Cash deposit
- Cash withdrawal
- Card payment
- Bank transfer
- Direct debit

Important properties:

- transactionId
- amount
- currency
- transactionType
- status
- timestamp
- channel
- reference

Design decision:

Transactions represent historical financial events associated with an Account.

The current Account balance is maintained on the Account rather than duplicated on every Transaction.

### Beneficiary

Represents a payment recipient registered by a GlobalBank customer.

For this project, the beneficiary represents the recipient details stored by GlobalBank for payment purposes.

Important properties:

- beneficiaryId
- name
- sortCode
- accountNumber
- bankName
- status
- createdDate

Design decision:

A Beneficiary does not own an Account.

A Beneficiary represents recipient details and may point to an actual GlobalBank Account when the recipient account is known and can be confidently identified.

For an external-bank beneficiary, there may be no relationship to a GlobalBank Account.

### Device

Represents a physical or logical device used by a customer to access GlobalBank services.

Examples include:

- Mobile phone
- Tablet
- Laptop
- Desktop computer

Important properties:

- deviceId
- deviceType
- operatingSystem
- firstSeen
- status

Design decision:

A Device represents a relatively stable device identity.

A Device is modelled independently because multiple customers may use the same device.

This relationship is particularly important for fraud detection.

### LoginSession

Represents a specific access session in which a customer uses a Device to access GlobalBank.

Important properties:

- sessionId
- loginTime
- logoutTime
- ipAddress
- country
- city
- channel

Design decision:

Device represents the relatively stable device identity.

LoginSession represents a specific access event or session.

Location, IP address, login time, and channel belong to the LoginSession rather than the Device because the same Device may be used from different locations and at different times.

### FraudAlert

Represents a suspicious activity alert generated when a fraud detection rule identifies suspicious behaviour or evidence.

Important properties:

- alertId
- alertType
- severity
- status
- createdAt
- description
- ruleId

Design decision:

A FraudAlert is not a permanent attribute of a Customer or Account.

A FraudAlert is created only when a fraud detection rule or process identifies suspicious evidence.

The alert should be linked to the specific evidence that triggered it.

Possible evidence includes:

- Transaction
- Device
- LoginSession
- Beneficiary
- Account when the account itself is the direct subject of the alert

The model should avoid automatically connecting a FraudAlert to every related entity.

### FraudCase

Represents an investigation created to investigate one or more FraudAlerts.

Important properties:

- caseId
- status
- priority
- createdAt
- closedAt
- investigator

Design decision:

FraudCase is separate from FraudAlert because one investigation may contain multiple alerts.

### Regulation

Represents a legal or regulatory requirement relevant to GlobalBank.

Important properties:

- regulationId
- name
- version
- jurisdiction
- effectiveDate
- expiryDate
- status

### RegulatoryDocument

Represents the source document containing regulatory information.

Examples include:

- PDF
- Web document
- Policy document
- Regulatory publication

Important properties:

- documentId
- title
- source
- uri
- version
- publishedDate
- language
- ingestionDate

Design decision:

Regulation and RegulatoryDocument are separate concepts.

Regulation represents the legal or business concept.

RegulatoryDocument represents the source material.

This distinction will become important when vector search and RAG are introduced.

## Relationships

### Customer Relationships

Customer OWNS Account.

Customer HAS_ADDRESS Address.

Customer HAS_KYC KYC.

Customer USES Device.

Customer HAS_SESSION LoginSession.

Customer HAS_BENEFICIARY Beneficiary.

### Account Relationships

Account HAS_TRANSACTION Transaction.

### Transaction Relationships

Transaction TO Beneficiary.

### Beneficiary Relationships

Beneficiary POINTS_TO Account.

The POINTS_TO relationship is used when the beneficiary corresponds to an actual GlobalBank Account.

A Beneficiary may point to one known GlobalBank Account in the current version of the model.

An external-bank beneficiary may have no POINTS_TO relationship to a GlobalBank Account.

### Device Relationships

Device HAS_SESSION LoginSession.

### Fraud Relationships

FraudCase HAS_ALERT FraudAlert.

FraudAlert FOR_TRANSACTION Transaction.

FraudAlert INVOLVES_DEVICE Device.

FraudAlert INVOLVES_LOGIN_SESSION LoginSession.

FraudAlert FOR_ACCOUNT Account.

The FraudAlert relationships depend on the evidence that caused the alert.

The model does not require every FraudAlert to have all of these relationships.

For example, a shared-device alert may be represented as:

FraudAlert F7001
- INVOLVES_DEVICE -> Device D7001
- INVOLVES_LOGIN_SESSION -> LoginSession S9001
- INVOLVES_LOGIN_SESSION -> LoginSession S9002

A suspicious-transaction alert may be represented as:

FraudAlert F7002
- FOR_TRANSACTION -> Transaction T9001

An account-specific security alert may be represented as:

FraudAlert F7003
- FOR_ACCOUNT -> Account A2001

### Regulatory Relationships

Regulation DOCUMENTED_BY RegulatoryDocument.

Additional regulatory relationships may be introduced after the compliance requirements are analysed in more detail.

## Cardinality

### Customer and Account

One Customer can own many Accounts.

An Account belongs to one Customer in the current version of the model.

### Customer and Device

One Customer can use many Devices.

One Device can be used by many Customers.

Multiple customers using the same Device is not automatically considered fraud.

It becomes a potential fraud signal when combined with additional evidence.

### Customer and LoginSession

One Customer can have many LoginSessions.

Each LoginSession belongs to one Customer in the current version of the model.

### Device and LoginSession

One Device can have many LoginSessions.

Each LoginSession is associated with one Device in the current version of the model.

### Customer and Beneficiary

One Customer can have many Beneficiaries.

One Beneficiary may be associated with many Customers.

This relationship is important for fraud investigation.

### Beneficiary and Account

A Beneficiary may point to one known GlobalBank Account.

An Account may be pointed to by many Beneficiary records.

This supports scenarios where multiple customers have registered the same GlobalBank account as a beneficiary.

### Account and Transaction

One Account can have many Transactions.

Each Transaction is associated with one Account.

### FraudCase and FraudAlert

One FraudCase can contain many FraudAlerts.

A FraudAlert belongs to one FraudCase in the current version of the model.

### FraudAlert and Evidence

A FraudAlert can involve one or more pieces of evidence.

The evidence may include:

- Transaction
- Account
- Device
- LoginSession
- Beneficiary

A FraudAlert does not need to involve all evidence types.

## Business Rules

1. A Customer must have a unique customer identifier.

2. An Account must have a unique account identifier and account number.

3. Transactions represent historical financial events.

4. The current account balance is maintained on the Account as current state.

5. A Customer can own multiple Accounts.

6. A Customer can use multiple Devices.

7. The same Device may be associated with multiple Customers.

8. Multiple customers using the same Device is not automatically fraud.

9. A Customer can have multiple LoginSessions.

10. A Device can be used in multiple LoginSessions.

11. LoginSession captures time, network, location, and access-channel information that may change between sessions.

12. Multiple customers may register or transact with the same Beneficiary.

13. A Beneficiary represents recipient details and does not own an Account.

14. A Beneficiary may point to a GlobalBank Account when the recipient account is known and can be confidently identified.

15. An external-bank Beneficiary may not have a POINTS_TO relationship to a GlobalBank Account.

16. A shared Beneficiary or shared Device is not automatically evidence of fraud.

17. A FraudAlert is created only when a fraud detection rule or process identifies suspicious evidence.

18. A FraudAlert should be linked to the specific evidence that caused the alert.

19. A FraudAlert should not automatically be connected to every entity related to the suspicious event.

20. A FraudCase may contain multiple FraudAlerts.

21. For this project, a Beneficiary is assumed to be maintained within GlobalBank.

22. External-bank settlement is outside the scope of version 1.

23. Regulation and RegulatoryDocument are separate concepts.

24. A Regulation represents the regulatory concept, while a RegulatoryDocument represents source material.

## Fraud Detection Examples

### Shared Device Scenario

Customer C1001 uses Device D7001.

Customer C1002 also uses Device D7001.

The two customers access GlobalBank using the same Device.

The following sessions are captured:

- Session S9001: Customer C1001, Device D7001, London, 10:00
- Session S9002: Customer C1002, Device D7001, New York, 10:01

A fraud detection rule identifies this as suspicious.

The graph stores:

FraudAlert F7001
- INVOLVES_DEVICE -> Device D7001
- INVOLVES_LOGIN_SESSION -> Session S9001
- INVOLVES_LOGIN_SESSION -> Session S9002

The Customer relationships can be discovered by traversing the LoginSession relationships.

The shared device itself is not automatically considered fraud.

### Suspicious Transaction Scenario

A transaction of £20,000 occurs from Account A2001.

A fraud detection rule identifies the transaction as suspicious.

The graph stores:

FraudAlert F7002
- FOR_TRANSACTION -> Transaction T9001

The surrounding graph can then be traversed:

Transaction -> Account -> Customer

and:

Transaction -> Beneficiary

and potentially:

Customer -> Device -> LoginSession

### Account Security Scenario

A security rule may determine that an account itself requires investigation.

The graph can store:

FraudAlert F7003
- FOR_ACCOUNT -> Account A2001

The surrounding graph can then be traversed to identify the related Customer, Transactions, Devices, LoginSessions and Beneficiaries.

## Design Principles

1. Represent real business entities as nodes when they have independent business meaning.

2. Represent meaningful business relationships explicitly as relationships.

3. Do not duplicate important entity information unnecessarily as properties on another entity.

4. Use properties for attributes and current state.

5. Use relationships for meaningful connections between business concepts.

6. Design the ontology from business requirements and business questions rather than database tables alone.

7. Avoid adding relationships unless they provide meaningful business value.

8. Keep the ontology independent from the physical Neo4j implementation.

9. Use business semantics to determine the graph model rather than allowing database limitations to drive the ontology.

10. Avoid assuming that a Beneficiary is a Customer.

11. Avoid treating shared devices or beneficiaries as automatic evidence of fraud.

12. Separate relatively stable entities such as Device from time-based activity such as LoginSession.

13. Model FraudAlert as a result of fraud detection rather than as a permanent attribute of Customer or Account.

14. Link FraudAlert to evidence rather than duplicating all reachable entities.

## Future AI and GraphRAG Extensions

The ontology is designed to support future AI capabilities.

Potential future capabilities include:

- Graph retrieval
- Vector search
- Entity resolution
- Graph Data Science
- RAG
- GraphRAG
- LLM integration
- AI agents

RegulatoryDocument can later be split into document chunks and converted into embeddings for vector retrieval.

Graph relationships can then be combined with vector retrieval to provide richer context for GraphRAG.

## Current Status

Ontology Version: 1.0

Status: Draft for Neo4j implementation

Next step:

Ontology -> Neo4j Graph Model