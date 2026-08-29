// ============================================================
// GlobalBank - Beneficiary Nodes and Relationships
// ============================================================

// Beneficiary B5001
// This beneficiary points to an existing GlobalBank account.

MERGE (b1:Beneficiary {
    beneficiaryId: 'B5001'
})
SET b1.name = 'ABC Services Ltd',
    b1.sortCode = '10-20-30',
    b1.accountNumber = '87654321',
    b1.bankName = 'GlobalBank',
    b1.status = 'Active',
    b1.createdDate = date('2026-01-15');


// Beneficiary B5002
// This beneficiary is an external-bank beneficiary.
// Therefore it does not point to a GlobalBank Account.

MERGE (b2:Beneficiary {
    beneficiaryId: 'B5002'
})
SET b2.name = 'XYZ Utilities Ltd',
    b2.sortCode = '20-30-40',
    b2.accountNumber = '76543210',
    b2.bankName = 'OtherBank',
    b2.status = 'Active',
    b2.createdDate = date('2026-02-10');


// ------------------------------------------------------------
// Customer -> Beneficiary relationships
// ------------------------------------------------------------

// Customer C1001 registers B5001 and B5002.
MATCH (c1:Customer {customerId: 'C1001'})
MATCH (b1:Beneficiary {beneficiaryId: 'B5001'})
MATCH (b2:Beneficiary {beneficiaryId: 'B5002'})

MERGE (c1)-[:HAS_BENEFICIARY]->(b1)
MERGE (c1)-[:HAS_BENEFICIARY]->(b2);


// Customer C1002 also registers B5001.
// This creates an intentional shared-beneficiary relationship.
MATCH (c2:Customer {customerId: 'C1002'})
MATCH (b1:Beneficiary {beneficiaryId: 'B5001'})

MERGE (c2)-[:HAS_BENEFICIARY]->(b1);


// ------------------------------------------------------------
// Beneficiary -> GlobalBank Account relationship
// ------------------------------------------------------------

// B5001 points to Account A2003.
// Account A2003 belongs to Customer C1001 in our sample data.
//
// IMPORTANT:
// In a real banking system, the beneficiary should only be linked
// to an internal GlobalBank account after the bank has confidently
// resolved the beneficiary details to that account.

MATCH (b1:Beneficiary {beneficiaryId: 'B5001'})
MATCH (a3:Account {accountId: 'A2003'})

MERGE (b1)-[:POINTS_TO]->(a3);