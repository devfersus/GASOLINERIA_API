using Compras.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Compras.Infrastructure.Persistence.Configurations;

public sealed class RequerimientoCompraConfiguration : IEntityTypeConfiguration<RequerimientoCompra>
{
    public void Configure(EntityTypeBuilder<RequerimientoCompra> b)
    {
        b.ToTable("requerimiento_compra");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id_interno").ValueGeneratedNever();
        b.Property(x => x.SolicitanteId).HasColumnName("usuario_solicita_id");
        b.Property(x => x.Aprobado).HasColumnName("aprobado").IsRequired();
        b.Property(x => x.Anulado).HasColumnName("anulado").IsRequired();
        b.Ignore(x => x.Estado);
        b.Property(x => x.Observacion).HasColumnName("motivo").HasMaxLength(250);
        b.Property(x => x.FechaCreacion).HasColumnName("fecha_registro");
        b.Property(x => x.CostoTotalEstimado).HasColumnName("costo_total_estimado").HasColumnType("numeric(14,2)").IsRequired();
        b.HasMany(x => x.Detalles).WithOne().HasForeignKey(d => d.RequerimientoId);
        b.Navigation(x => x.Detalles).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class RequerimientoDetalleConfiguration : IEntityTypeConfiguration<RequerimientoDetalle>
{
    public void Configure(EntityTypeBuilder<RequerimientoDetalle> b)
    {
        b.ToTable("requerimiento_compra_detalle");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.RequerimientoId).HasColumnName("requerimiento_id");
        b.Property(x => x.ProductoId).HasColumnName("producto_id");
        b.Property(x => x.Cantidad).HasColumnName("cantidad_solicitada").HasColumnType("numeric(14,4)");
        b.Property(x => x.CostoTotalEstimado).HasColumnName("costo_total_estimado").HasColumnType("numeric(14,2)").IsRequired();
        b.Property(x => x.CantidadNoIngresada).HasColumnName("cantidad_no_ingresada").HasColumnType("numeric(14,4)");
        b.Property(x => x.Descripcion).HasColumnName("descripcion").HasMaxLength(250).IsRequired();
    }
}

public sealed class CompraConfiguration : IEntityTypeConfiguration<Compra>
{
    public void Configure(EntityTypeBuilder<Compra> b)
    {
        b.ToTable("compra");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id_interno").ValueGeneratedNever();
        b.Property(x => x.ProveedorId).HasColumnName("proveedor_id");
        b.Property(x => x.RequerimientoId).HasColumnName("requerimiento_id");
        b.Property(x => x.NumeroFactura).HasColumnName("nro_comprobante").HasMaxLength(40);
        b.Property(x => x.Anulada).HasColumnName("anulada");
        b.Ignore(x => x.Estado);
        b.Property(x => x.Observacion).HasColumnName("comentario");
        b.Property(x => x.FechaCompra).HasColumnName("fecha");
        b.Property(x => x.Importe).HasColumnName("importe").HasColumnType("numeric(14,2)");
        b.Ignore(x => x.Detalles);
    }
}

// compra_detalle table does not exist in the schema.
// Compra items are tracked via movimiento_stock with tipo='COMPRA'.
// CompraDetalle entity is kept for domain logic but not mapped to DB.
