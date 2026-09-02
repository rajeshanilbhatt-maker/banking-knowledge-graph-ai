namespace BankingFraudAI.Services;

public class GraphRagService
{
    private readonly Neo4jService _neo4jService;

    private readonly EmbeddingService
        _embeddingService;

    private readonly FraudInvestigationService
        _fraudInvestigationService;

    public GraphRagService(
        Neo4jService neo4jService,
        EmbeddingService embeddingService,
        FraudInvestigationService
            fraudInvestigationService)
    {
        _neo4jService =
            neo4jService;

        _embeddingService =
            embeddingService;

        _fraudInvestigationService =
            fraudInvestigationService;
    }

    public async Task CreateDocumentEmbeddingAsync(
        string documentId)
    {
        const string readCypher = """
            MATCH (
                d:FraudDocument {
                    documentId: $documentId
                }
            )

            RETURN
                d.documentId AS documentId,
                d.content AS content
            """;

        var parameters =
            new Dictionary<string, object>
            {
                ["documentId"] =
                    documentId
            };

        var documents =
            await _neo4jService
                .ExecuteReadAsync(
                    readCypher,
                    parameters);

        if (documents.Count == 0)
        {
            throw new InvalidOperationException(
                $"FraudDocument '{documentId}' " +
                "was not found in Neo4j.");
        }

        var document =
            documents[0];

        var content =
            document["content"]?.ToString();

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new InvalidOperationException(
                $"FraudDocument '{documentId}' " +
                "has no content.");
        }

        var embedding =
            await _embeddingService
                .GenerateEmbeddingAsync(
                    content);

        const string writeCypher = """
            MATCH (
                d:FraudDocument {
                    documentId: $documentId
                }
            )

            SET d.embedding = $embedding
            """;

        var writeParameters =
            new Dictionary<string, object>
            {
                ["documentId"] =
                    documentId,

                ["embedding"] =
                    embedding
            };

        await _neo4jService
            .ExecuteWriteAsync(
                writeCypher,
                writeParameters);
    }

    public async Task<
        List<Dictionary<string, object>>>
        SearchDocumentsAsync(
            string question,
            int topK = 3)
    {
        var questionEmbedding =
            await _embeddingService
                .GenerateEmbeddingAsync(
                    question);

        const string cypher = """
            CALL db.index.vector.queryNodes(
                'fraud_document_embeddings',
                $topK,
                $embedding
            )
            YIELD node, score

            RETURN
                node.documentId AS documentId,
                node.title AS title,
                node.content AS content,
                node.caseId AS caseId,
                score

            ORDER BY score DESC
            """;

        var parameters =
            new Dictionary<string, object>
            {
                ["topK"] =
                    topK,

                ["embedding"] =
                    questionEmbedding
            };

        return await _neo4jService
            .ExecuteReadAsync(
                cypher,
                parameters);
    }

    public async Task<GraphRagResult>
        RetrieveGraphRagContextAsync(
            string question)
    {
        var documents =
            await SearchDocumentsAsync(
                question,
                topK: 3);

        if (documents.Count == 0)
        {
            return new GraphRagResult
            {
                Question =
                    question,

                Documents =
                    documents,

                GraphEvidence = []
            };
        }

        var caseIds =
            documents
                .Select(d =>
                    d.TryGetValue(
                        "caseId",
                        out var value)
                        ? value?.ToString()
                        : null)
                .Where(id =>
                    !string.IsNullOrWhiteSpace(id))
                .Distinct()
                .ToList();

        if (caseIds.Count == 0)
        {
            return new GraphRagResult
            {
                Question =
                    question,

                Documents =
                    documents,

                GraphEvidence = []
            };
        }

        const string customerCypher = """
            MATCH (fc:FraudCase)

            WHERE fc.caseId IN $caseIds

            MATCH (fc)-[:HAS_ALERT]->(fa:FraudAlert)

            MATCH (fa)-[:INVOLVES_DEVICE]->(d:Device)

            MATCH (c:Customer)-[:USES]->(d)

            RETURN DISTINCT
                c.customerId AS customerId
            """;

        var customerParameters =
            new Dictionary<string, object>
            {
                ["caseIds"] =
                    caseIds
            };

        var customers =
            await _neo4jService
                .ExecuteReadAsync(
                    customerCypher,
                    customerParameters);

        var graphEvidence =
            new List<
                IReadOnlyDictionary<
                    string,
                    object>>();

        foreach (var customer in customers)
        {
            if (!customer.TryGetValue(
                    "customerId",
                    out var customerIdValue))
            {
                continue;
            }

            var customerId =
                customerIdValue?.ToString();

            if (string.IsNullOrWhiteSpace(
                    customerId))
            {
                continue;
            }

            var evidence =
                await _fraudInvestigationService
                    .GetCustomerFraudEvidenceAsync(
                        customerId);

            graphEvidence.AddRange(
                evidence);
        }

        return new GraphRagResult
        {
            Question =
                question,

            Documents =
                documents,

            GraphEvidence =
                graphEvidence
        };
    }
}

public class GraphRagResult
{
    public string Question { get; set; }
        = string.Empty;

    public List<
        Dictionary<string, object>>
        Documents { get; set; }
        = [];

    public List<
        IReadOnlyDictionary<
            string,
            object>>
        GraphEvidence { get; set; }
        = [];
}