using Facturacion.Modules.Facturacion.Domain.Ejemplos.Adapter;
using Facturacion.Modules.Facturacion.Domain.Ejemplos.EventosDominio;
using Facturacion.Modules.Facturacion.Domain.Ejemplos.SinEventosDominio;
using Xunit;

namespace Facturacion.Tests;

public sealed class EventosDominioFacturacionTests
{
    [Fact]
    public void La_entidad_registra_FacturaEmitida_y_el_handler_notifica_fuera_de_ella()
    {
        var proveedor = new ProveedorExternoMock();
        var notificador = new ProveedorExternoNotificacionesAdapter(proveedor);
        var factura = new FacturaConEventos("FAC-40", 9, 150m);
        var dispatcher = new DispatcherEventosDominio(new FacturaEmitidaHandler(notificador));

        factura.Emitir();

        Assert.Equal("EMITIDA", factura.Estado);
        var evento = Assert.IsType<FacturaEmitida>(Assert.Single(factura.EventosPendientes));
        Assert.Equal("FAC-40", evento.NumeroFactura);
        Assert.Empty(proveedor.MensajesEnviados);

        dispatcher.Publicar(factura.DesencolarEventos());

        Assert.Empty(factura.EventosPendientes);
        Assert.Single(proveedor.MensajesEnviados);
    }

    [Fact]
    public void El_evento_se_publica_una_sola_vez_al_desencolarse()
    {
        var factura = new FacturaConEventos("FAC-41", 10, 90m);

        factura.Emitir();
        var primeraLectura = factura.DesencolarEventos();
        var segundaLectura = factura.DesencolarEventos();

        Assert.Single(primeraLectura);
        Assert.Empty(segundaLectura);
    }

    [Fact]
    public void Version_sin_eventos_de_dominio_notifica_dentro_de_Emitir()
    {
        var proveedor = new ProveedorExternoMock();
        var notificador = new ProveedorExternoNotificacionesAdapter(proveedor);
        var factura = new FacturaSinEventosDominio("FAC-42", 11, 90m, notificador);

        var resultado = factura.Emitir();

        Assert.True(resultado.Enviada);
        Assert.Equal("EMITIDA", factura.Estado);
        Assert.Single(proveedor.MensajesEnviados);
    }
}
