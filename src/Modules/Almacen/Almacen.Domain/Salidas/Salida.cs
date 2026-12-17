using Almacen.Domain.Solicitudes;
using Almacen.SharedKernel;

namespace Almacen.Domain.Salidas;

public enum EstadoSalida { ACTIVA, ANULADA }

public sealed class Salida : AggregateRoot<int>
{
    private readonly List<SalidaDetalle> _detalles = new();

    public int?    CarpetaId       { get; private set; }
    public int?    TrabajadorId    { get; private set; }
    public int?    EquipoId        { get; private set; }
    public int?    ClienteId       { get; private set; }
    public bool    Anulada         { get; private set; }
    public string? Observacion     { get; private set; }
    public DateTime FechaSalida    { get; private set; }
    public int?    UsuarioId       { get; private set; }
    public decimal Importe         { get; private set; }
    public int?    MantenimientoId { get; private set; }

    public EstadoSalida Estado => Anulada ? EstadoSalida.ANULADA : EstadoSalida.ACTIVA;

    public IReadOnlyList<SalidaDetalle> Detalles => _detalles.AsReadOnly();

    private Salida() { }

    public static Salida Crear(int? carpetaId, int trabajadorId,
        string? obs, DateTime fecha, int usuarioId)
    {
        return new Salida
        {
            CarpetaId    = carpetaId is null or 0 ? null : carpetaId,
            TrabajadorId = trabajadorId,
            Anulada      = false,
            Observacion  = obs,
            FechaSalida  = fecha,
            UsuarioId    = usuarioId,
            Importe      = 0m
        };
    }

    public void AgregarDetalle(int productoId, decimal cantidad, decimal costoUnitario)
    {
        Guard.Positive(productoId, nameof(productoId));
        Guard.Positive(cantidad, nameof(cantidad));
        _detalles.Add(SalidaDetalle.Crear(Id, productoId, cantidad, costoUnitario));
        Importe += cantidad * costoUnitario;
    }

    public Result Anular()
    {
        if (Anulada)
            return Result.Fail(AlmacenErrors.SalidaYaAnulada);
        Anulada = true;
        return Result.Ok();
    }

    public void SetId(int id) { Id = id; }
}
