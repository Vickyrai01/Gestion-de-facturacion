namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.FactoryMethod;

public sealed class EmisorFacturaElectronica : EmisorFactura
{
    protected override IDocumentoFactura CrearDocumento() => new DocumentoFacturaElectronico();
}
