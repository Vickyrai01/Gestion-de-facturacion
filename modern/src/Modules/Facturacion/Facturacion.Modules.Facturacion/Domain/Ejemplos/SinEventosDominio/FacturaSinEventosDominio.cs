using Facturacion.Modules.Facturacion.Domain.Ejemplos.Adapter;

namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.SinEventosDominio;

/// <summary>
/// Ejemplo deliberadamente incorrecto: la entidad mezcla el cambio de estado
/// con una llamada directa a infraestructura de notificaciones.
/// </summary>
public sealed class FacturaSinEventosDominio(
    string numero,
    int clienteId,
    decimal total,
    INotificadorFacturacion notificador)
{
    public string Numero { get; } = numero;
    public int ClienteId { get; } = clienteId;
    public decimal Total { get; } = total;
    public string Estado { get; private set; } = "PENDIENTE";

    public ResultadoNotificacion Emitir()
    {
        if (Estado != "PENDIENTE")
            throw new InvalidOperationException("Sólo se puede emitir una factura pendiente.");

        Estado = "EMITIDA";

        return notificador.Notificar(new NotificacionFactura(
            Numero,
            $"cliente-{ClienteId}@example.com",
            $"La factura {Numero} ha sido emitida por un total de {Total:0.00}."));
    }
}
