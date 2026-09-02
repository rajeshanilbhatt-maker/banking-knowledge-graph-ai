namespace BankingFraudAI.Services;

public class FraudInvestigationService
{
    private readonly Neo4jService _neo4jService;

    public FraudInvestigationService(
        Neo4jService neo4jService)
    {
        _neo4jService =
            neo4jService;
    }

    public async Task<
        IReadOnlyList<
            IReadOnlyDictionary<string, object>>>
        GetCustomerFraudEvidenceAsync(
            string customerId)
    {
        const string cypher = """
            MATCH (c:Customer {
                customerId: $customerId
            })

            OPTIONAL MATCH (c)-[:USES]->(d:Device)

            OPTIONAL MATCH (c)-[:OWNS]->(a:Account)

            OPTIONAL MATCH (c)-[:HAS_KYC]->(k:KYC)

            OPTIONAL MATCH (a)-[:HAS_TRANSACTION]->(t:Transaction)

            OPTIONAL MATCH (d)<-[:USES]-(sharedCustomer:Customer)
                WHERE sharedCustomer.customerId <> c.customerId

            OPTIONAL MATCH (d)<-[:INVOLVES_DEVICE]-(fa:FraudAlert)

            OPTIONAL MATCH (fa)<-[:HAS_ALERT]-(fc:FraudCase)

            RETURN
                c.customerId AS customerId,
                c.name AS customerName,

                collect(DISTINCT d.deviceId)
                    AS devices,

                collect(DISTINCT a.accountId)
                    AS accounts,

                collect(DISTINCT k.verificationStatus)
                    AS kycStatus,

                collect(DISTINCT t.transactionId)
                    AS transactions,

                collect(DISTINCT sharedCustomer.customerId)
                    AS sharedDeviceCustomers,

                collect(DISTINCT sharedCustomer.name)
                    AS sharedDeviceCustomerNames,

                collect(DISTINCT fa.alertId)
                    AS fraudAlerts,

                collect(DISTINCT fc.caseId)
                    AS fraudCases
            """;

        var parameters =
            new Dictionary<string, object>
            {
                ["customerId"] =
                    customerId
            };

        return await _neo4jService
            .ExecuteReadAsync(
                cypher,
                parameters);
    }
}