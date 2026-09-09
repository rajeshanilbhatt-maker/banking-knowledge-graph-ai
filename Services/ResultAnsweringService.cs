using System.Net.Http.Json;
using System.Text.Json;
using BankingFraudAI.Models;

namespace BankingFraudAI.Services;

public sealed class ResultAnsweringService
{
    private readonly HttpClient _httpClient;
    private readonly string _model;

    public ResultAnsweringService(
        HttpClient? httpClient = null,
        string model = "llama3.2")
    {
        _httpClient = httpClient ?? new HttpClient
        {
            BaseAddress = new Uri("http://localhost:11434")
        };

        _model = model;
    }

    public async Task<string> GenerateAnswerAsync(
        string question,
        string cypher,
        IReadOnlyList<IReadOnlyDictionary<string, object?>> results)
    {
        var formattedResults = FormatResults(results);

        var prompt = $"""
            You are a banking fraud investigation assistant.

            Answer the user's question using only the supplied Neo4j results.

            User question:
            {question}

            Cypher executed:
            {cypher}

            Neo4j results:
            {formattedResults}

            Instructions:
            - Respond in clear, natural-language sentences.
            - Do not return Cypher.
            - Do not mention database columns, JSON, or internal implementation.
            - Do not invent missing properties or values.
            - If no records were returned, clearly say that no matching records were found.
            - If a value is null or unavailable, do not guess it.
            - Keep the answer concise but useful.
            """;

        var request = new
        {
            model = _model,
            messages = new[]
            {
                new
                {
                    role = "system",
                    content = "You convert database investigation results into clear user-facing answers."
                },
                new
                {
                    role = "user",
                    content = prompt
                }
            },
            options = new
            {
                temperature = 0.2
            },
            stream = false
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "/api/chat",
            request);

        response.EnsureSuccessStatusCode();

        var result =
            await response.Content.ReadFromJsonAsync<OllamaChatResponse>();

       return result?.Message?.Content?.Trim()
    ?? "I could not generate an explanation for the returned results.";
    }

    private static string FormatResults(
        IReadOnlyList<IReadOnlyDictionary<string, object?>> results)
    {
        if (results.Count == 0)
        {
            return "No records were returned.";
        }

        var lines = new List<string>();

        foreach (var row in results)
        {
            var values = row.Select(
                item => $"{item.Key}: {FormatValue(item.Value)}");

            lines.Add(string.Join(", ", values));
        }

        return string.Join(Environment.NewLine, lines);
    }

    private static string FormatValue(object? value)
    {
        if (value is null)
        {
            return "unavailable";
        }

        if (value is System.Collections.IEnumerable enumerable &&
            value is not string)
        {
            var items = enumerable
                .Cast<object?>()
                .Select(FormatValue);

            return $"[{string.Join(", ", items)}]";
        }

        return value.ToString() ?? "unavailable";
    }
}