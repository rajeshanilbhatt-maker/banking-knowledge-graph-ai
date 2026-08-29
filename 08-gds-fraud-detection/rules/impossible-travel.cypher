// ============================================================
// FRAUD RULE 3: IMPOSSIBLE TRAVEL
// ============================================================
//
// Business Rule:
// Same customer logs in from different countries
// within an unrealistically short period.
//
// ============================================================

MATCH (customer:Customer)-[:HAS_SESSION]->(session1:LoginSession)
MATCH (customer)-[:HAS_SESSION]->(session2:LoginSession)

WHERE session1.loginTime < session2.loginTime
  AND session1.country <> session2.country

WITH customer,
     session1,
     session2,
     duration.between(
         session1.loginTime,
         session2.loginTime
     ) AS timeDifference

WHERE timeDifference.minutes < 60

RETURN
    customer.customerId AS customerId,
    session1.sessionId AS firstSession,
    session1.country AS firstCountry,
    session2.sessionId AS secondSession,
    session2.country AS secondCountry,
    timeDifference;