using System;
using NpgsqlTypes;

namespace semantic_api.Entities;

public class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public ProductCategory Category { get; set; }
    public NpgsqlTsVector? SearchVector { get; set; }
    public Pgvector.Vector? Embedding { get; set; }
}
