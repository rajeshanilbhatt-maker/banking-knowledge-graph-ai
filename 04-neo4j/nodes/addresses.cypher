// ============================================================
// GlobalBank - Address Nodes and Relationships
// ============================================================

// Address for Customer C1001
MERGE (a1:Address {
    addressId: 'A5001'
})
SET a1.addressLine1 = '10 High Street',
    a1.addressLine2 = '',
    a1.city = 'London',
    a1.postcode = 'SW1A 1AA',
    a1.country = 'UK';


// Address for Customer C1002
MERGE (a2:Address {
    addressId: 'A5002'
})
SET a2.addressLine1 = '25 Manchester Road',
    a2.addressLine2 = '',
    a2.city = 'Manchester',
    a2.postcode = 'M1 1AA',
    a2.country = 'UK';


// Address for Customer C1003
MERGE (a3:Address {
    addressId: 'A5003'
})
SET a3.addressLine1 = '15 High Street',
    a3.addressLine2 = '',
    a3.city = 'Birmingham',
    a3.postcode = 'B1 1AA',
    a3.country = 'UK';


// ------------------------------------------------------------
// Customer -> Address relationships
// ------------------------------------------------------------

// Customer C1001
MATCH (c1:Customer {customerId: 'C1001'})
MATCH (a1:Address {addressId: 'A5001'})
MERGE (c1)-[:HAS_ADDRESS]->(a1);


// Customer C1002
MATCH (c2:Customer {customerId: 'C1002'})
MATCH (a2:Address {addressId: 'A5002'})
MERGE (c2)-[:HAS_ADDRESS]->(a2);


// Customer C1003
MATCH (c3:Customer {customerId: 'C1003'})
MATCH (a3:Address {addressId: 'A5003'})
MERGE (c3)-[:HAS_ADDRESS]->(a3);