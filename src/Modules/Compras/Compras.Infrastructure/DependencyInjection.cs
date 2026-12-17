using Compras.Application.Requerimientos;
using Compras.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace Compras.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddComprasModule(this IServiceCollection services)
    {
        services.AddScoped<IRequerimientoRepository, RequerimientoRepository>();
        services.AddScoped<ICompraRepository, CompraRepository>();
        services.AddScoped<CrearRequerimientoUseCase>();
        services.AddScoped<AprobarRequerimientoUseCase>();
        services.AddScoped<RegistrarCompraUseCase>();
        services.AddScoped<AnularRequerimientoUseCase>();
        services.AddScoped<AnularCompraUseCase>();
        return services;
    }
}
