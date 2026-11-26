namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.FactoryMethod;

public abstract class EmisorFactura
{
    public DocumentoFactura Emitir(SolicitudFactura solicitud)
    {
        ArgumentNullException.ThrowIfNull(solicitud);

        if (string.IsNullOrWhiteSpace(solicitud.Numero))
            throw new ArgumentException("La factura debe tener número.", nameof(solicitud));

        if (solicitud.Total < 0m)
            throw new ArgumentOutOfRangeException(nameof(solicitud), "El total no puede ser negativo.");

        var documento = CrearDocumento();
        return documento.Generar(solicitud);
    }

    protected abstract IDocumentoFactura CrearDocumento();
}
