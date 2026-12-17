using Combustible.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Combustible.Infrastructure.Persistence.Configurations;

public sealed class TanqueConfiguration : IEntityTypeConfiguration<Tanque>
{
    public void Configure(EntityTypeBuilder<Tanque> b)
    {
        b.ToTable("tanque");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.Nombre).HasColumnName("nombre").HasMaxLength(80).IsRequired();
        b.Property(x => x.ProductoId).HasColumnName("producto_id").IsRequired();
        b.Property(x => x.CapacidadTotal).HasColumnName("capacidad_gal").HasColumnType("numeric(10,1)");
        b.Property(x => x.AlertaPct).HasColumnName("alerta_pct").HasColumnType("numeric(5,2)");
        b.Ignore(x => x.Activo);  // no existe columna activo en la tabla tanque
    }
}

public sealed class AbastecimientoConfiguration : IEntityTypeConfiguration<Abastecimiento>
{
    public void Configure(EntityTypeBuilder<Abastecimiento> b)
    {
        b.ToTable("abastecimiento");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.EquipoId).HasColumnName("equipo_id");
        b.Property(x => x.TanqueId).HasColumnName("tanque_id").IsRequired();
        b.Property(x => x.Galones).HasColumnName("galones").HasColumnType("numeric(12,3)");
        b.Property(x => x.HorasTrabajadas).HasColumnName("horas_trabajadas").HasColumnType("numeric(10,2)");
        b.Property(x => x.FechaAbastecimiento).HasColumnName("fecha");
        b.Property(x => x.UsuarioId).HasColumnName("usuario_id");
        b.Ignore(x => x.ProductoId);    // se resuelve en la lógica vía tanque.producto_id
        b.Ignore(x => x.Observacion);   // no existe columna observacion
    }
}
