using Combustible.Application.Abastecimientos;
using Combustible.Application.Tanques;
using Combustible.Infrastructure.Persistence;
using Combustible.Infrastructure.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace Combustible.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCombustibleModule(this IServiceCollection services)
    {
        services.AddScoped<ITanqueRepository, TanqueRepository>();
        services.AddScoped<IAbastecimientoRepository, AbastecimientoRepository>();
        services.AddScoped<IEstadoTanqueQueryService, EstadoTanqueQueryService>();
        services.AddScoped<RegistrarAbastecimientoUseCase>();
        services.AddScoped<EstadoTanqueUseCase>();
        services.AddScoped<CrearTanqueUseCase>();
        services.AddScoped<ActualizarTanqueUseCase>();
        services.AddScoped<EliminarTanqueUseCase>();
        services.AddScoped<ListarAbastecimientosUseCase>();
        return services;
    }
}
