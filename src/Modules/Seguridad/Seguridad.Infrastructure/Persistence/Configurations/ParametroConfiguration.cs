using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Seguridad.Infrastructure.Persistence.Entities;

namespace Seguridad.Infrastructure.Persistence.Configurations;

public sealed class ParametroConfiguration : IEntityTypeConfiguration<ParametroEntity>
{
    public void Configure(EntityTypeBuilder<ParametroEntity> builder)
    {
        builder.ToTable("parametro");
        builder.HasKey(p => p.Clave);
        builder.Property(p => p.Clave).HasColumnName("clave").HasMaxLength(60);
        builder.Property(p => p.Valor).HasColumnName("valor").HasMaxLength(200);
        builder.Property(p => p.Descripcion).HasColumnName("descripcion");
    }
}
