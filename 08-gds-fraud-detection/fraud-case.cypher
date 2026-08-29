// ============================================================
// FRAUD CASE CREATION
// ============================================================
//
// Business Rule:
// High-severity open FraudAlerts are converted into
// FraudCases for investigation.
//
// ============================================================

MATCH (alert:FraudAlert)
WHERE alert.status = 'Open'
  AND alert.severity = 'High'

MERGE (fraudCase:FraudCase {
    caseId: 'CASE-' + alert.alertId
})

SET fraudCase.status = 'Investigating',
    fraudCase.priority = alert.severity,
    fraudCase.createdAt = datetime()

MERGE (fraudCase)-[:HAS_ALERT]->(alert)

RETURN
    fraudCase.caseId AS caseId,
    fraudCase.status AS status,
    fraudCase.priority AS priority,
    alert.alertId AS alertId,
    alert.alertType AS alertType;