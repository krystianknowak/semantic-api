using System.ComponentModel.DataAnnotations;

namespace semantic_api.Models;

public class ProductSemanticSearchRequest
{
    [Required]
    public string SearchTerm { get; set; } = string.Empty;

    public int Limit { get; set; } = 10;
}
