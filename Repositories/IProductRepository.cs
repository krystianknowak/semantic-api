using System.Collections.Generic;
using System.Threading.Tasks;
using semantic_api.Entities;
using semantic_api.Models;

namespace semantic_api.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> SearchAsync(ProductSearchRequest request);
    Task<Product> AddAsync(Product product);
}
