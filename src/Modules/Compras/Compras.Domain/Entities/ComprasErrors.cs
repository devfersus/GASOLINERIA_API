using Almacen.SharedKernel;

namespace Compras.Domain.Entities;

public static class ComprasErrors
{
    public static readonly Error RequerimientoNoEncontrado = new("Compras.ReqNoEncontrado", "El requerimiento no existe.");
    public static readonly Error CompraNoEncontrada        = new("Compras.CompraNoEncontrada", "La compra no existe.");
    public static readonly Error TransicionInvalida        = new("Compras.TransicionInvalida", "Transicion de estado no permitida.");
    public static readonly Error RequerimientoYaAnulado    = new("Compras.ReqYaAnulado", "El requerimiento ya fue anulado.");
    public static readonly Error CompraYaAnulada           = new("Compras.CompraYaAnulada", "La compra ya fue anulada.");
}
