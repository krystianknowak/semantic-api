using System.Collections.Generic;
using System.Threading.Tasks;
using semantic_api.Entities;
using semantic_api.Models;

namespace semantic_api.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<ProductResponse>> SearchAsync(ProductSearchRequest request);
    Task<IEnumerable<ProductResponse>> FullTextSearchAsync(ProductFullTextSearchRequest request);
    Task<IEnumerable<ProductResponse>> SemanticSearchAsync(string searchTerm, int limit);
    Task<int> BackfillEmbeddingsAsync();
    Task<ProductResponse> AddAsync(Product product);
}
