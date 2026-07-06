using System.Linq;
using Microsoft.EntityFrameworkCore;
using semantic_api.Entities;

namespace semantic_api.Data;

public interface IDatabaseSeeder
{
    void Seed();
}

public class DatabaseSeeder : IDatabaseSeeder
{
    private readonly AppDbContext _context;

    public DatabaseSeeder(AppDbContext context)
    {
        _context = context;
    }

    public void Seed()
    {
        if (!_context.Products.Any())
        {
            _context.Products.AddRange(
                new Product { Name = "Gaming Laptop", Description = "High performance laptop for gaming", Category = ProductCategory.IT },
                new Product { Name = "Football", Description = "Standard size 5 football", Category = ProductCategory.sport },
                new Product { Name = "Yoga Mat", Description = "Eco-friendly yoga mat", Category = ProductCategory.sport },
                new Product { Name = "Mindfulness Guide", Description = "A book on mindfulness and self growth", Category = ProductCategory.SelfGrowth }
            );
            _context.SaveChanges();
        }
    }
}
