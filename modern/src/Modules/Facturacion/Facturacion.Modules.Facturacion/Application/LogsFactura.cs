using Microsoft.Extensions.Logging;

namespace Facturacion.Modules.Facturacion.Application;

/// <summary>
/// Eventos tipados y estables de Facturación.
/// EventId identifica el tipo de evento; FacturaId identifica la entidad.
/// </summary>
public static partial class LogsFactura
{
    [LoggerMessage(
        EventId = 2001,
        Level = LogLevel.Information,
        Message = "Factura {FacturaId} emitida por {Total}")]
    public static partial void FacturaEmitida(
        this ILogger logger,
        int facturaId,
        decimal total);

    [LoggerMessage(
        EventId = 2002,
        Level = LogLevel.Warning,
        Message = "Intento rechazado de emitir factura {FacturaId} en estado {Estado}")]
    public static partial void EmisionRechazada(
        this ILogger logger,
        int facturaId,
        string estado);

    [LoggerMessage(
        EventId = 2003,
        Level = LogLevel.Information,
        Message = "Factura {FacturaId} anulada por {Total}")]
    public static partial void FacturaAnulada(
        this ILogger logger,
        int facturaId,
        decimal total);
}
