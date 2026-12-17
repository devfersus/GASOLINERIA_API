using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Personas.Domain.Entities;

namespace Personas.Infrastructure.Persistence.Configurations;

public sealed class PersonaConfiguration : IEntityTypeConfiguration<Persona>
{
    public void Configure(EntityTypeBuilder<Persona> builder)
    {
        builder.ToTable("persona");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.TipoPersona).HasColumnName("tipo_persona");
        builder.Property(p => p.NombreRazonSocial).HasColumnName("nombre_razon_social").HasMaxLength(200);
        builder.Property(p => p.ApellidoPaterno).HasColumnName("apellido_paterno");
        builder.Property(p => p.ApellidoMaterno).HasColumnName("apellido_materno");
        builder.Property(p => p.NombreComercial).HasColumnName("nombre_comercial");
        builder.Property(p => p.Correo).HasColumnName("correo").HasMaxLength(150);
        builder.Property(p => p.Telefono).HasColumnName("telefono").HasMaxLength(30);
        builder.Property(p => p.CodigoPais).HasColumnName("codigo_pais");
        builder.Property(p => p.Direccion).HasColumnName("direccion");
    }
}

public sealed class PersonaDocumentoConfiguration : IEntityTypeConfiguration<PersonaDocumento>
{
    public void Configure(EntityTypeBuilder<PersonaDocumento> builder)
    {
        builder.ToTable("persona_documento");
        builder.HasKey(d => new { d.PersonaId, d.TipoDocumento });
        builder.Property(d => d.PersonaId).HasColumnName("persona_id");
        builder.Property(d => d.TipoDocumento).HasColumnName("tipo_documento").HasMaxLength(2);
        builder.Property(d => d.Numero).HasColumnName("numero").HasMaxLength(20).IsRequired();
        builder.HasOne<Persona>().WithMany().HasForeignKey(d => d.PersonaId);
    }
}

public sealed class TrabajadorConfiguration : IEntityTypeConfiguration<Trabajador>
{
    public void Configure(EntityTypeBuilder<Trabajador> builder)
    {
        builder.ToTable("trabajador");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).HasColumnName("id");
        builder.Property(t => t.Nombre).HasColumnName("nombre").HasMaxLength(150);
        builder.Property(t => t.Dni).HasColumnName("dni").HasMaxLength(15);
        builder.Property(t => t.Cargo).HasColumnName("cargo").HasMaxLength(80);
        builder.Property(t => t.Telefono).HasColumnName("telefono").HasMaxLength(30);
        builder.Property(t => t.UsuarioId).HasColumnName("usuario_id");
        builder.Property(t => t.CarpetaId).HasColumnName("carpeta_id");
        builder.Property(t => t.Activo).HasColumnName("activo");
    }
}

public sealed class CarpetaConfiguration : IEntityTypeConfiguration<Carpeta>
{
    public void Configure(EntityTypeBuilder<Carpeta> builder)
    {
        builder.ToTable("carpeta");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.Nombre).HasColumnName("nombre").HasMaxLength(80);
        builder.Property(c => c.ResponsableId).HasColumnName("responsable_id");
        builder.Property(c => c.ClienteId).HasColumnName("cliente_id");
        builder.Property(c => c.Activo).HasColumnName("activo");
    }
}

public sealed class ProveedorConfiguration : IEntityTypeConfiguration<Proveedor>
{
    public void Configure(EntityTypeBuilder<Proveedor> builder)
    {
        builder.ToTable("proveedor");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id_interno");
        builder.Property(p => p.PersonaId).HasColumnName("persona_id");
        builder.Property(p => p.Activo).HasColumnName("activo");
    }
}
