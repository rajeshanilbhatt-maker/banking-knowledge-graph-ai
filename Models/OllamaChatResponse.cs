using System.Text.Json.Serialization;

namespace BankingFraudAI.Models;

public sealed class OllamaChatResponse
{
    public OllamaMessage? Message { get; set; }

    [JsonPropertyName("prompt_eval_count")]
    public int PromptEvalCount { get; set; }

    [JsonPropertyName("eval_count")]
    public int EvalCount { get; set; }

    [JsonPropertyName("prompt_eval_duration")]
    public long PromptEvalDuration { get; set; }

    [JsonPropertyName("eval_duration")]
    public long EvalDuration { get; set; }

    [JsonPropertyName("total_duration")]
    public long TotalDuration { get; set; }
}

