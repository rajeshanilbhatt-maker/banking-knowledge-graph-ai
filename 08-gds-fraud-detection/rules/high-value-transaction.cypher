// ============================================================
// FRAUD RULE 1: HIGH VALUE TRANSACTION
// ============================================================
//
// Business Rule:
// If a transaction amount exceeds £10,000,
// create a FraudAlert.
//
// ============================================================


// ------------------------------------------------------------
// STEP 1: DETECT HIGH-VALUE TRANSACTIONS
// ------------------------------------------------------------

MATCH (transaction:Transaction)
WHERE transaction.amount > 10000
RETURN
    transaction.transactionId AS transactionId,
    transaction.amount AS amount,
    transaction.currency AS currency;


// ------------------------------------------------------------
// STEP 2: CREATE FRAUD ALERT
// ------------------------------------------------------------

MATCH (transaction:Transaction)
WHERE transaction.amount > 10000

MERGE (alert:FraudAlert {
    alertId: 'FRAUD-HIGH-' + transaction.transactionId
})
SET alert.alertType = 'High Value Transaction',
    alert.reason = 'Transaction amount exceeded the configured fraud threshold',
    alert.severity = 'High',
    alert.status = 'Open',
    alert.createdAt = datetime()

MERGE (alert)-[:FOR_TRANSACTION]->(transaction)

RETURN
    alert.alertId AS alertId,
    transaction.transactionId AS transactionId,
    transaction.amount AS amount;