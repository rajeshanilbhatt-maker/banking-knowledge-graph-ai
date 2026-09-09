using BankingFraudAI.Models;
using BankingFraudAI.Services;

var neo4jUri =
    Environment.GetEnvironmentVariable("NEO4J_URI")
    ?? "bolt://127.0.0.1:7687";

var neo4jUsername =
    Environment.GetEnvironmentVariable("NEO4J_USERNAME")
    ?? "neo4j";

var neo4jPassword =
    Environment.GetEnvironmentVariable("NEO4J_PASSWORD");

await using var neo4j =
    new Neo4jService(
        neo4jUri,
        neo4jUsername,
        neo4jPassword);

var cypherGenerator =
    new CypherGenerationService();

var conversationHistory =
    new ConversationHistoryService();

var tokenUsageService =
    new TokenUsageService();

var cypherExecutor =
    new CypherExecutionService(neo4j);

var resultAnsweringService =
    new ResultAnsweringService();

var questionIntentService =
    new QuestionIntentService();

Console.WriteLine("==========================================");
Console.WriteLine(" BANKING FRAUD AI");
Console.WriteLine("==========================================");
Console.WriteLine("Type your investigation question.");
Console.WriteLine("Type 'clear' to clear conversation history.");
Console.WriteLine("Type 'exit' to close the application.");
Console.WriteLine();

try
{
    var connectionResult =
        await neo4j.ExecuteReadAsync(
            """
            RETURN 'Neo4j connection successful' AS message
            """);

    Console.WriteLine(
        connectionResult.First()["message"]);

    Console.WriteLine();

    Console.WriteLine(
        "LLM model: " +
        (
            Environment.GetEnvironmentVariable(
                "OLLAMA_LLM_MODEL")
            ?? "llama3.2"));

    Console.WriteLine();

    while (true)
    {
        Console.WriteLine();
        Console.Write(
            "Enter your investigation question: ");

        var question =
            Console.ReadLine();

        if (string.Equals(
                question?.Trim(),
                "exit",
                StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine();
            Console.WriteLine(
                "Closing application...");

            tokenUsageService.PrintSummary();

            break;
        }

        if (string.Equals(
                question?.Trim(),
                "clear",
                StringComparison.OrdinalIgnoreCase))
        {
            conversationHistory.Clear();

            Console.WriteLine();
            Console.WriteLine(
                "Conversation history cleared.");

            continue;
        }

        if (string.IsNullOrWhiteSpace(question))
        {
            Console.WriteLine();
            Console.WriteLine(
                "Question cannot be empty.");

            continue;
        }

        var currentQuestion =
            question.Trim();

        try
        {
            // ==========================================
            // HANDLE PENDING CLARIFICATION
            // ==========================================

            var questionForGeneration =
                currentQuestion;

            if (conversationHistory.PendingClarification
                is not null)
            {
                var pending =
                    conversationHistory.PendingClarification;

                questionForGeneration =
                    $"""
                    Original question:
                    {pending.OriginalQuestion}

                    Clarification answer:
                    {currentQuestion}

                    Generate the final Cypher query.

                    Important:
                    - Treat this as a generic customer-ranking question.
                    - Do not reuse a customer identifier from previous history.
                    - Do not invent C1001 or any other identifier.
                    - For "most accounts", count Account nodes connected
                    through Customer -[:OWNS]-> Account.
                    - Return only the Cypher query.
                    """;

                conversationHistory.ClearPendingClarification();
            }
            else
            {
                // ==========================================
                // DETERMINISTIC AMBIGUITY CHECK
                // ==========================================

                if (questionIntentService
                    .RequiresCustomerRankingClarification(
                        currentQuestion))
                {
                    var clarification =
                        questionIntentService
                            .BuildCustomerRankingClarification();

                    Console.WriteLine();
                    Console.WriteLine("AI:");
                    Console.WriteLine(clarification);

                    conversationHistory
                        .SetPendingClarification(
                            currentQuestion,
                            clarification);

                    conversationHistory.AddUserMessage(
                        currentQuestion);

                    conversationHistory.AddAssistantMessage(
                        clarification);

                    continue;
                }
            }

            // ==========================================
            // GET RECENT CONVERSATION HISTORY
            // ==========================================

            var recentHistory =
                conversationHistory
                    .GetRecentMessages();

            // ==========================================
            // GENERATE CYPHER
            // ==========================================

            Console.WriteLine();
            Console.WriteLine(
                "Generating Cypher using LLaMA...");

            var generationResult =
                await cypherGenerator
                    .GenerateCypherAsync(
                        questionForGeneration,
                        recentHistory);

            var cypher =
                generationResult.Cypher;
            if (cypher.StartsWith(
                    "CLARIFICATION_REQUIRED:",
                    StringComparison.OrdinalIgnoreCase))
            {
                var clarification =
                    cypher[
                        "CLARIFICATION_REQUIRED:".Length..]
                    .Trim();

                Console.WriteLine();
                Console.WriteLine("AI:");
                Console.WriteLine(clarification);

                conversationHistory.SetPendingClarification(
                    currentQuestion,
                    clarification);

                conversationHistory.AddUserMessage(
                    currentQuestion);

                conversationHistory.AddAssistantMessage(
                    clarification);

                continue;
            }

            if (cypher.StartsWith(
                    "QUESTION_UNCLEAR:",
                    StringComparison.OrdinalIgnoreCase))
            {
                var unclearMessage =
                    cypher[
                        "QUESTION_UNCLEAR:".Length..]
                    .Trim();

                Console.WriteLine();
                Console.WriteLine("AI:");
                Console.WriteLine(unclearMessage);

                conversationHistory.AddUserMessage(
                    currentQuestion);

                conversationHistory.AddAssistantMessage(
                    unclearMessage);

                continue;
            }
            // ==========================================
            // RECORD TOKEN USAGE
            // ==========================================

            tokenUsageService.Add(
                recentHistory.Count,
                generationResult.InputTokens,
                generationResult.OutputTokens);

            // ==========================================
            // HANDLE CLARIFICATION
            // ==========================================

            if (cypher.StartsWith(
                    "CLARIFICATION_REQUIRED:",
                    StringComparison.OrdinalIgnoreCase))
            {
                var clarification =
                    cypher[
                        "CLARIFICATION_REQUIRED:".Length..]
                    .Trim();

                Console.WriteLine();
                Console.WriteLine("AI:");
                Console.WriteLine(clarification);

                conversationHistory
                    .SetPendingClarification(
                        currentQuestion,
                        clarification);

                conversationHistory.AddUserMessage(
                    currentQuestion);

                conversationHistory.AddAssistantMessage(
                    clarification);

                continue;
            }

            // ==========================================
            // HANDLE UNCLEAR QUESTION
            // ==========================================

            if (cypher.StartsWith(
                    "QUESTION_UNCLEAR:",
                    StringComparison.OrdinalIgnoreCase))
            {
                var unclearMessage =
                    cypher[
                        "QUESTION_UNCLEAR:".Length..]
                    .Trim();

                Console.WriteLine();
                Console.WriteLine("AI:");
                Console.WriteLine(unclearMessage);

                conversationHistory.AddUserMessage(
                    currentQuestion);

                conversationHistory.AddAssistantMessage(
                    unclearMessage);

                continue;
            }

            // ==========================================
            // DISPLAY GENERATED CYPHER
            // ==========================================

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

            // ==========================================
            // EXECUTE CYPHER
            // ==========================================

            Console.WriteLine(
                "Executing Cypher against Neo4j...");

            var results =
                await cypherExecutor
                    .ExecuteAsync(cypher);

            // ==========================================
            // DISPLAY NEO4J RESULTS
            // ==========================================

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

            // ==========================================
            // GENERATE NATURAL-LANGUAGE ANSWER
            // ==========================================

            Console.WriteLine();
            Console.WriteLine(
                "Generating natural-language answer...");

            var answer =
                await resultAnsweringService
                    .GenerateAnswerAsync(
                        currentQuestion,
                        cypher,
                        results);

            // ==========================================
            // DISPLAY AI ANSWER
            // ==========================================

            Console.WriteLine();
            Console.WriteLine(
                "==========================================");
            Console.WriteLine(
                " AI ANSWER");
            Console.WriteLine(
                "==========================================");
            Console.WriteLine();
            Console.WriteLine(answer);

            // ==========================================
            // STORE CONVERSATION CONTEXT
            // ==========================================

            var resultSummary =
                BuildResultSummary(
                    currentQuestion,
                    results);

            conversationHistory.AddUserMessage(
                currentQuestion);

            conversationHistory.AddAssistantMessage(
                resultSummary);

            Console.WriteLine();
            Console.WriteLine(
                "Investigation completed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine();
            Console.WriteLine(
                "==========================================");
            Console.WriteLine(
                " INVESTIGATION ERROR");
            Console.WriteLine(
                "==========================================");
            Console.WriteLine();
            Console.WriteLine(ex.Message);
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine();
    Console.WriteLine(
        "==========================================");
    Console.WriteLine(
        " APPLICATION ERROR");
    Console.WriteLine(
        "==========================================");
    Console.WriteLine();
    Console.WriteLine(ex.Message);
}

Console.WriteLine();
Console.WriteLine(
    "==========================================");
Console.WriteLine(
    " APPLICATION CLOSED");
Console.WriteLine(
    "==========================================");

static string BuildResultSummary(
    string question,
    IReadOnlyList<
        IReadOnlyDictionary<string, object?>> results)
{
    if (results.Count == 0)
    {
        return
            $"Previous question: {question}{Environment.NewLine}" +
            "Previous result: No records were returned.";
    }

    const int maxRowsForHistory = 3;

    var lines =
        new List<string>
        {
            $"Previous question: {question}",
            $"Previous result: {results.Count} record(s) returned."
        };

    foreach (var row in results.Take(maxRowsForHistory))
    {
        var values =
            row.Select(
                item =>
                    $"{item.Key}=" +
                    $"{FormatNeo4jValue(item.Value)}");

        lines.Add(
            string.Join(", ", values));
    }

    if (results.Count > maxRowsForHistory)
    {
        lines.Add(
            "Only a sample of the results is included.");
    }

    return string.Join(
        Environment.NewLine,
        lines);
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
                .Select(FormatNeo4jValue);

        return
            $"[{string.Join(", ", items)}]";
    }

    return value.ToString()
        ?? string.Empty;
}