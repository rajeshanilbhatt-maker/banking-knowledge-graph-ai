// ============================================================
// FRAUD CASES
// ============================================================

MERGE (case1:FraudCase {
    caseId: 'FC8001'
})
SET case1.status = 'Investigating',
    case1.priority = 'High';

MERGE (case2:FraudCase {
    caseId: 'FC8002'
})
SET case2.status = 'Investigating',
    case2.priority = 'High';


// ============================================================
// FRAUD CASE -> FRAUD ALERT
// ============================================================

// Shared device investigation
MATCH (fraudCase:FraudCase {
    caseId: 'FC8001'
})
MATCH (alert:FraudAlert {
    alertId: 'F7001'
})
MERGE (fraudCase)-[:HAS_ALERT]->(alert);


// High-value transaction investigation
MATCH (fraudCase:FraudCase {
    caseId: 'FC8002'
})
MATCH (alert:FraudAlert {
    alertId: 'F7002'
})
MERGE (fraudCase)-[:HAS_ALERT]->(alert);