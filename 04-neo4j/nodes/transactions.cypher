// ============================================================
// TRANSACTIONS
// ============================================================

MERGE (transaction1:Transaction {
    transactionId: 'T3001'
})
SET transaction1.amount = 1000.00,
    transaction1.currency = 'GBP',
    transaction1.transactionType = 'Credit',
    transaction1.status = 'Completed',
    transaction1.channel = 'BankTransfer';

MERGE (transaction2:Transaction {
    transactionId: 'T3002'
})
SET transaction2.amount = 250.00,
    transaction2.currency = 'GBP',
    transaction2.transactionType = 'Debit',
    transaction2.status = 'Completed',
    transaction2.channel = 'MobileApp';

MERGE (transaction3:Transaction {
    transactionId: 'T3003'
})
SET transaction3.amount = 500.00,
    transaction3.currency = 'GBP',
    transaction3.transactionType = 'Debit',
    transaction3.status = 'Completed',
    transaction3.channel = 'MobileApp';

MERGE (transaction4:Transaction {
    transactionId: 'T3004'
})
SET transaction4.amount = 3000.00,
    transaction4.currency = 'GBP',
    transaction4.transactionType = 'Credit',
    transaction4.status = 'Completed',
    transaction4.channel = 'BankTransfer';

MERGE (transaction5:Transaction {
    transactionId: 'T3005'
})
SET transaction5.amount = 1200.00,
    transaction5.currency = 'GBP',
    transaction5.transactionType = 'Debit',
    transaction5.status = 'Completed',
    transaction5.channel = 'OnlineBanking';

MERGE (transaction6:Transaction {
    transactionId: 'T3006'
})
SET transaction6.amount = 2000.00,
    transaction6.currency = 'GBP',
    transaction6.transactionType = 'Credit',
    transaction6.status = 'Completed',
    transaction6.channel = 'BankTransfer';


// High-value suspicious transaction
MERGE (transaction7:Transaction {
    transactionId: 'T3007'
})
SET transaction7.amount = 20000.00,
    transaction7.currency = 'GBP',
    transaction7.transactionType = 'Debit',
    transaction7.status = 'Completed',
    transaction7.channel = 'BankTransfer';


// ============================================================
// ACCOUNT -> TRANSACTION
// ============================================================

MATCH (account:Account {accountId: 'A2001'})
MATCH (transaction:Transaction {transactionId: 'T3001'})
MERGE (account)-[:HAS_TRANSACTION]->(transaction);

MATCH (account:Account {accountId: 'A2001'})
MATCH (transaction:Transaction {transactionId: 'T3002'})
MERGE (account)-[:HAS_TRANSACTION]->(transaction);

MATCH (account:Account {accountId: 'A2001'})
MATCH (transaction:Transaction {transactionId: 'T3003'})
MERGE (account)-[:HAS_TRANSACTION]->(transaction);

MATCH (account:Account {accountId: 'A2002'})
MATCH (transaction:Transaction {transactionId: 'T3004'})
MERGE (account)-[:HAS_TRANSACTION]->(transaction);

MATCH (account:Account {accountId: 'A2002'})
MATCH (transaction:Transaction {transactionId: 'T3005'})
MERGE (account)-[:HAS_TRANSACTION]->(transaction);

MATCH (account:Account {accountId: 'A2003'})
MATCH (transaction:Transaction {transactionId: 'T3006'})
MERGE (account)-[:HAS_TRANSACTION]->(transaction);

MATCH (account:Account {accountId: 'A2001'})
MATCH (transaction:Transaction {transactionId: 'T3007'})
MERGE (account)-[:HAS_TRANSACTION]->(transaction);


// ============================================================
// TRANSACTION -> BENEFICIARY
// ============================================================

// Debit transactions going to beneficiary B5001
MATCH (transaction:Transaction)
WHERE transaction.transactionId IN [
    'T3002',
    'T3003',
    'T3005',
    'T3007'
]
MATCH (beneficiary:Beneficiary {
    beneficiaryId: 'B5001'
})
MERGE (transaction)-[:TO]->(beneficiary);