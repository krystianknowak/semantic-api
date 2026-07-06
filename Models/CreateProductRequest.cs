using System.ComponentModel.DataAnnotations;
using semantic_api.Entities;

namespace semantic_api.Models;

public class CreateProductRequest
{
    [Required]
    public required string Name { get; set; }

    public string? Description { get; set; }

    [Required]
    public ProductCategory Category { get; set; }
}
