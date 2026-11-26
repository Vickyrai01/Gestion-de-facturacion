namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.Strategy;

public sealed record LineaFacturaCalculo(decimal PrecioUnitario, int Cantidad)
{
    public decimal Importe => PrecioUnitario * Cantidad;
}
