namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.Strategy;

public sealed class CalculoFacturaEstandar : ICalculoFactura
{
    private const decimal TasaImpuestos = 0.21m;

    public ResultadoCalculoFactura Calcular(IReadOnlyCollection<LineaFacturaCalculo> lineas)
    {
        var subtotal = Redondear(lineas.Sum(linea => linea.Importe));
        var impuestos = Redondear(subtotal * TasaImpuestos);

        return new ResultadoCalculoFactura(subtotal, 0m, impuestos, subtotal + impuestos);
    }

    private static decimal Redondear(decimal importe) =>
        decimal.Round(importe, 2, MidpointRounding.AwayFromZero);
}
