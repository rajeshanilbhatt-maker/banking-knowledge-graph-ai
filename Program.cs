using BankingFraudAI.Services;

Console.WriteLine(
    "==========================================");

Console.WriteLine(
    " Banking Knowledge Graph AI");

Console.WriteLine(
    " Natural Language -> Cypher -> Neo4j");

Console.WriteLine(
    "==========================================");

Console.WriteLine();

var neo4jUri =
    Environment.GetEnvironmentVariable(
        "NEO4J_URI")
    ?? "bolt://127.0.0.1:7687";

var neo4jUsername =
    Environment.GetEnvironmentVariable(
        "NEO4J_USERNAME")
    ?? "neo4j";

// var neo4jPassword =Environment.GetEnvironmentVariable(
//         "NEO4J_PASSWORD");

        var neo4jPassword ="12345678";

if (string.IsNullOrWhiteSpace(
        neo4jPassword))
{
    Console.WriteLine(
        "ERROR: NEO4J_PASSWORD is not configured.");

    Console.WriteLine();

    Console.WriteLine(
        "Run:");

    Console.WriteLine(
        "export NEO4J_PASSWORD=\"your-password\"");

    return;
}

try
{
    await using var neo4j =
        new Neo4jService(
            neo4jUri,
            neo4jUsername,
            neo4jPassword);

    var cypherGenerator =
        new CypherGenerationService();

    var cypherExecutor =
        new CypherExecutionService(
            neo4j);

    Console.WriteLine(
        "Checking Neo4j connection...");

    var connectionTest =
        await neo4j.ExecuteReadAsync(
            """
            RETURN
                'Neo4j connection successful'
                AS message
            """);

    Console.WriteLine(
        connectionTest[0]["message"]);

    Console.WriteLine();

    Console.WriteLine(
        "LLM model: " +
        (Environment.GetEnvironmentVariable(
            "OLLAMA_LLM_MODEL")
        ?? "llama3.2"));

    Console.WriteLine();

    Console.Write(
        "Enter your investigation question: ");

    var question =
        Console.ReadLine();

    if (string.IsNullOrWhiteSpace(
            question))
    {
        Console.WriteLine(
            "Question cannot be empty.");

        return;
    }

    Console.WriteLine();

    Console.WriteLine(
        "Generating Cypher using LLaMA...");

    var cypher =
        await cypherGenerator
            .GenerateCypherAsync(
                question);

    Console.WriteLine();

    Console.WriteLine(
        "==========================================");

    Console.WriteLine(
        " GENERATED CYPHER");

    Console.WriteLine(
        "==========================================");

    Console.WriteLine();

    Console.WriteLine(cypher);

    Console.WriteLine();

    Console.WriteLine(
        "Executing Cypher against Neo4j...");

    var results =
        await cypherExecutor
            .ExecuteAsync(cypher);

    Console.WriteLine();

    Console.WriteLine(
        "==========================================");

    Console.WriteLine(
        " NEO4J RESULTS");

    Console.WriteLine(
        "==========================================");

    if (results.Count == 0)
    {
        Console.WriteLine(
            "No records returned.");
    }
    else
    {
        foreach (var row in results)
        {
            Console.WriteLine();

            foreach (var item in row)
            {
                Console.WriteLine(
                    $"{item.Key}: " +
                    $"{FormatNeo4jValue(item.Value)}");
            }
        }
    }

    Console.WriteLine();

    Console.WriteLine(
        "==========================================");

    Console.WriteLine(
        " Investigation completed.");

    Console.WriteLine(
        "==========================================");
}
catch (Exception ex)
{
    Console.WriteLine();

    Console.WriteLine(
        "==========================================");

    Console.WriteLine(
        " ERROR");

    Console.WriteLine(
        "==========================================");

    Console.WriteLine();

    Console.WriteLine(
        ex.Message);
}

static string FormatNeo4jValue(
    object? value)
{
    if (value is null)
    {
        return "null";
    }

    if (value is
            System.Collections.IEnumerable enumerable &&
        value is not string)
    {
        var items =
            enumerable
                .Cast<object?>()
                .Select(
                    FormatNeo4jValue);

        return
            $"[{string.Join(", ", items)}]";
    }

    return value.ToString()
        ?? string.Empty;
}