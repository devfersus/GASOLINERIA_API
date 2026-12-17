using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Seguridad.Domain.Usuarios;

namespace Seguridad.Infrastructure.Persistence.Configurations;

public sealed class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("usuario");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).HasColumnName("id");
        builder.Property(u => u.IdInterno).HasColumnName("id_interno");
        builder.Property(u => u.Alias).HasColumnName("alias").HasMaxLength(60);
        builder.Property(u => u.PerfilId).HasColumnName("perfil_id");
        builder.Property(u => u.Nombre).HasColumnName("nombre").HasMaxLength(100);
        builder.Property(u => u.ApellidoPaterno).HasColumnName("apellido_paterno");
        builder.Property(u => u.ApellidoMaterno).HasColumnName("apellido_materno");
        builder.Property(u => u.Correo).HasColumnName("correo").HasMaxLength(150);
        builder.Property(u => u.Telefono).HasColumnName("telefono").HasMaxLength(30);
        builder.Property(u => u.CodigoPais).HasColumnName("codigo_pais").HasMaxLength(5);
        builder.Property(u => u.Camarero).HasColumnName("camarero");
        builder.Property(u => u.EsAsesor).HasColumnName("es_asesor");
        builder.Property(u => u.PasswordHash).HasColumnName("password_hash").HasMaxLength(200);
        builder.Property(u => u.Activo).HasColumnName("activo");
        builder.Ignore(u => u.NombreCompleto);
    }
}
