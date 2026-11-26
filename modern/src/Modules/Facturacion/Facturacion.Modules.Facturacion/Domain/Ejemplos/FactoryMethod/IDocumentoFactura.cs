namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.FactoryMethod;

public interface IDocumentoFactura
{
    DocumentoFactura Generar(SolicitudFactura solicitud);
}
