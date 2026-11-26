namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.FactoryMethod;

public sealed class EmisorFacturaPdf : EmisorFactura
{
    protected override IDocumentoFactura CrearDocumento() => new DocumentoFacturaPdf();
}
