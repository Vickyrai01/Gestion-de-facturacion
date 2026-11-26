namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.Adapter;

public interface INotificadorFacturacion
{
    ResultadoNotificacion Notificar(NotificacionFactura notificacion);
}
