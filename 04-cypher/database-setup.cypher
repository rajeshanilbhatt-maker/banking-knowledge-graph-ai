// ============================================================
// BANKING FRAUD AI
// NEO4J DATABASE SETUP
// ============================================================


// ============================================================
// 1. CONSTRAINTS
// ============================================================

CREATE CONSTRAINT customer_id_unique IF NOT EXISTS
FOR (n:Customer)
REQUIRE n.customerId IS UNIQUE;

CREATE CONSTRAINT address_id_unique IF NOT EXISTS
FOR (n:Address)
REQUIRE n.addressId IS UNIQUE;

CREATE CONSTRAINT account_id_unique IF NOT EXISTS
FOR (n:Account)
REQUIRE n.accountId IS UNIQUE;

CREATE CONSTRAINT transaction_id_unique IF NOT EXISTS
FOR (n:Transaction)
REQUIRE n.transactionId IS UNIQUE;

CREATE CONSTRAINT beneficiary_id_unique IF NOT EXISTS
FOR (n:Beneficiary)
REQUIRE n.beneficiaryId IS UNIQUE;

CREATE CONSTRAINT device_id_unique IF NOT EXISTS
FOR (n:Device)
REQUIRE n.deviceId IS UNIQUE;

CREATE CONSTRAINT login_session_id_unique IF NOT EXISTS
FOR (n:LoginSession)
REQUIRE n.sessionId IS UNIQUE;

CREATE CONSTRAINT fraud_alert_id_unique IF NOT EXISTS
FOR (n:FraudAlert)
REQUIRE n.alertId IS UNIQUE;

CREATE CONSTRAINT fraud_case_id_unique IF NOT EXISTS
FOR (n:FraudCase)
REQUIRE n.caseId IS UNIQUE;

CREATE CONSTRAINT regulation_id_unique IF NOT EXISTS
FOR (n:Regulation)
REQUIRE n.regulationId IS UNIQUE;

CREATE CONSTRAINT regulatory_document_id_unique IF NOT EXISTS
FOR (n:RegulatoryDocument)
REQUIRE n.documentId IS UNIQUE;


// ============================================================
// 2. CUSTOMER NODES
// ============================================================

MERGE (customer:Customer {customerId: "C1001"})
SET customer.name = "John Smith";

MERGE (customer:Customer {customerId: "C1002"})
SET customer.name = "Sarah Johnson";


// ============================================================
// 3. ADDRESS NODES
// ============================================================

MERGE (address:Address {addressId: "ADDR1001"});

MERGE (address:Address {addressId: "ADDR1002"});


// ============================================================
// 4. KYC NODES
// ============================================================

MERGE (kyc:KYC {kycId: "KYC1001"})
SET kyc.verificationStatus = "Verified";

MERGE (kyc:KYC {kycId: "KYC1002"})
SET kyc.verificationStatus = "Verified";


// ============================================================
// 5. ACCOUNT NODES
// ============================================================

MERGE (account:Account {accountId: "A2001"});

MERGE (account:Account {accountId: "A2002"});

MERGE (account:Account {accountId: "A2003"});


// ============================================================
// 6. BENEFICIARY NODES
// ============================================================

MERGE (beneficiary:Beneficiary {beneficiaryId: "B5001"});

MERGE (beneficiary:Beneficiary {beneficiaryId: "B5002"});


// ============================================================
// 7. DEVICE NODES
// ============================================================

MERGE (device:Device {deviceId: "D7001"});

MERGE (device:Device {deviceId: "D7002"});

MERGE (device:Device {deviceId: "D7003"});


// ============================================================
// 8. LOGIN SESSION NODES
// ============================================================

MERGE (session:LoginSession {sessionId: "S9001"});

MERGE (session:LoginSession {sessionId: "S9002"});


// ============================================================
// 9. TRANSACTION NODES
// ============================================================

MERGE (transaction:Transaction {transactionId: "T3001"});

MERGE (transaction:Transaction {transactionId: "T3002"});

MERGE (transaction:Transaction {transactionId: "T3003"});

MERGE (transaction:Transaction {transactionId: "T3004"});

MERGE (transaction:Transaction {transactionId: "T3005"});

MERGE (transaction:Transaction {transactionId: "T3006"});

MERGE (transaction:Transaction {transactionId: "T3007"});


// ============================================================
// 10. FRAUD CASE AND FRAUD ALERT NODES
// ============================================================
//
// These are sample seed nodes.
// In the future application, they will be created when a
// fraud-detection rule is triggered.
//
// Example triggers:
// - The same device is used by multiple customers.
// - A suspicious transaction rule is triggered.
//
// FraudCase represents the investigation.
// FraudAlert represents one suspicious event.

MERGE (fraudCase:FraudCase {caseId: "FC8001"});

MERGE (fraudAlert:FraudAlert {alertId: "F7001"});


// ============================================================
// 11. REGULATION NODES
// ============================================================

MERGE (regulation:Regulation {regulationId: "REG1001"});

MERGE (regulatoryDocument:RegulatoryDocument {
    documentId: "DOC1001"
});


// ============================================================
// 12. CUSTOMER RELATIONSHIPS
// ============================================================

// Customer OWNS Account
MATCH (customer:Customer {customerId: "C1001"})
MATCH (account:Account {accountId: "A2001"})
MERGE (customer)-[:OWNS]->(account);

MATCH (customer:Customer {customerId: "C1001"})
MATCH (account:Account {accountId: "A2003"})
MERGE (customer)-[:OWNS]->(account);

MATCH (customer:Customer {customerId: "C1002"})
MATCH (account:Account {accountId: "A2002"})
MERGE (customer)-[:OWNS]->(account);


// Customer HAS_ADDRESS Address
MATCH (customer:Customer {customerId: "C1001"})
MATCH (address:Address {addressId: "ADDR1001"})
MERGE (customer)-[:HAS_ADDRESS]->(address);

MATCH (customer:Customer {customerId: "C1002"})
MATCH (address:Address {addressId: "ADDR1002"})
MERGE (customer)-[:HAS_ADDRESS]->(address);


// Customer HAS_KYC KYC
MATCH (customer:Customer {customerId: "C1001"})
MATCH (kyc:KYC {kycId: "KYC1001"})
MERGE (customer)-[:HAS_KYC]->(kyc);

MATCH (customer:Customer {customerId: "C1002"})
MATCH (kyc:KYC {kycId: "KYC1002"})
MERGE (customer)-[:HAS_KYC]->(kyc);


// Customer USES Device
MATCH (customer:Customer {customerId: "C1001"})
MATCH (device:Device {deviceId: "D7001"})
MERGE (customer)-[:USES]->(device);

MATCH (customer:Customer {customerId: "C1001"})
MATCH (device:Device {deviceId: "D7002"})
MERGE (customer)-[:USES]->(device);

MATCH (customer:Customer {customerId: "C1002"})
MATCH (device:Device {deviceId: "D7001"})
MERGE (customer)-[:USES]->(device);

MATCH (customer:Customer {customerId: "C1002"})
MATCH (device:Device {deviceId: "D7003"})
MERGE (customer)-[:USES]->(device);


// Customer HAS_SESSION LoginSession
MATCH (customer:Customer {customerId: "C1001"})
MATCH (session:LoginSession {sessionId: "S9001"})
MERGE (customer)-[:HAS_SESSION]->(session);

MATCH (customer:Customer {customerId: "C1002"})
MATCH (session:LoginSession {sessionId: "S9002"})
MERGE (customer)-[:HAS_SESSION]->(session);


// Customer HAS_BENEFICIARY Beneficiary
MATCH (customer:Customer {customerId: "C1001"})
MATCH (beneficiary:Beneficiary {beneficiaryId: "B5001"})
MERGE (customer)-[:HAS_BENEFICIARY]->(beneficiary);

MATCH (customer:Customer {customerId: "C1002"})
MATCH (beneficiary:Beneficiary {beneficiaryId: "B5002"})
MERGE (customer)-[:HAS_BENEFICIARY]->(beneficiary);


// ============================================================
// 13. ACCOUNT RELATIONSHIPS
// ============================================================

// Account HAS_TRANSACTION Transaction
MATCH (account:Account {accountId: "A2001"})
MATCH (transaction:Transaction {transactionId: "T3001"})
MERGE (account)-[:HAS_TRANSACTION]->(transaction);

MATCH (account:Account {accountId: "A2001"})
MATCH (transaction:Transaction {transactionId: "T3002"})
MERGE (account)-[:HAS_TRANSACTION]->(transaction);

MATCH (account:Account {accountId: "A2001"})
MATCH (transaction:Transaction {transactionId: "T3003"})
MERGE (account)-[:HAS_TRANSACTION]->(transaction);

MATCH (account:Account {accountId: "A2001"})
MATCH (transaction:Transaction {transactionId: "T3006"})
MERGE (account)-[:HAS_TRANSACTION]->(transaction);

MATCH (account:Account {accountId: "A2001"})
MATCH (transaction:Transaction {transactionId: "T3007"})
MERGE (account)-[:HAS_TRANSACTION]->(transaction);

MATCH (account:Account {accountId: "A2002"})
MATCH (transaction:Transaction {transactionId: "T3004"})
MERGE (account)-[:HAS_TRANSACTION]->(transaction);

MATCH (account:Account {accountId: "A2002"})
MATCH (transaction:Transaction {transactionId: "T3005"})
MERGE (account)-[:HAS_TRANSACTION]->(transaction);


// ============================================================
// 14. TRANSACTION RELATIONSHIPS
// ============================================================

// Transaction TO Beneficiary
MATCH (transaction:Transaction {transactionId: "T3001"})
MATCH (beneficiary:Beneficiary {beneficiaryId: "B5001"})
MERGE (transaction)-[:TO]->(beneficiary);

MATCH (transaction:Transaction {transactionId: "T3002"})
MATCH (beneficiary:Beneficiary {beneficiaryId: "B5001"})
MERGE (transaction)-[:TO]->(beneficiary);

MATCH (transaction:Transaction {transactionId: "T3004"})
MATCH (beneficiary:Beneficiary {beneficiaryId: "B5002"})
MERGE (transaction)-[:TO]->(beneficiary);


// Beneficiary POINTS_TO Account
MATCH (beneficiary:Beneficiary {beneficiaryId: "B5001"})
MATCH (account:Account {accountId: "A2002"})
MERGE (beneficiary)-[:POINTS_TO]->(account);

MATCH (beneficiary:Beneficiary {beneficiaryId: "B5002"})
MATCH (account:Account {accountId: "A2003"})
MERGE (beneficiary)-[:POINTS_TO]->(account);


// ============================================================
// 15. DEVICE AND LOGIN SESSION RELATIONSHIPS
// ============================================================

// Device HAS_SESSION LoginSession
MATCH (device:Device {deviceId: "D7001"})
MATCH (session:LoginSession {sessionId: "S9001"})
MERGE (device)-[:HAS_SESSION]->(session);

MATCH (device:Device {deviceId: "D7001"})
MATCH (session:LoginSession {sessionId: "S9002"})
MERGE (device)-[:HAS_SESSION]->(session);


// ============================================================
// 16. FRAUD RELATIONSHIPS
// ============================================================

// FraudCase HAS_ALERT FraudAlert
MATCH (fraudCase:FraudCase {caseId: "FC8001"})
MATCH (fraudAlert:FraudAlert {alertId: "F7001"})
MERGE (fraudCase)-[:HAS_ALERT]->(fraudAlert);


// FraudAlert FOR_TRANSACTION Transaction
MATCH (fraudAlert:FraudAlert {alertId: "F7001"})
MATCH (transaction:Transaction {transactionId: "T3001"})
MERGE (fraudAlert)-[:FOR_TRANSACTION]->(transaction);


// FraudAlert INVOLVES_DEVICE Device
MATCH (fraudAlert:FraudAlert {alertId: "F7001"})
MATCH (device:Device {deviceId: "D7001"})
MERGE (fraudAlert)-[:INVOLVES_DEVICE]->(device);


// FraudAlert INVOLVES_LOGIN_SESSION LoginSession
MATCH (fraudAlert:FraudAlert {alertId: "F7001"})
MATCH (session:LoginSession {sessionId: "S9001"})
MERGE (fraudAlert)-[:INVOLVES_LOGIN_SESSION]->(session);


// ============================================================
// 17. REGULATORY RELATIONSHIPS
// ============================================================

// Regulation DOCUMENTED_BY RegulatoryDocument
MATCH (regulation:Regulation {regulationId: "REG1001"})
MATCH (regulatoryDocument:RegulatoryDocument {
    documentId: "DOC1001"
})
MERGE (regulation)-[:DOCUMENTED_BY]->(regulatoryDocument);