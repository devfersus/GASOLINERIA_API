using Microsoft.Extensions.DependencyInjection;
using Seguridad.Application.Auth.Login;
using Seguridad.Application.Auth.CambiarPassword;
using Seguridad.Application.Perfiles;
using Seguridad.Application.Ports;
using Seguridad.Application.Usuarios.ActualizarUsuario;
using Seguridad.Application.Usuarios.CrearUsuario;
using Seguridad.Application.Usuarios.ListarUsuarios;
using Seguridad.Domain.Usuarios;
using Seguridad.Domain.Perfiles;
using Seguridad.Infrastructure.Persistence;
using Seguridad.Infrastructure.Services;

namespace Seguridad.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddSeguridadModule(this IServiceCollection services)
    {
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IPerfilRepository, PerfilRepository>();
        services.AddScoped<IParametroRepository, ParametroRepository>();
        services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<LoginUseCase>();
        services.AddScoped<CambiarPasswordUseCase>();
        services.AddScoped<CrearUsuarioUseCase>();
        services.AddScoped<ListarUsuariosUseCase>();
        services.AddScoped<ActualizarUsuarioUseCase>();
        services.AddScoped<ListarPerfilesUseCase>();
        services.AddScoped<CrearPerfilUseCase>();
        services.AddScoped<ActualizarPerfilUseCase>();
        return services;
    }
}
