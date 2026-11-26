using Facturacion.Modules.Facturacion.Domain.Ejemplos.Adapter;

namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.EventosDominio;

public sealed class FacturaEmitidaHandler(INotificadorFacturacion notificador)
{
    public ResultadoNotificacion Handle(FacturaEmitida evento)
    {
        ArgumentNullException.ThrowIfNull(evento);

        return notificador.Notificar(new NotificacionFactura(
            evento.NumeroFactura,
            $"cliente-{evento.ClienteId}@example.com",
            $"La factura {evento.NumeroFactura} ha sido emitida por un total de {evento.Total:0.00}."));
    }
}
