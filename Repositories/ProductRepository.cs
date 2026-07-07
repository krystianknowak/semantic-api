using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Pgvector;
using Pgvector.EntityFrameworkCore;
using semantic_api.Data;
using semantic_api.Entities;
using semantic_api.Models;
using semantic_api.Services;

namespace semantic_api.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;
    private readonly IOllamaEmbeddingService _ollamaEmbeddingService;

    public ProductRepository(AppDbContext context, IOllamaEmbeddingService ollamaEmbeddingService)
    {
        _context = context;
        _ollamaEmbeddingService = ollamaEmbeddingService;
    }

    public async Task<IEnumerable<ProductResponse>> SearchAsync(ProductSearchRequest request)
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

        return await query
            .Select(p => new ProductResponse
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Category = p.Category
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<ProductResponse>> FullTextSearchAsync(ProductFullTextSearchRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            return await _context.Products
                .Select(p => new ProductResponse
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Category = p.Category
                })
                .ToListAsync();
        }

        return await _context.Products
            .Where(p => p.SearchVector != null && p.SearchVector.Matches(EF.Functions.WebSearchToTsQuery("english", request.SearchTerm)))
            .Select(p => new ProductResponse
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Category = p.Category
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<ProductResponse>> SemanticSearchAsync(string searchTerm, int limit)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return await _context.Products
                .Take(limit)
                .Select(p => new ProductResponse
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Category = p.Category
                })
                .ToListAsync();
        }

        var queryEmbedding = await _ollamaEmbeddingService.GetEmbeddingAsync(searchTerm);
        if (queryEmbedding == null || queryEmbedding.Length == 0)
        {
            return Array.Empty<ProductResponse>();
        }

        var vector = new Pgvector.Vector(queryEmbedding);
        return await _context.Products
            .Where(p => p.Embedding != null)
            .OrderBy(p => p.Embedding!.CosineDistance(vector))
            .Take(limit)
            .Select(p => new ProductResponse
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Category = p.Category
            })
            .ToListAsync();
    }

    public async Task<int> BackfillEmbeddingsAsync()
    {
        var productsWithoutEmbeddings = await _context.Products
            .Where(p => p.Embedding == null)
            .ToListAsync();

        int updatedCount = 0;
        foreach (var product in productsWithoutEmbeddings)
        {
            var textToEmbed = $"{product.Name} {product.Description}";
            try
            {
                var embeddingVector = await _ollamaEmbeddingService.GetEmbeddingAsync(textToEmbed);
                if (embeddingVector != null && embeddingVector.Length > 0)
                {
                    product.Embedding = new Pgvector.Vector(embeddingVector);
                    updatedCount++;
                }
            }
            catch
            {
            }
        }

        if (updatedCount > 0)
        {
            await _context.SaveChangesAsync();
        }

        return updatedCount;
    }

    public async Task<ProductResponse> AddAsync(Product product)
    {
        var textToEmbed = $"{product.Name} {product.Description}";
        try
        {
            var embeddingVector = await _ollamaEmbeddingService.GetEmbeddingAsync(textToEmbed);
            if (embeddingVector != null && embeddingVector.Length > 0)
            {
                product.Embedding = new Pgvector.Vector(embeddingVector);
            }
        }
        catch
        {
        }

        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Category = product.Category
        };
    }
}
