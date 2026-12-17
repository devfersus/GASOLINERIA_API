using Almacen.Application.Salidas;
using Almacen.Application.Solicitudes;
using Almacen.Infrastructure.Persistence;
using Almacen.Infrastructure.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace Almacen.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddAlmacenModule(this IServiceCollection services)
    {
        services.AddScoped<ISolicitudRepository, SolicitudRepository>();
        services.AddScoped<ISalidaRepository, SalidaRepository>();
        services.AddScoped<ISolicitudQueryService, SolicitudQueryService>();
        services.AddScoped<ISalidaQueryService, SalidaQueryService>();
        services.AddScoped<CrearSolicitudUseCase>();
        services.AddScoped<TransicionarSolicitudUseCase>();
        services.AddScoped<ListarSolicitudesUseCase>();
        services.AddScoped<RegistrarSalidaUseCase>();
        services.AddScoped<AnularSalidaUseCase>();
        services.AddScoped<ListarSalidasUseCase>();
        return services;
    }
}
