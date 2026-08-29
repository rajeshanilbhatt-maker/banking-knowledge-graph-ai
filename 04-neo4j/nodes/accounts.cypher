// ============================================================
// GlobalBank - Account Nodes
// ============================================================

MATCH (c1:Customer {customerId: 'C1001'})
MERGE (a1:Account {
    accountId: 'A2001'
})
SET a1.accountNumber = '12345678',
    a1.accountType = 'Current',
    a1.currency = 'GBP',
    a1.status = 'Active',
    a1.balance = 5000.00,
    a1.openDate = date('2024-01-15')
MERGE (c1)-[:OWNS]->(a1);


MATCH (c2:Customer {customerId: 'C1002'})
MERGE (a2:Account {
    accountId: 'A2002'
})
SET a2.accountNumber = '23456789',
    a2.accountType = 'Current',
    a2.currency = 'GBP',
    a2.status = 'Active',
    a2.balance = 7500.00,
    a2.openDate = date('2023-06-10')
MERGE (c2)-[:OWNS]->(a2);


MATCH (c1:Customer {customerId: 'C1001'})
MERGE (a3:Account {
    accountId: 'A2003'
})
SET a3.accountNumber = '34567890',
    a3.accountType = 'Savings',
    a3.currency = 'GBP',
    a3.status = 'Active',
    a3.balance = 12000.00,
    a3.openDate = date('2025-03-20')
MERGE (c1)-[:OWNS]->(a3);