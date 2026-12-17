using Catalogo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Catalogo.Infrastructure.Persistence.Configurations;

public sealed class StockProductoConfiguration : IEntityTypeConfiguration<StockProducto>
{
    public void Configure(EntityTypeBuilder<StockProducto> builder)
    {
        builder.ToTable("stock_producto");
        builder.HasKey(s => s.ProductoId);
        builder.Property(s => s.ProductoId).HasColumnName("producto_id");
        builder.Property(s => s.Stock).HasColumnName("stock").HasPrecision(14, 4);
        builder.Property(s => s.StockMinimo).HasColumnName("stock_minimo").HasPrecision(14, 4);
        builder.Ignore(s => s.Id);
    }
}
