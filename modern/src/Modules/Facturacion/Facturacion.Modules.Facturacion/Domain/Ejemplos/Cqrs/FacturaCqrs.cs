namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.Cqrs;

public sealed record FacturaCqrs(
    string Numero,
    int ClienteId,
    decimal Total,
    DateTime FechaRegistroUtc);

public sealed record FacturaResumenCqrs(
    string Numero,
    int ClienteId,
    decimal Total);
