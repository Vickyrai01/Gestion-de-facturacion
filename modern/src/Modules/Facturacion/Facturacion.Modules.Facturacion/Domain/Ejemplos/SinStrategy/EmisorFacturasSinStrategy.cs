using Facturacion.Modules.Facturacion.Domain.Ejemplos.Strategy;

namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.SinStrategy;

/// <summary>
/// Ejemplo deliberadamente incorrecto: el emisor conoce todas las variantes
/// y sus fórmulas en lugar de delegar el cálculo.
/// </summary>
public sealed class EmisorFacturasSinStrategy
{
    public ResultadoCalculoFactura Emitir(
        IReadOnlyCollection<LineaFacturaCalculo> lineas,
        TipoCalculoFactura tipoCalculo)
    {
        ArgumentNullException.ThrowIfNull(lineas);

        if (lineas.Count == 0)
            throw new ArgumentException("La factura debe tener al menos una línea.", nameof(lineas));

        var subtotal = Redondear(lineas.Sum(linea => linea.Importe));

        return tipoCalculo switch
        {
            TipoCalculoFactura.Estandar => CalcularEstandar(subtotal),
            TipoCalculoFactura.Especial => CalcularEspecial(subtotal),
            _ => throw new ArgumentOutOfRangeException(nameof(tipoCalculo))
        };
    }

    private static ResultadoCalculoFactura CalcularEstandar(decimal subtotal)
    {
        var impuestos = Redondear(subtotal * 0.21m);
        return new ResultadoCalculoFactura(subtotal, 0m, impuestos, subtotal + impuestos);
    }

    private static ResultadoCalculoFactura CalcularEspecial(decimal subtotal)
    {
        var descuento = Redondear(subtotal * 0.10m);
        var baseImponible = subtotal - descuento;
        var impuestos = Redondear(baseImponible * 0.10m);
        return new ResultadoCalculoFactura(subtotal, descuento, impuestos, baseImponible + impuestos);
    }

    private static decimal Redondear(decimal importe) =>
        decimal.Round(importe, 2, MidpointRounding.AwayFromZero);
}
