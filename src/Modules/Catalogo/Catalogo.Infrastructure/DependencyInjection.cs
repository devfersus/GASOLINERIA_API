using Catalogo.Application.Categorias;
using Catalogo.Application.Productos.ActualizarProducto;
using Catalogo.Application.Productos.CrearProducto;
using Catalogo.Application.Productos.ListarProductos;
using Catalogo.Application.Productos.ObtenerProducto;
using Catalogo.Infrastructure.Persistence;
using Catalogo.Infrastructure.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace Catalogo.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCatalogoModule(this IServiceCollection services)
    {
        services.AddScoped<IProductoRepository, ProductoRepository>();
        services.AddScoped<ICategoriaRepository, CategoriaRepository>();
        services.AddScoped<IProductoQueryService, ProductoQueryService>();
        services.AddScoped<IProductoFichaQueryService, ProductoQueryService>();
        services.AddScoped<ListarProductosUseCase>();
        services.AddScoped<ObtenerProductoUseCase>();
        services.AddScoped<CrearProductoUseCase>();
        services.AddScoped<ActualizarProductoUseCase>();
        services.AddScoped<ListarCategoriasUseCase>();
        services.AddScoped<CrearCategoriaUseCase>();
        services.AddScoped<ActualizarCategoriaUseCase>();
        return services;
    }
}
