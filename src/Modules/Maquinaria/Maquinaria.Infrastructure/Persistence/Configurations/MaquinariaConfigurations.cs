using Maquinaria.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Maquinaria.Infrastructure.Persistence.Configurations;

public sealed class EquipoConfiguration : IEntityTypeConfiguration<Equipo>
{
    public void Configure(EntityTypeBuilder<Equipo> b)
    {
        b.ToTable("equipo");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Ignore(x => x.Codigo);               // no existe columna codigo en equipo
        b.Property(x => x.Nombre).HasColumnName("nombre").HasMaxLength(200).IsRequired();
        b.Property(x => x.Clase).HasColumnName("clase").HasMaxLength(50);
        b.Property(x => x.Tipo).HasColumnName("tipo").HasMaxLength(50);
        b.Property(x => x.MedidaControl).HasColumnName("medida").HasMaxLength(10);
        b.Property(x => x.LecturaActual).HasColumnName("lectura_actual").HasColumnType("numeric(12,2)");
        b.Property(x => x.IntervaloMantenimiento).HasColumnName("intervalo_mantenimiento").HasColumnType("numeric(12,2)");
        b.Property(x => x.ConsumoCombustibleRef).HasColumnName("consumo_ref_gal_h").HasColumnType("numeric(8,2)");
        b.Property(x => x.Activo).HasColumnName("activo");
    }
}

public sealed class MantenimientoConfiguration : IEntityTypeConfiguration<Mantenimiento>
{
    public void Configure(EntityTypeBuilder<Mantenimiento> b)
    {
        b.ToTable("mantenimiento");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.EquipoId).HasColumnName("equipo_id");
        b.Property(x => x.LecturaAlMantener).HasColumnName("lectura").HasColumnType("numeric(12,2)");
        b.Property(x => x.Descripcion).HasColumnName("observacion").HasMaxLength(500);
        b.Property(x => x.FechaRealizacion).HasColumnName("fecha");
        b.Property(x => x.UsuarioId).HasColumnName("usuario_id");
        b.Property(x => x.Tipo).HasColumnName("tipo").IsRequired();
        b.Property(x => x.CreadoEn).HasColumnName("creado_en").IsRequired();
        b.HasMany(x => x.Repuestos).WithOne().HasForeignKey(r => r.MantenimientoId);
        b.Navigation(x => x.Repuestos).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class MantenimientoRepuestoConfiguration : IEntityTypeConfiguration<MantenimientoRepuesto>
{
    public void Configure(EntityTypeBuilder<MantenimientoRepuesto> b)
    {
        b.ToTable("mantenimiento_repuesto");
        // PK compuesta en la BD: (mantenimiento_id, producto_id) — sin columna id
        b.HasKey(x => new { x.MantenimientoId, x.ProductoId });
        b.Ignore(x => x.Id);
        b.Property(x => x.MantenimientoId).HasColumnName("mantenimiento_id");
        b.Property(x => x.ProductoId).HasColumnName("producto_id");
        b.Property(x => x.Cantidad).HasColumnName("cantidad").HasColumnType("numeric(12,3)");
        b.Property(x => x.CostoUnitario).HasColumnName("costo_unitario").HasColumnType("numeric(12,2)");
    }
}
