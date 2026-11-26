using Facturacion.Modules.Facturacion.Domain.Ejemplos.FactoryMethod;
using Facturacion.Modules.Facturacion.Domain.Ejemplos.SinFactoryMethod;
using Xunit;

namespace Facturacion.Tests;

public sealed class FactoryMethodFacturacionTests
{
    private static readonly SolicitudFactura Solicitud =
        new("FAC-0000000001", "Ana García", 302.50m);

    [Fact]
    public void Factory_method_crea_un_documento_pdf()
    {
        EmisorFactura emisor = new EmisorFacturaPdf();

        var documento = emisor.Emitir(Solicitud);

        Assert.Equal("FAC-0000000001", documento.Numero);
        Assert.Equal("PDF", documento.Formato);
        Assert.Contains("Ana García", documento.Contenido);
        Assert.Contains("302.50", documento.Contenido);
    }

    [Fact]
    public void Factory_method_crea_un_documento_electronico()
    {
        EmisorFactura emisor = new EmisorFacturaElectronica();

        var documento = emisor.Emitir(Solicitud);

        Assert.Equal("ELECTRONICO", documento.Formato);
        Assert.Contains("<factura", documento.Contenido);
        Assert.Contains("FAC-0000000001", documento.Contenido);
    }

    [Fact]
    public void Version_sin_factory_method_produce_los_mismos_documentos_con_switch()
    {
        var emisor = new EmisorFacturaSinFactoryMethod();

        var pdf = emisor.Emitir(Solicitud, TipoDocumentoFactura.Pdf);
        var electronico = emisor.Emitir(Solicitud, TipoDocumentoFactura.Electronico);

        Assert.Equal("PDF", pdf.Formato);
        Assert.Equal("ELECTRONICO", electronico.Formato);
        Assert.Equal(Solicitud.Numero, pdf.Numero);
        Assert.Equal(Solicitud.Numero, electronico.Numero);
    }
}
