// ============================================================
// FRAUD ALERT - VIEW ACTIVE ALERTS
// ============================================================

MATCH (alert:FraudAlert)
WHERE alert.status = 'Open'

OPTIONAL MATCH (alert)-[:FOR_TRANSACTION]->(transaction:Transaction)

OPTIONAL MATCH (alert)-[:INVOLVES_DEVICE]->(device:Device)

OPTIONAL MATCH (alert)-[:INVOLVES_LOGIN_SESSION]->(session:LoginSession)

RETURN
    alert.alertId AS alertId,
    alert.alertType AS alertType,
    alert.reason AS reason,
    alert.severity AS severity,
    alert.status AS status,
    transaction.transactionId AS transactionId,
    device.deviceId AS deviceId,
    collect(DISTINCT session.sessionId) AS sessions;