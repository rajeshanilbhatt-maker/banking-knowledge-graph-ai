// ============================================================
// DEVICES
// ============================================================

MERGE (device1:Device {
    deviceId: 'D7001'
})
SET device1.deviceType = 'Mobile',
    device1.operatingSystem = 'iOS',
    device1.status = 'Active';

MERGE (device2:Device {
    deviceId: 'D7002'
})
SET device2.deviceType = 'Laptop',
    device2.operatingSystem = 'Windows',
    device2.status = 'Active';

MERGE (device3:Device {
    deviceId: 'D7003'
})
SET device3.deviceType = 'Mobile',
    device3.operatingSystem = 'Android',
    device3.status = 'Active';


// ============================================================
// CUSTOMER -> DEVICE
// ============================================================

// John uses D7001
MATCH (john:Customer {customerId: 'C1001'})
MATCH (device:Device {deviceId: 'D7001'})
MERGE (john)-[:USES]->(device);

// John also uses D7002
MATCH (john:Customer {customerId: 'C1001'})
MATCH (device:Device {deviceId: 'D7002'})
MERGE (john)-[:USES]->(device);

// Sarah also uses D7001
// This shared device is important for fraud detection.
MATCH (sarah:Customer {customerId: 'C1002'})
MATCH (device:Device {deviceId: 'D7001'})
MERGE (sarah)-[:USES]->(device);

// Sarah also uses D7003
MATCH (sarah:Customer {customerId: 'C1002'})
MATCH (device:Device {deviceId: 'D7003'})
MERGE (sarah)-[:USES]->(device);