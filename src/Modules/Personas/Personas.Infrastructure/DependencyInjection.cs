using Microsoft.Extensions.DependencyInjection;
using Personas.Application.Carpetas;
using Personas.Application.Proveedores;
using Personas.Application.Trabajadores;
using Personas.Infrastructure.Persistence;

namespace Personas.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPersonasModule(this IServiceCollection services)
    {
        services.AddScoped<ITrabajadorRepository, TrabajadorRepository>();
        services.AddScoped<ICarpetaRepository, CarpetaRepository>();
        services.AddScoped<IProveedorRepository, ProveedorRepository>();
        services.AddScoped<IPersonaRepository, PersonaRepository>();
        services.AddScoped<IPersonaQueryService, PersonaQueryService>();
        services.AddScoped<CrearTrabajadorUseCase>();
        services.AddScoped<ListarTrabajadoresUseCase>();
        services.AddScoped<CrearCarpetaUseCase>();
        services.AddScoped<ListarProveedoresUseCase>();
        services.AddScoped<CrearProveedorUseCase>();
        services.AddScoped<ActualizarProveedorUseCase>();
        return services;
    }
}
