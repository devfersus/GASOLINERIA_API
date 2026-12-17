using Maquinaria.Application.Equipos;
using Maquinaria.Application.Mantenimientos;
using Maquinaria.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace Maquinaria.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddMaquinariaModule(this IServiceCollection services)
    {
        services.AddScoped<IEquipoRepository, EquipoRepository>();
        services.AddScoped<IMantenimientoRepository, MantenimientoRepository>();
        services.AddScoped<CrearEquipoUseCase>();
        services.AddScoped<ListarEquiposUseCase>();
        services.AddScoped<RegistrarMantenimientoUseCase>();
        services.AddScoped<ActualizarEquipoUseCase>();
        services.AddScoped<ListarMantenimientosUseCase>();
        return services;
    }
}
