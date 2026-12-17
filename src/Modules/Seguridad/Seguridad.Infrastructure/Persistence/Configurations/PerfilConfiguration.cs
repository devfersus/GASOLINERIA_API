using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Seguridad.Domain.Perfiles;

namespace Seguridad.Infrastructure.Persistence.Configurations;

public sealed class PerfilConfiguration : IEntityTypeConfiguration<Perfil>
{
    public void Configure(EntityTypeBuilder<Perfil> builder)
    {
        builder.ToTable("perfil");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.IdInterno).HasColumnName("id_interno");
        builder.Property(p => p.Nombre).HasColumnName("nombre").HasMaxLength(100);
    }
}
