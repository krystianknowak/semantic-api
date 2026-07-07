using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace semantic_api.Services;

public class OllamaEmbeddingService : IOllamaEmbeddingService
{
    private readonly HttpClient _httpClient;
    private const string ModelName = "nomic-embed-text";

    public OllamaEmbeddingService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<float[]> GetEmbeddingAsync(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return Array.Empty<float>();
        }

        var request = new OllamaEmbedRequest
        {
            Model = ModelName,
            Prompt = text
        };

        var response = await _httpClient.PostAsJsonAsync("api/embeddings", request);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<OllamaEmbedResponse>();
        if (result?.Embedding == null || result.Embedding.Length == 0)
        {
            return Array.Empty<float>();
        }

        var embedding = result.Embedding;
        if (embedding.Length < 2048)
        {
            var padded = new float[2048];
            Array.Copy(embedding, padded, embedding.Length);
            return padded;
        }

        return embedding;
    }

    private class OllamaEmbedRequest
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } = string.Empty;

        [JsonPropertyName("prompt")]
        public string Prompt { get; set; } = string.Empty;
    }

    private class OllamaEmbedResponse
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } = string.Empty;

        [JsonPropertyName("embedding")]
        public float[]? Embedding { get; set; }
    }
}
