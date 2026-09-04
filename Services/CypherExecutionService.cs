namespace BankingFraudAI.Services;

public class CypherExecutionService
{
    private readonly Neo4jService _neo4jService;

    public CypherExecutionService(
        Neo4jService neo4jService)
    {
        _neo4jService =
            neo4jService;
    }

    public async Task<
        List<Dictionary<string, object>>>
        ExecuteAsync(
            string cypher)
    {
        if (string.IsNullOrWhiteSpace(cypher))
        {
            throw new ArgumentException(
                "Cypher query cannot be empty.",
                nameof(cypher));
        }

        ValidateReadOnlyQuery(cypher);

        return await _neo4jService
            .ExecuteReadAsync(cypher);
    }

    private static void ValidateReadOnlyQuery(
        string cypher)
    {
        var upper =
            cypher
                .Trim()
                .ToUpperInvariant();

        var forbiddenKeywords =
            new[]
            {
                "CREATE ",
                "MERGE ",
                "DELETE ",
                "DETACH DELETE",
                "SET ",
                "REMOVE ",
                "DROP ",
                "LOAD CSV"
            };

        foreach (var keyword in
                 forbiddenKeywords)
        {
            if (upper.Contains(keyword))
            {
                throw new InvalidOperationException(
                    $"Generated Cypher contains " +
                    $"forbidden write operation: {keyword.Trim()}");
            }
        }
    }
}