using Facturacion.Modules.Facturacion.Domain.Ejemplos.Adapter;

namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.SinAdapter;

/// <summary>
/// Ejemplo deliberadamente incorrecto: Facturación conoce el DTO,
/// el nombre del método y la respuesta del proveedor externo.
/// </summary>
public sealed class ServicioNotificacionesSinAdapter(ProveedorExternoMock proveedor)
{
    public ResultadoNotificacion EnviarNotificacion(
        string numeroFactura,
        string emailCliente,
        decimal total)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(numeroFactura);
        ArgumentException.ThrowIfNullOrWhiteSpace(emailCliente);

        var mensaje = new MensajeProveedorExterno(
            To: emailCliente,
            Subject: $"Factura emitida: {numeroFactura}",
            Body: $"La factura {numeroFactura} ha sido emitida por un total de {total:0.00}.");

        var respuesta = proveedor.SendMessage(
            mensaje.To,
            mensaje.Subject,
            mensaje.Body);

        return new ResultadoNotificacion(respuesta.Success, respuesta.MessageId);
    }
}
