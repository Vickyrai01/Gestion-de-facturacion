using System.Globalization;

namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.FactoryMethod;

public sealed class DocumentoFacturaElectronico : IDocumentoFactura
{
    public DocumentoFactura Generar(SolicitudFactura solicitud) =>
        new(
            solicitud.Numero,
            "ELECTRONICO",
            $"<factura numero=\"{solicitud.Numero}\" cliente=\"{solicitud.Cliente}\" total=\"{solicitud.Total.ToString("0.00", CultureInfo.InvariantCulture)}\" />");
}
