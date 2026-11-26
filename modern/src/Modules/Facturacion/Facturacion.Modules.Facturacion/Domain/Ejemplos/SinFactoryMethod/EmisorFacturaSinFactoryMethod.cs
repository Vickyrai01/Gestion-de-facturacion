using Facturacion.Modules.Facturacion.Domain.Ejemplos.FactoryMethod;

namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.SinFactoryMethod;

/// <summary>
/// Ejemplo deliberadamente incorrecto: el emisor decide el tipo,
/// instancia el producto y conoce todas sus variantes.
/// </summary>
public sealed class EmisorFacturaSinFactoryMethod
{
    public DocumentoFactura Emitir(
        SolicitudFactura solicitud,
        TipoDocumentoFactura tipoDocumento)
    {
        ArgumentNullException.ThrowIfNull(solicitud);

        if (string.IsNullOrWhiteSpace(solicitud.Numero))
            throw new ArgumentException("La factura debe tener número.", nameof(solicitud));

        if (solicitud.Total < 0m)
            throw new ArgumentOutOfRangeException(nameof(solicitud), "El total no puede ser negativo.");

        IDocumentoFactura documento = tipoDocumento switch
        {
            TipoDocumentoFactura.Pdf => new DocumentoFacturaPdf(),
            TipoDocumentoFactura.Electronico => new DocumentoFacturaElectronico(),
            _ => throw new ArgumentOutOfRangeException(nameof(tipoDocumento))
        };

        return documento.Generar(solicitud);
    }
}
