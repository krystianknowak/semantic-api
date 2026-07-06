using System;

namespace semantic_api.Entities;

public class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public ProductCategory Category { get; set; }
}
