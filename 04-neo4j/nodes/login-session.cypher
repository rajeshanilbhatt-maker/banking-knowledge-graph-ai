// ============================================================
// LOGIN SESSIONS
// ============================================================

MERGE (session1:LoginSession {
    sessionId: 'S9001'
})
SET session1.country = 'UK',
    session1.city = 'London',
    session1.channel = 'MobileApp';

MERGE (session2:LoginSession {
    sessionId: 'S9002'
})
SET session2.country = 'US',
    session2.city = 'New York',
    session2.channel = 'MobileApp';

MERGE (session3:LoginSession {
    sessionId: 'S9003'
})
SET session3.country = 'UK',
    session3.city = 'London',
    session3.channel = 'OnlineBanking';

MERGE (session4:LoginSession {
    sessionId: 'S9004'
})
SET session4.country = 'UK',
    session4.city = 'Manchester',
    session4.channel = 'MobileApp';


// ============================================================
// CUSTOMER -> LOGIN SESSION
// ============================================================

// John -> S9001
MATCH (john:Customer {customerId: 'C1001'})
MATCH (session:LoginSession {sessionId: 'S9001'})
MERGE (john)-[:HAS_SESSION]->(session);

// Sarah -> S9002
MATCH (sarah:Customer {customerId: 'C1002'})
MATCH (session:LoginSession {sessionId: 'S9002'})
MERGE (sarah)-[:HAS_SESSION]->(session);

// John -> S9003
MATCH (john:Customer {customerId: 'C1001'})
MATCH (session:LoginSession {sessionId: 'S9003'})
MERGE (john)-[:HAS_SESSION]->(session);

// Sarah -> S9004
MATCH (sarah:Customer {customerId: 'C1002'})
MATCH (session:LoginSession {sessionId: 'S9004'})
MERGE (sarah)-[:HAS_SESSION]->(session);


// ============================================================
// LOGIN SESSION -> DEVICE
// ============================================================

// John's session S9001 uses D7001
MATCH (session:LoginSession {sessionId: 'S9001'})
MATCH (device:Device {deviceId: 'D7001'})
MERGE (session)-[:ON_DEVICE]->(device);

// Sarah's session S9002 also uses D7001
// This is the suspicious shared-device scenario.
MATCH (session:LoginSession {sessionId: 'S9002'})
MATCH (device:Device {deviceId: 'D7001'})
MERGE (session)-[:ON_DEVICE]->(device);

// John's online banking session uses D7002
MATCH (session:LoginSession {sessionId: 'S9003'})
MATCH (device:Device {deviceId: 'D7002'})
MERGE (session)-[:ON_DEVICE]->(device);

// Sarah's session uses D7003
MATCH (session:LoginSession {sessionId: 'S9004'})
MATCH (device:Device {deviceId: 'D7003'})
MERGE (session)-[:ON_DEVICE]->(device);


// ============================================================
// LOGIN SESSION TIMESTAMPS
// ============================================================

MATCH (session:LoginSession {sessionId: 'S9001'})
SET session.loginTime = datetime('2026-08-29T10:00:00Z');

MATCH (session:LoginSession {sessionId: 'S9002'})
SET session.loginTime = datetime('2026-08-29T10:05:00Z');

MATCH (session:LoginSession {sessionId: 'S9003'})
SET session.loginTime = datetime('2026-08-29T11:00:00Z');

MATCH (session:LoginSession {sessionId: 'S9004'})
SET session.loginTime = datetime('2026-08-29T11:30:00Z');