using Microsoft.AspNetCore.Mvc;
using semantic_api.Entities;
using semantic_api.Models;
using semantic_api.Repositories;

namespace semantic_api.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{
    private readonly IProductRepository _productRepository;

    public ProductController(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    [HttpPost("lexical")]
    public async Task<IActionResult> LexicalSearch([FromBody] ProductSearchRequest request)
    {
        var results = await _productRepository.SearchAsync(request);
        return Ok(results);
    }

    [HttpPost("full-text-search")]
    public async Task<IActionResult> FullTextSearch([FromBody] ProductFullTextSearchRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var results = await _productRepository.FullTextSearchAsync(request);
        return Ok(results);
    }

    [HttpPost("semantic-search")]
    public async Task<IActionResult> SemanticSearch([FromBody] ProductSemanticSearchRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var results = await _productRepository.SemanticSearchAsync(request.SearchTerm, request.Limit);
        return Ok(results);
    }

    [HttpPost("backfill-embeddings")]
    public async Task<IActionResult> BackfillEmbeddings()
    {
        var updatedCount = await _productRepository.BackfillEmbeddingsAsync();
        return Ok(new { Message = $"Successfully backfilled embeddings for {updatedCount} products." });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var product = new Product
        {
            Name = request.Name,
            Description = request.Description,
            Category = request.Category
        };

        var createdProduct = await _productRepository.AddAsync(product);
        return CreatedAtAction(nameof(LexicalSearch), new { id = createdProduct.Id }, createdProduct);
    }
}
