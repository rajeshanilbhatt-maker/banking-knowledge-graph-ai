// ============================================================
// GlobalBank - Neo4j Indexes
// ============================================================

// Customer
CREATE INDEX customer_email_index
FOR (c:Customer)
ON (c.email);

CREATE INDEX customer_name_index
FOR (c:Customer)
ON (c.name);

// Account
CREATE INDEX account_status_index
FOR (a:Account)
ON (a.status);

CREATE INDEX account_type_index
FOR (a:Account)
ON (a.accountType);

// Transaction
CREATE INDEX transaction_timestamp_index
FOR (t:Transaction)
ON (t.timestamp);

CREATE INDEX transaction_status_index
FOR (t:Transaction)
ON (t.status);

CREATE INDEX transaction_type_index
FOR (t:Transaction)
ON (t.transactionType);

// Beneficiary
CREATE INDEX beneficiary_name_index
FOR (b:Beneficiary)
ON (b.name);

CREATE INDEX beneficiary_account_number_index
FOR (b:Beneficiary)
ON (b.accountNumber);

// Device
CREATE INDEX device_type_index
FOR (d:Device)
ON (d.deviceType);

CREATE INDEX device_status_index
FOR (d:Device)
ON (d.status);

// Fraud Alert
CREATE INDEX fraud_alert_status_index
FOR (f:FraudAlert)
ON (f.status);

CREATE INDEX fraud_alert_severity_index
FOR (f:FraudAlert)
ON (f.severity);

CREATE INDEX fraud_alert_type_index
FOR (f:FraudAlert)
ON (f.alertType);

// Fraud Case
CREATE INDEX fraud_case_status_index
FOR (f:FraudCase)
ON (f.status);

CREATE INDEX fraud_case_priority_index
FOR (f:FraudCase)
ON (f.priority);

// Regulation
CREATE INDEX regulation_status_index
FOR (r:Regulation)
ON (r.status);

CREATE INDEX regulation_jurisdiction_index
FOR (r:Regulation)
ON (r.jurisdiction);