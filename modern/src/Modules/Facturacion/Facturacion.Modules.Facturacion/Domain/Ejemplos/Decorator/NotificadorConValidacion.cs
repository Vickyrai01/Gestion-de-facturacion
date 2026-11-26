using Facturacion.Modules.Facturacion.Domain.Ejemplos.Adapter;

namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.Decorator;

public sealed class NotificadorConValidacion(INotificadorFacturacion decorado)
    : INotificadorFacturacion
{
    public ResultadoNotificacion Notificar(NotificacionFactura notificacion)
    {
        ArgumentNullException.ThrowIfNull(notificacion);

        if (string.IsNullOrWhiteSpace(notificacion.NumeroFactura))
            throw new ArgumentException("La notificación debe incluir el número de factura.", nameof(notificacion));

        if (string.IsNullOrWhiteSpace(notificacion.Destinatario) || !notificacion.Destinatario.Contains('@'))
            throw new ArgumentException("La notificación debe incluir un destinatario válido.", nameof(notificacion));

        if (string.IsNullOrWhiteSpace(notificacion.Mensaje))
            throw new ArgumentException("La notificación debe incluir un mensaje.", nameof(notificacion));

        return decorado.Notificar(notificacion);
    }
}
