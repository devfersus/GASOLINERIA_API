using Almacen.Domain.Salidas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Almacen.Infrastructure.Persistence.Configurations;

public sealed class SalidaConfiguration : IEntityTypeConfiguration<Salida>
{
    public void Configure(EntityTypeBuilder<Salida> b)
    {
        b.ToTable("salida");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.CarpetaId).HasColumnName("carpeta_id");
        b.Property(x => x.TrabajadorId).HasColumnName("trabajador_id");
        b.Property(x => x.EquipoId).HasColumnName("equipo_id");
        b.Property(x => x.ClienteId).HasColumnName("cliente_id");
        b.Property(x => x.Anulada).HasColumnName("anulada").IsRequired();
        b.Ignore(x => x.Estado);
        b.Property(x => x.Observacion).HasColumnName("comentario");
        b.Property(x => x.FechaSalida).HasColumnName("fecha").IsRequired();
        b.Property(x => x.UsuarioId).HasColumnName("usuario_id");
        b.Property(x => x.Importe).HasColumnName("importe").HasColumnType("numeric(14,2)").IsRequired();
        b.Property(x => x.MantenimientoId).HasColumnName("mantenimiento_id");
        b.HasMany(x => x.Detalles).WithOne().HasForeignKey(d => d.SalidaId);
        b.Navigation(x => x.Detalles).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class SalidaDetalleConfiguration : IEntityTypeConfiguration<SalidaDetalle>
{
    public void Configure(EntityTypeBuilder<SalidaDetalle> b)
    {
        b.ToTable("salida_detalle");
        b.HasKey(x => new { x.SalidaId, x.ProductoId });
        b.Property(x => x.SalidaId).HasColumnName("salida_id");
        b.Property(x => x.ProductoId).HasColumnName("producto_id");
        b.Property(x => x.Cantidad).HasColumnName("cantidad").HasColumnType("numeric(14,4)");
        b.Property(x => x.CostoUnitario).HasColumnName("precio").HasColumnType("numeric(14,4)");
    }
}
