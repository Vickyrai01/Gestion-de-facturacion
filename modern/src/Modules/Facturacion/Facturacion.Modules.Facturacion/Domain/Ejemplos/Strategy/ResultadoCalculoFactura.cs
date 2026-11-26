namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.Strategy;

public sealed record ResultadoCalculoFactura(
    decimal Subtotal,
    decimal Descuento,
    decimal Impuestos,
    decimal Total);
