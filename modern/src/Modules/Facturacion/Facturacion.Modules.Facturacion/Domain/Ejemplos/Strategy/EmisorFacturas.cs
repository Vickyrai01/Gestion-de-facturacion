namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.Strategy;

public sealed class EmisorFacturas(ICalculoFactura calculo)
{
    public ResultadoCalculoFactura Emitir(IReadOnlyCollection<LineaFacturaCalculo> lineas)
    {
        ArgumentNullException.ThrowIfNull(lineas);

        if (lineas.Count == 0)
            throw new ArgumentException("La factura debe tener al menos una línea.", nameof(lineas));

        return calculo.Calcular(lineas);
    }
}
