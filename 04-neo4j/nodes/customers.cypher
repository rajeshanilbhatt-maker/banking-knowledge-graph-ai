// ============================================================
// GlobalBank - Customer Nodes
// ============================================================

// We're using MERGE because later our API/ingestion process may run repeatedly. We don't want the same customer created twice.
MERGE (c1:Customer {
    customerId: 'C1001'
})
SET c1.name = 'John Smith',
    c1.email = 'john.smith@example.com',
    c1.phone = '+447000111111',
    c1.status = 'Active',
    c1.dateOfBirth = date('1985-04-15');

MERGE (c2:Customer {
    customerId: 'C1002'
})
SET c2.name = 'Sarah Johnson',
    c2.email = 'sarah.johnson@example.com',
    c2.phone = '+447000222222',
    c2.status = 'Active',
    c2.dateOfBirth = date('1990-09-21');

MERGE (c3:Customer {
    customerId: 'C1003'
})
SET c3.name = 'Michael Brown',
    c3.email = 'michael.brown@example.com',
    c3.phone = '+447000333333',
    c3.status = 'Active',
    c3.dateOfBirth = date('1978-12-02');