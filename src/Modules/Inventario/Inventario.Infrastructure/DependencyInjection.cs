using Inventario.Application;
using Inventario.Infrastructure.Persistence;
using Inventario.Infrastructure.Queries;
using Inventario.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using Inventario.Application.Stock;
using Inventario.Application.Entradas;

namespace Inventario.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInventarioModule(this IServiceCollection services)
    {
        services.AddScoped<IStockService, StockService>();
        services.AddScoped<IStockQueryService, StockQueryService>();
        services.AddScoped<IMovimientoRepository, MovimientoRepository>();
        services.AddScoped<ListarStockUseCase>();
        services.AddScoped<RegistrarEntradaUseCase>();
        services.AddScoped<AjustarStockUseCase>();
        services.AddScoped<ListarMovimientosUseCase>();
        return services;
    }
}
