namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.EventosDominio;

public sealed record FacturaEmitida(
    string NumeroFactura,
    int ClienteId,
    decimal Total,
    DateTime OcurridoEnUtc) : IEventoDominio;
