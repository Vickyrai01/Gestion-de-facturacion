namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.Adapter;

public sealed record NotificacionFactura(
    string NumeroFactura,
    string Destinatario,
    string Mensaje);
