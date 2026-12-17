using Almacen.SharedKernel;

namespace Compras.Domain.Entities;

public sealed class RequerimientoCompra : AggregateRoot<int>
{
    private readonly List<RequerimientoDetalle> _detalles = new();

    public int    SolicitanteId     { get; private set; }
    public bool   Aprobado          { get; private set; }
    public bool   Anulado           { get; private set; }
    public string? Observacion      { get; private set; }
    public DateTime FechaCreacion   { get; private set; }
    public decimal CostoTotalEstimado { get; private set; }

    public EstadoRequerimiento Estado =>
        Anulado  ? EstadoRequerimiento.ANULADO :
        Aprobado ? EstadoRequerimiento.APROBADO :
                   EstadoRequerimiento.PENDIENTE;

    public IReadOnlyList<RequerimientoDetalle> Detalles => _detalles.AsReadOnly();

    private RequerimientoCompra() { }

    public static RequerimientoCompra Crear(int solicitanteId, string? obs, DateTime ahora)
    {
        Guard.Positive(solicitanteId, nameof(solicitanteId));
        return new RequerimientoCompra
        {
            SolicitanteId      = solicitanteId,
            Aprobado           = false,
            Anulado            = false,
            Observacion        = obs ?? "Requerimiento de materiales",
            FechaCreacion      = ahora,
            CostoTotalEstimado = 0m
        };
    }

    public Result Aprobar(int usuarioId)
    {
        if (Aprobado || Anulado)
            return Result.Fail(ComprasErrors.TransicionInvalida);
        Aprobado = true;
        return Result.Ok();
    }

    public Result Anular()
    {
        if (Anulado)
            return Result.Fail(ComprasErrors.RequerimientoYaAnulado);
        Anulado = true;
        return Result.Ok();
    }

    public void AgregarDetalle(int productoId, decimal cantidad, string? obs)
        => _detalles.Add(RequerimientoDetalle.Crear(Id, productoId, cantidad, obs));

    public void SetId(int id) { Id = id; }
}
