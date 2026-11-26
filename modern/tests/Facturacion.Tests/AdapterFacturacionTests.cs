using Facturacion.Modules.Facturacion.Domain.Ejemplos.Adapter;
using Facturacion.Modules.Facturacion.Domain.Ejemplos.SinAdapter;
using Xunit;

namespace Facturacion.Tests;

public sealed class AdapterFacturacionTests
{
    [Fact]
    public void Adapter_traduce_la_notificacion_al_formato_del_proveedor_externo()
    {
        var proveedor = new ProveedorExternoMock();
        var notificador = new ProveedorExternoNotificacionesAdapter(proveedor);
        var servicio = new ServicioNotificacionesFacturacion(notificador);

        var resultado = servicio.NotificarFacturaEmitida("FAC-10", "ana@example.com", 125.50m);

        var mensaje = Assert.Single(proveedor.MensajesEnviados);
        Assert.True(resultado.Enviada);
        Assert.Equal("MOCK-0001", resultado.IdentificadorExterno);
        Assert.Equal("ana@example.com", mensaje.To);
        Assert.Equal("Factura emitida: FAC-10", mensaje.Subject);
        Assert.Contains("FAC-10", mensaje.Body);
    }

    [Fact]
    public void Servicio_sin_adapter_usa_directamente_el_proveedor()
    {
        var proveedor = new ProveedorExternoMock();
        var servicio = new ServicioNotificacionesSinAdapter(proveedor);

        var resultado = servicio.EnviarNotificacion("FAC-11", "cliente@example.com", 80m);

        var mensaje = Assert.Single(proveedor.MensajesEnviados);
        Assert.True(resultado.Enviada);
        Assert.Equal("Factura emitida: FAC-11", mensaje.Subject);
    }

    [Fact]
    public void Servicio_correcto_puede_probarse_con_un_notificador_falso()
    {
        var notificador = new NotificadorFalso();
        var servicio = new ServicioNotificacionesFacturacion(notificador);

        var resultado = servicio.NotificarFacturaEmitida("FAC-12", "cliente@example.com", 50m);

        Assert.Equal(new ResultadoNotificacion(true, "FAKE-001"), resultado);
        Assert.Equal("FAC-12", notificador.Notificacion!.NumeroFactura);
        Assert.Equal("cliente@example.com", notificador.Notificacion.Destinatario);
    }

    private sealed class NotificadorFalso : INotificadorFacturacion
    {
        public NotificacionFactura? Notificacion { get; private set; }

        public ResultadoNotificacion Notificar(NotificacionFactura notificacion)
        {
            Notificacion = notificacion;
            return new ResultadoNotificacion(true, "FAKE-001");
        }
    }
}
