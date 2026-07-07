using semantic_api.Entities;

namespace semantic_api.Models;

public class ProductResponse
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public ProductCategory Category { get; set; }
}
