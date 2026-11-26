namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.Adapter;

public sealed class ServicioNotificacionesFacturacion(INotificadorFacturacion notificador)
{
    public ResultadoNotificacion NotificarFacturaEmitida(
        string numeroFactura,
        string emailCliente,
        decimal total)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(numeroFactura);
        ArgumentException.ThrowIfNullOrWhiteSpace(emailCliente);

        var notificacion = new NotificacionFactura(
            numeroFactura,
            emailCliente,
            $"La factura {numeroFactura} ha sido emitida por un total de {total:0.00}.");

        return notificador.Notificar(notificacion);
    }
}
