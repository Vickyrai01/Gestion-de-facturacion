namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.Strategy;

public sealed class CalculoFacturaEspecial : ICalculoFactura
{
    private const decimal TasaDescuento = 0.10m;
    private const decimal TasaImpuestos = 0.10m;

    public ResultadoCalculoFactura Calcular(IReadOnlyCollection<LineaFacturaCalculo> lineas)
    {
        var subtotal = Redondear(lineas.Sum(linea => linea.Importe));
        var descuento = Redondear(subtotal * TasaDescuento);
        var baseImponible = subtotal - descuento;
        var impuestos = Redondear(baseImponible * TasaImpuestos);

        return new ResultadoCalculoFactura(subtotal, descuento, impuestos, baseImponible + impuestos);
    }

    private static decimal Redondear(decimal importe) =>
        decimal.Round(importe, 2, MidpointRounding.AwayFromZero);
}
