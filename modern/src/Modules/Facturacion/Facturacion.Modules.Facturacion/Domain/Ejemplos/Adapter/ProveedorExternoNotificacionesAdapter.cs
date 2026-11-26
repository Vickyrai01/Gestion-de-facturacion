namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.Adapter;

public sealed class ProveedorExternoNotificacionesAdapter(ProveedorExternoMock proveedor)
    : INotificadorFacturacion
{
    public ResultadoNotificacion Notificar(NotificacionFactura notificacion)
    {
        ArgumentNullException.ThrowIfNull(notificacion);

        var respuesta = proveedor.SendMessage(
            to: notificacion.Destinatario,
            subject: $"Factura emitida: {notificacion.NumeroFactura}",
            body: notificacion.Mensaje);

        return new ResultadoNotificacion(respuesta.Success, respuesta.MessageId);
    }
}
