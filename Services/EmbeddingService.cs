using System.Net.Http.Json;

namespace BankingFraudAI.Services;

public class EmbeddingService
{
    private readonly HttpClient _httpClient;

    public EmbeddingService()
    {
        _httpClient =
            new HttpClient
            {
                BaseAddress =
                    new Uri(
                        "http://127.0.0.1:11434")
            };
    }

    public async Task<float[]>
        GenerateEmbeddingAsync(
            string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException(
                "Text cannot be empty.",
                nameof(text));
        }

        var request =
            new
            {
                model = "nomic-embed-text",
                input = text
            };

        var response =
            await _httpClient
                .PostAsJsonAsync(
                    "/api/embed",
                    request);

        response.EnsureSuccessStatusCode();

        var result =
            await response.Content
                .ReadFromJsonAsync<
                    EmbeddingResponse>();

        if (result?.Embeddings == null ||
            result.Embeddings.Length == 0)
        {
            throw new InvalidOperationException(
                "Ollama did not return an embedding.");
        }

        return result.Embeddings[0];
    }

    private class EmbeddingResponse
    {
        public float[][] Embeddings { get; set; } = [];
    }
}