// ============================================================
// FRAUD RULE 2: SHARED DEVICE
// ============================================================
//
// Business Rule:
// If multiple customers use the same device,
// create a FraudAlert.
//
// ============================================================


// ------------------------------------------------------------
// STEP 1: DETECT SHARED DEVICES
// ------------------------------------------------------------

MATCH (customer:Customer)-[:USES]->(device:Device)
WITH device, collect(customer) AS customers
WHERE size(customers) > 1

RETURN
    device.deviceId AS deviceId,
    [customer IN customers | customer.customerId] AS customers;


// ------------------------------------------------------------
// STEP 2: CREATE FRAUD ALERT
// ------------------------------------------------------------

MATCH (device:Device)<-[:USES]-(customer:Customer)

WITH device,
     collect(DISTINCT customer) AS customers

WHERE size(customers) > 1

MERGE (alert:FraudAlert {
    alertId: 'FRAUD-DEVICE-' + device.deviceId
})
SET alert.alertType = 'Shared Device',
    alert.reason = 'Multiple customers are associated with the same device',
    alert.severity = 'High',
    alert.status = 'Open',
    alert.createdAt = datetime()

MERGE (alert)-[:INVOLVES_DEVICE]->(device)

WITH alert, device, customers

UNWIND customers AS customer

MATCH (customer)-[:HAS_SESSION]->(session:LoginSession)
MATCH (session)-[:ON_DEVICE]->(device)

MERGE (alert)-[:INVOLVES_LOGIN_SESSION]->(session)

RETURN
    alert.alertId AS alertId,
    device.deviceId AS deviceId,
    collect(DISTINCT customer.customerId) AS customers;