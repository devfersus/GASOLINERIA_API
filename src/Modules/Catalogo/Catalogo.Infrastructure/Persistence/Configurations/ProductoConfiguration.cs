using Catalogo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Catalogo.Infrastructure.Persistence.Configurations;

public sealed class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.ToTable("producto");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.IdInterno).HasColumnName("id_interno");
        builder.Property(p => p.Codigo).HasColumnName("codigo").HasMaxLength(30);
        builder.Property(p => p.Nombre).HasColumnName("nombre").HasMaxLength(200);
        builder.Property(p => p.Descripcion).HasColumnName("descripcion");
        builder.Property(p => p.Observacion).HasColumnName("observacion");
        builder.Property(p => p.Costo).HasColumnName("costo").HasPrecision(14, 4);
        builder.Property(p => p.Precio).HasColumnName("precio").HasPrecision(14, 4);
        builder.Property(p => p.PrecioMinimo).HasColumnName("precio_minimo").HasPrecision(14, 4);
        builder.Property(p => p.UnidadMedidaId).HasColumnName("unidad_medida_id");
        builder.Property(p => p.CategoriaId).HasColumnName("categoria_id");
        builder.Property(p => p.SubcategoriaId).HasColumnName("subcategoria_id");
        builder.Property(p => p.MarcaId).HasColumnName("marca_id");
        builder.Property(p => p.AfectacionIgv).HasColumnName("afectacion_igv").HasMaxLength(1);
        builder.Property(p => p.ControlStock).HasColumnName("control_stock");
        builder.Property(p => p.Favorito).HasColumnName("favorito");
        builder.Property(p => p.EsMenu).HasColumnName("es_menu");
        builder.Property(p => p.Seriado).HasColumnName("seriado");
        builder.Property(p => p.UsaLote).HasColumnName("usa_lote");
        builder.Property(p => p.Icbper).HasColumnName("icbper");
        builder.Property(p => p.DiasVencimiento).HasColumnName("dias_vencimiento");
        builder.Property(p => p.Tipo).HasColumnName("tipo");
        builder.Property(p => p.MostrarWeb).HasColumnName("mostrar_web");
        builder.Property(p => p.RutaImagen).HasColumnName("ruta_imagen").HasMaxLength(300);
        builder.Property(p => p.Habilitado).HasColumnName("habilitado");
        builder.Property(p => p.Activo).HasColumnName("activo");
    }
}
