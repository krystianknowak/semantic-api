using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using semantic_api.Entities;

namespace semantic_api.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasGeneratedTsVectorColumn(
            p => p.SearchVector!,
            "english",
            p => new { p.Name, Description = p.Description! })
        .HasIndex(p => p.SearchVector)
        .HasMethod("GIN");

        builder.Property(p => p.Embedding)
            .HasColumnType("vector(2048)");
    }
}
