using Catalogo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Catalogo.Infrastructure.Persistence.Configurations;

public sealed class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> builder)
    {
        builder.ToTable("categoria_producto");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.IdInterno).HasColumnName("id_interno");
        builder.Property(c => c.Nombre).HasColumnName("nombre").HasMaxLength(100);
        builder.Property(c => c.Icono).HasColumnName("icono").HasMaxLength(50);
        builder.Property(c => c.AmbienteId).HasColumnName("ambiente_id");
        builder.Property(c => c.PadreId).HasColumnName("padre_id");
    }
}

public sealed class AmbienteConfiguration : IEntityTypeConfiguration<Ambiente>
{
    public void Configure(EntityTypeBuilder<Ambiente> builder)
    {
        builder.ToTable("ambiente");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("id");
        builder.Property(a => a.IdInterno).HasColumnName("id_interno");
        builder.Property(a => a.Nombre).HasColumnName("nombre").HasMaxLength(100);
    }
}

public sealed class UnidadMedidaConfiguration : IEntityTypeConfiguration<UnidadMedida>
{
    public void Configure(EntityTypeBuilder<UnidadMedida> builder)
    {
        builder.ToTable("unidad_medida");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).HasColumnName("id");
        builder.Property(u => u.IdInterno).HasColumnName("id_interno");
        builder.Property(u => u.Nombre).HasColumnName("nombre").HasMaxLength(60);
        builder.Property(u => u.Abreviatura).HasColumnName("abreviatura").HasMaxLength(10);
    }
}

public sealed class MarcaConfiguration : IEntityTypeConfiguration<Marca>
{
    public void Configure(EntityTypeBuilder<Marca> builder)
    {
        builder.ToTable("marca");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).HasColumnName("id");
        builder.Property(m => m.Nombre).HasColumnName("nombre").HasMaxLength(100);
    }
}
