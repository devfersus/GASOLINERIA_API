using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Almacen.Infrastructure.Common.Persistence;

/// <summary>
/// Contexto único compartido por todos los módulos.
/// Las configuraciones de cada módulo se registran vía ApplyConfigurationsFromAssembly.
/// </summary>
public class AppDbContext : DbContext
{
    private readonly IEnumerable<IInterceptor> _interceptors;

    public AppDbContext(
        DbContextOptions<AppDbContext> options,
        IEnumerable<IInterceptor> interceptors)
        : base(options)
    {
        _interceptors = interceptors;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddInterceptors(_interceptors);
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Descubre y aplica IEntityTypeConfiguration de todos los ensamblados
        // de infraestructura cargados en el dominio de la aplicación
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies()
            .Where(a => a.FullName != null &&
                        (a.FullName.Contains(".Infrastructure") ||
                         a.FullName.Contains("Almacen.Infrastructure"))))
        {
            modelBuilder.ApplyConfigurationsFromAssembly(assembly);
        }
        base.OnModelCreating(modelBuilder);
    }
}
