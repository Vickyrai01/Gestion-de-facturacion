namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.FactoryMethod;

public sealed record SolicitudFactura(
    string Numero,
    string Cliente,
    decimal Total);
