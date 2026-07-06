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
}
