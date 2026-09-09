using System.Text.Json.Serialization;

namespace BankingFraudAI.Models;

public sealed class OllamaChatRequest
{
    [JsonPropertyName("model")]
    public required string Model { get; init; }

    [JsonPropertyName("messages")]
    public required List<OllamaMessage> Messages { get; init; }

    [JsonPropertyName("stream")]
    public bool Stream { get; init; } = false;

    [JsonPropertyName("options")]
    public OllamaOptions? Options { get; init; }
}

public sealed class OllamaMessage
{
    [JsonPropertyName("role")]
    public required string Role { get; init; }

    [JsonPropertyName("content")]
    public required string Content { get; init; }
}

public sealed class OllamaOptions
{
    [JsonPropertyName("temperature")]
    public double Temperature { get; init; } = 0.2;
}