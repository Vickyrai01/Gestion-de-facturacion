using Facturacion.Modules.Facturacion.Domain.Ejemplos.Adapter;
using Facturacion.Modules.Facturacion.Domain.Ejemplos.Decorator;

namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.SinDecorator;

/// <summary>
/// Ejemplo deliberadamente incorrecto: acumula validación, envío y auditoría
/// en una única clase en lugar de componer responsabilidades.
/// </summary>
public sealed class ServicioNotificacionesSinDecorator(
    ProveedorExternoMock proveedor,
    RegistroAuditoriaNotificaciones registro)
{
    public ResultadoNotificacion Enviar(
        string numeroFactura,
        string emailCliente,
        decimal total)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(numeroFactura);

        if (string.IsNullOrWhiteSpace(emailCliente) || !emailCliente.Contains('@'))
            throw new ArgumentException("El destinatario no es válido.", nameof(emailCliente));

        var mensaje = new MensajeProveedorExterno(
            emailCliente,
            $"Factura emitida: {numeroFactura}",
            $"La factura {numeroFactura} ha sido emitida por un total de {total:0.00}.");

        var respuesta = proveedor.SendMessage(
            mensaje.To,
            mensaje.Subject,
            mensaje.Body);

        var resultado = new ResultadoNotificacion(respuesta.Success, respuesta.MessageId);

        if (resultado.Enviada)
        {
            registro.Registrar(new AuditoriaNotificacion(
                numeroFactura,
                resultado.IdentificadorExterno));
        }

        return resultado;
    }
}
