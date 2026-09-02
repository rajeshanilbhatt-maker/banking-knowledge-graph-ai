// ============================================================
// LOGIN + SHARED DEVICE FRAUD DETECTION
// ============================================================

// Input
// customerId = C1002
// deviceId   = D7001

MATCH (customer:Customer {customerId: $customerId})
MATCH (device:Device {deviceId: $deviceId})

// ------------------------------------------------------------
// 1. Create Login Session
// ------------------------------------------------------------

CREATE (session:LoginSession {
    sessionId: $sessionId,
    loginTime: datetime(),
    ipAddress: $ipAddress,
    country: $country,
    status: 'Active'
})

CREATE (device)-[:HAS_LOGIN_SESSION]->(session)

// ------------------------------------------------------------
// 2. Create Customer -> Device relationship if required
// ------------------------------------------------------------

MERGE (customer)-[:USES]->(device)

// ------------------------------------------------------------
// 3. Check whether another customer already uses this device
// ------------------------------------------------------------

OPTIONAL MATCH (otherCustomer:Customer)-[:USES]->(device)
WHERE otherCustomer.customerId <> customer.customerId

WITH customer,
     device,
     session,
     collect(DISTINCT otherCustomer) AS otherCustomers

// ------------------------------------------------------------
// 4. Return login information and detected customers
// ------------------------------------------------------------

RETURN
    customer.customerId AS customerId,
    customer.name AS customerName,
    device.deviceId AS deviceId,
    session.sessionId AS sessionId,
    [c IN otherCustomers | c.customerId] AS otherCustomers;