using System.Threading.Tasks;

namespace semantic_api.Services;

public interface IOllamaEmbeddingService
{
    Task<float[]> GetEmbeddingAsync(string text);
}
