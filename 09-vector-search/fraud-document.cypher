MERGE (d:FraudDocument {
    documentId: 'DOC-FC8001-001'
})
SET
    d.caseId = 'FC8001',
    d.title = 'Fraud Investigation Note - FC8001',
    d.content = 'Customer John Smith (C1001) was investigated following suspicious account activity. Device D7001 is associated with John Smith and is also used by Sarah Johnson (C1002). The investigation identified the shared device relationship as an important fraud investigation signal. Fraud alert F7001 is associated with device D7001 and fraud case FC8001.'

RETURN d;

MATCH (d:FraudDocument {
    documentId: 'DOC-FC8001-001'
})
MATCH (fc:FraudCase {
    caseId: 'FC8001'
})
MERGE (d)-[:DESCRIBES]->(fc)
RETURN d, fc;