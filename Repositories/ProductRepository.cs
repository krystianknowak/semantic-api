using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using semantic_api.Data;
using semantic_api.Entities;
using semantic_api.Models;

namespace semantic_api.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> SearchAsync(ProductSearchRequest request)
    {
        var query = _context.Products.AsQueryable();

        if (request.Id.HasValue)
        {
            query = query.Where(p => p.Id == request.Id.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Name))
        {
            query = query.Where(p => EF.Functions.ILike(p.Name, $"%{request.Name}%"));
        }

        if (!string.IsNullOrWhiteSpace(request.Description))
        {
            query = query.Where(p => p.Description != null && EF.Functions.ILike(p.Description, $"%{request.Description}%"));
        }

        if (request.Category.HasValue)
        {
            query = query.Where(p => p.Category == request.Category.Value);
        }

        return await query.ToListAsync();
    }

    public async Task<IEnumerable<Product>> FullTextSearchAsync(ProductFullTextSearchRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            return await _context.Products.ToListAsync();
        }

        return await _context.Products
            .Where(p => p.SearchVector != null && p.SearchVector.Matches(EF.Functions.WebSearchToTsQuery("english", request.SearchTerm)))
            .ToListAsync();
    }

    public async Task<Product> AddAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }
}
