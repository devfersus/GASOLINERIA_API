using Almacen.Domain.Solicitudes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Almacen.Infrastructure.Persistence.Configurations;

public sealed class SolicitudConfiguration : IEntityTypeConfiguration<Solicitud>
{
    public void Configure(EntityTypeBuilder<Solicitud> b)
    {
        b.ToTable("solicitud");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.CarpetaId).HasColumnName("carpeta_id").IsRequired();
        b.Property(x => x.TrabajadorId).HasColumnName("trabajador_id").IsRequired();
        b.Property(x => x.Estado).HasColumnName("estado").HasConversion<string>().IsRequired();
        b.Property(x => x.Motivo).HasColumnName("motivo").HasMaxLength(60).IsRequired();
        b.Property(x => x.Observacion).HasColumnName("comentario");
        b.Property(x => x.FechaCreacion).HasColumnName("fecha").IsRequired();
        b.Property(x => x.FechaLimite).HasColumnName("fecha_limite").IsRequired();
        b.Property(x => x.EsDevolutivo).HasColumnName("es_devolutivo").IsRequired();
        b.Property(x => x.SalidaId).HasColumnName("salida_id");
        b.HasMany(x => x.Detalles).WithOne().HasForeignKey(d => d.SolicitudId);
        b.HasMany(x => x.Historial).WithOne().HasForeignKey(h => h.SolicitudId);
        b.Navigation(x => x.Detalles).UsePropertyAccessMode(PropertyAccessMode.Field);
        b.Navigation(x => x.Historial).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class SolicitudDetalleConfiguration : IEntityTypeConfiguration<SolicitudDetalle>
{
    public void Configure(EntityTypeBuilder<SolicitudDetalle> b)
    {
        b.ToTable("solicitud_detalle");
        b.HasKey(x => new { x.SolicitudId, x.Linea });
        b.Property(x => x.SolicitudId).HasColumnName("solicitud_id");
        b.Property(x => x.Linea).HasColumnName("linea");
        b.Property(x => x.ProductoId).HasColumnName("producto_id").IsRequired();
        b.Property(x => x.Cantidad).HasColumnName("cantidad").HasColumnType("numeric(14,4)").IsRequired();
        b.Property(x => x.CantidadEntregada).HasColumnName("cantidad_entregada").HasColumnType("numeric(14,4)").IsRequired();
        b.Property(x => x.CantidadDevuelta).HasColumnName("cantidad_devuelta").HasColumnType("numeric(14,4)").IsRequired();
    }
}

public sealed class SolicitudHistorialConfiguration : IEntityTypeConfiguration<SolicitudHistorial>
{
    public void Configure(EntityTypeBuilder<SolicitudHistorial> b)
    {
        b.ToTable("solicitud_historial");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.SolicitudId).HasColumnName("solicitud_id");
        b.Property(x => x.Estado).HasColumnName("estado").HasConversion<string>();
        b.Property(x => x.UsuarioId).HasColumnName("usuario_id");
        b.Property(x => x.Fecha).HasColumnName("fecha");
    }
}
