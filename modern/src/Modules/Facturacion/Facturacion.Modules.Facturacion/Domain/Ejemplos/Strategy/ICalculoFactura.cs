namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.Strategy;

public interface ICalculoFactura
{
    ResultadoCalculoFactura Calcular(IReadOnlyCollection<LineaFacturaCalculo> lineas);
}
