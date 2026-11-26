using System.Globalization;

namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.FactoryMethod;

public sealed class DocumentoFacturaPdf : IDocumentoFactura
{
    public DocumentoFactura Generar(SolicitudFactura solicitud) =>
        new(
            solicitud.Numero,
            "PDF",
            $"Factura {solicitud.Numero} para {solicitud.Cliente}: {solicitud.Total.ToString("0.00", CultureInfo.InvariantCulture)}");
}
