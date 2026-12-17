using Inventario.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inventario.Infrastructure.Persistence.Configurations;

public sealed class MovimientoStockConfiguration : IEntityTypeConfiguration<MovimientoStock>
{
    public void Configure(EntityTypeBuilder<MovimientoStock> b)
    {
        b.ToTable("movimiento_stock");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.ProductoId).HasColumnName("producto_id").IsRequired();
        b.Property(x => x.Tipo).HasColumnName("tipo").HasConversion<string>().IsRequired();
        b.Property(x => x.Cantidad).HasColumnName("cantidad").HasColumnType("numeric(12,3)").IsRequired();
        b.Property(x => x.CostoUnitario).HasColumnName("costo_unitario").HasColumnType("numeric(12,2)");
        b.Property(x => x.Observacion).HasColumnName("comentario").HasMaxLength(300);
        b.Property(x => x.UsuarioId).HasColumnName("usuario_id").IsRequired();
        b.Property(x => x.FechaMovimiento).HasColumnName("fecha").IsRequired();
        b.Property(x => x.CompraId).HasColumnName("compra_id");
        b.Property(x => x.StockAnterior).HasColumnName("stock_anterior").HasPrecision(14, 4);
        b.Property(x => x.StockActual).HasColumnName("stock_actual").HasPrecision(14, 4);
        b.Ignore(x => x.Referencia);  // no existe columna referencia en la tabla
    }
}
