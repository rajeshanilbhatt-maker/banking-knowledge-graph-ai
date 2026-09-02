using BankingFraudAI.Services;

Console.WriteLine(
    "==========================================");

Console.WriteLine(
    " Banking Knowledge Graph AI");

Console.WriteLine(
    " GraphRAG Investigation Prototype");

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

var neo4jPassword ="NEO4J_PASSWORD";

if (string.IsNullOrWhiteSpace(
        neo4jPassword))
{
    Console.WriteLine(
        "ERROR: NEO4J_PASSWORD is not configured.");

    Console.WriteLine();

    Console.WriteLine(
        "Set the environment variable before " +
        "running the application.");

    Console.WriteLine();

    Console.WriteLine(
        "Example:");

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

    var embeddingService =
        new EmbeddingService();

    var fraudInvestigationService =
        new FraudInvestigationService(
            neo4j);

    var graphRagService =
        new GraphRagService(
            neo4j,
            embeddingService,
            fraudInvestigationService);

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
        "Creating FraudDocument embedding...");

    await graphRagService
        .CreateDocumentEmbeddingAsync(
            "DOC-FC8001-001");

    Console.WriteLine(
        "Document embedding created successfully.");

    Console.WriteLine();

    Console.WriteLine(
        "Ollama embedding model: nomic-embed-text");

    Console.WriteLine(
        "Neo4j vector index: fraud_document_embeddings");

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
        "Retrieving GraphRAG context...");

    var result =
        await graphRagService
            .RetrieveGraphRagContextAsync(
                question);

    Console.WriteLine();

    Console.WriteLine(
        "==========================================");

    Console.WriteLine(
        " VECTOR SEARCH RESULTS");

    Console.WriteLine(
        "==========================================");

    if (result.Documents.Count == 0)
    {
        Console.WriteLine(
            "No relevant documents found.");
    }

    foreach (var document in result.Documents)
    {
        Console.WriteLine();

        Console.WriteLine(
            $"Document : " +
            $"{document["documentId"]}");

        Console.WriteLine(
            $"Title    : " +
            $"{document["title"]}");

        Console.WriteLine(
            $"Case     : " +
            $"{document["caseId"]}");

        Console.WriteLine(
            $"Score    : " +
            $"{document["score"]}");

        Console.WriteLine(
            $"Content  : " +
            $"{document["content"]}");
    }

    Console.WriteLine();

    Console.WriteLine(
        "==========================================");

    Console.WriteLine(
        " GRAPH EVIDENCE");

    Console.WriteLine(
        "==========================================");

    if (result.GraphEvidence.Count == 0)
    {
        Console.WriteLine(
            "No graph evidence found.");
    }

    foreach (var evidence in
             result.GraphEvidence)
    {
        Console.WriteLine();

        foreach (var item in evidence)
        {
            Console.WriteLine(
                $"{item.Key}: " +
                $"{FormatNeo4jValue(item.Value)}");
        }
    }

    Console.WriteLine();

    Console.WriteLine(
        "==========================================");

    Console.WriteLine(
        " GraphRAG retrieval completed.");

    Console.WriteLine(
        "==========================================");
}
catch (Exception ex)
{
    Console.WriteLine();

    Console.WriteLine(
        "ERROR");

    Console.WriteLine(
        ex.Message);

    Console.WriteLine();

    Console.WriteLine(
        "Check that:");

    Console.WriteLine(
        "1. Neo4j is running.");

    Console.WriteLine(
        "2. Ollama is running.");

    Console.WriteLine(
        "3. nomic-embed-text is installed.");

    Console.WriteLine(
        "4. The FraudDocument exists.");

    Console.WriteLine(
        "5. The Neo4j vector index exists.");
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