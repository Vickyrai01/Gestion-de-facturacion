using Facturacion.Modules.Facturacion.Domain.Ejemplos.Adapter;

namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.Decorator;

public sealed class NotificadorConAuditoria(
    INotificadorFacturacion decorado,
    RegistroAuditoriaNotificaciones registro)
    : INotificadorFacturacion
{
    public ResultadoNotificacion Notificar(NotificacionFactura notificacion)
    {
        ArgumentNullException.ThrowIfNull(notificacion);

        var resultado = decorado.Notificar(notificacion);

        if (resultado.Enviada)
        {
            registro.Registrar(new AuditoriaNotificacion(
                notificacion.NumeroFactura,
                resultado.IdentificadorExterno));
        }

        return resultado;
    }
}
