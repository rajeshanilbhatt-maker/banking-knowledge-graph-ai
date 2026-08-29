// ============================================================
// FRAUD ALERTS
// ============================================================

// ============================================================
// ALERT 1 - SHARED DEVICE
// ============================================================

MERGE (alert1:FraudAlert {
    alertId: 'F7001'
})
SET alert1.alertType = 'Suspicious Shared Device',
    alert1.reason = 'Multiple customers accessed banking using the same device',
    alert1.severity = 'High',
    alert1.status = 'Open';


// Alert involves the shared device
MATCH (alert:FraudAlert {
    alertId: 'F7001'
})
MATCH (device:Device {
    deviceId: 'D7001'
})
MERGE (alert)-[:INVOLVES_DEVICE]->(device);


// Alert involves John's login session
MATCH (alert:FraudAlert {
    alertId: 'F7001'
})
MATCH (session:LoginSession {
    sessionId: 'S9001'
})
MERGE (alert)-[:INVOLVES_LOGIN_SESSION]->(session);


// Alert involves Sarah's login session
MATCH (alert:FraudAlert {
    alertId: 'F7001'
})
MATCH (session:LoginSession {
    sessionId: 'S9002'
})
MERGE (alert)-[:INVOLVES_LOGIN_SESSION]->(session);


// ============================================================
// ALERT 2 - HIGH VALUE TRANSACTION
// ============================================================

MERGE (alert2:FraudAlert {
    alertId: 'F7002'
})
SET alert2.alertType = 'High Value Transaction',
    alert2.reason = 'Transaction amount exceeded the fraud detection threshold',
    alert2.severity = 'High',
    alert2.status = 'Open';


// Alert is for transaction T3007
MATCH (alert:FraudAlert {
    alertId: 'F7002'
})
MATCH (transaction:Transaction {
    transactionId: 'T3007'
})
MERGE (alert)-[:FOR_TRANSACTION]->(transaction);