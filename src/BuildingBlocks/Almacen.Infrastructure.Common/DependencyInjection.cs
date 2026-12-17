using Almacen.Application.Abstractions;
using Almacen.Infrastructure.Common.Interceptors;
using Almacen.Infrastructure.Common.Persistence;
using Almacen.Infrastructure.Common.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Almacen.Infrastructure.Common;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureCommon(
        this IServiceCollection services,
        IConfiguration config,
        Action<ModelBuilder>? configureModel = null)
    {
        // Interceptors
        services.AddScoped<IInterceptor, AuditSaveChangesInterceptor>();

        // DbContext
        services.AddDbContext<AppDbContext>((sp, options) =>
        {
            var connectionString = config.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("ConnectionString 'DefaultConnection' not configured.");

            options.UseNpgsql(connectionString, npg =>
            {
                npg.CommandTimeout(60);
            });

            options.UseSnakeCaseNamingConvention();
            options.AddInterceptors(sp.GetServices<IInterceptor>());
        });

        // Services
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IIdGenerator, IdGenerator>();
        services.AddSingleton<IClock, Clock>();
        services.AddSingleton<ITokenCache, InMemoryTokenCache>();
        services.AddSingleton<IFileStorage, LocalFileStorage>();
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();

        return services;
    }
}
