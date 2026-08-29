// ============================================================
// GlobalBank - KYC Nodes and Relationships
// ============================================================

// KYC record for Customer C1001
MERGE (k1:KYC {
    kycId: 'K9001'
})
SET k1.verificationStatus = 'Verified',
    k1.verificationDate = date('2026-08-20'),
    k1.verificationType = 'Standard',
    k1.riskLevel = 'Low';


// KYC record for Customer C1002
MERGE (k2:KYC {
    kycId: 'K9002'
})
SET k2.verificationStatus = 'Verified',
    k2.verificationDate = date('2026-07-15'),
    k2.verificationType = 'Enhanced',
    k2.riskLevel = 'Medium';


// KYC record for Customer C1003
MERGE (k3:KYC {
    kycId: 'K9003'
})
SET k3.verificationStatus = 'Pending',
    k3.verificationDate = date('2026-08-25'),
    k3.verificationType = 'Standard',
    k3.riskLevel = 'Unknown';


// ------------------------------------------------------------
// Customer -> KYC relationships
// ------------------------------------------------------------

// Customer C1001
MATCH (c1:Customer {customerId: 'C1001'})
MATCH (k1:KYC {kycId: 'K9001'})

MERGE (c1)-[:HAS_KYC]->(k1);


// Customer C1002
MATCH (c2:Customer {customerId: 'C1002'})
MATCH (k2:KYC {kycId: 'K9002'})

MERGE (c2)-[:HAS_KYC]->(k2);


// Customer C1003
MATCH (c3:Customer {customerId: 'C1003'})
MATCH (k3:KYC {kycId: 'K9003'})

MERGE (c3)-[:HAS_KYC]->(k3);