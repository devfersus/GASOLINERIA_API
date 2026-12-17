using FluentAssertions;
using NetArchTest.Rules;

namespace Almacen.ArchitectureTests;

/// <summary>
/// Verifica que el dominio no dependa de capas de infraestructura.
/// </summary>
public sealed class ArchitectureTests
{
    private const string DomainNs = "Almacen.Domain";
    private const string ApplicationNs = "Almacen.Application";
    private const string InfrastructureNs = "Almacen.Infrastructure";

    [Fact]
    public void Domain_NoDependeDeInfrastructure()
    {
        var result = Types.InAssembly(typeof(Almacen.Domain.Solicitudes.Solicitud).Assembly)
            .ShouldNot().HaveDependencyOn("Microsoft.EntityFrameworkCore")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "El dominio no debe depender de EF Core");
    }

    [Fact]
    public void Domain_NoDependeDeApplication()
    {
        var result = Types.InAssembly(typeof(Almacen.Domain.Solicitudes.Solicitud).Assembly)
            .ShouldNot().HaveDependencyOn("Almacen.Application")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "El dominio no debe depender de la capa Application");
    }
}
