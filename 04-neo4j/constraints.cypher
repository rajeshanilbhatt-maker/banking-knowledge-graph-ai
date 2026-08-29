// ============================================================
// GlobalBank - Neo4j Constraints
// ============================================================

// Customer
CREATE CONSTRAINT customer_id_unique
FOR (c:Customer)
REQUIRE c.customerId IS UNIQUE;


// Account
CREATE CONSTRAINT account_id_unique
FOR (a:Account)
REQUIRE a.accountId IS UNIQUE;

CREATE CONSTRAINT account_number_unique
FOR (a:Account)
REQUIRE a.accountNumber IS UNIQUE;


// Address
CREATE CONSTRAINT address_id_unique
FOR (a:Address)
REQUIRE a.addressId IS UNIQUE;


// KYC
CREATE CONSTRAINT kyc_id_unique
FOR (k:KYC)
REQUIRE k.kycId IS UNIQUE;


// Transaction
CREATE CONSTRAINT transaction_id_unique
FOR (t:Transaction)
REQUIRE t.transactionId IS UNIQUE;


// Beneficiary
CREATE CONSTRAINT beneficiary_id_unique
FOR (b:Beneficiary)
REQUIRE b.beneficiaryId IS UNIQUE;


// Device
CREATE CONSTRAINT device_id_unique
FOR (d:Device)
REQUIRE d.deviceId IS UNIQUE;


// Login Session
CREATE CONSTRAINT login_session_id_unique
FOR (s:LoginSession)
REQUIRE s.sessionId IS UNIQUE;


// Fraud Alert
CREATE CONSTRAINT fraud_alert_id_unique
FOR (f:FraudAlert)
REQUIRE f.alertId IS UNIQUE;


// Fraud Case
CREATE CONSTRAINT fraud_case_id_unique
FOR (f:FraudCase)
REQUIRE f.caseId IS UNIQUE;


// Regulation
CREATE CONSTRAINT regulation_id_unique
FOR (r:Regulation)
REQUIRE r.regulationId IS UNIQUE;


// Regulatory Document
CREATE CONSTRAINT regulatory_document_id_unique
FOR (d:RegulatoryDocument)
REQUIRE d.documentId IS UNIQUE;