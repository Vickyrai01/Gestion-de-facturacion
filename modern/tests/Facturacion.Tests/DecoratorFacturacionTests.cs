using Facturacion.Modules.Facturacion.Domain.Ejemplos.Adapter;
using Facturacion.Modules.Facturacion.Domain.Ejemplos.Decorator;
using Facturacion.Modules.Facturacion.Domain.Ejemplos.SinDecorator;
using Xunit;

namespace Facturacion.Tests;

public sealed class DecoratorFacturacionTests
{
    [Fact]
    public void Decorators_componen_validacion_auditoria_y_envio()
    {
        var proveedor = new ProveedorExternoMock();
        var registro = new RegistroAuditoriaNotificaciones();
        INotificadorFacturacion notificador = new ProveedorExternoNotificacionesAdapter(proveedor);
        notificador = new NotificadorConValidacion(notificador);
        notificador = new NotificadorConAuditoria(notificador, registro);
        var servicio = new ServicioNotificacionesFacturacion(notificador);

        var resultado = servicio.NotificarFacturaEmitida("FAC-20", "ana@example.com", 125.50m);

        Assert.True(resultado.Enviada);
        Assert.Single(proveedor.MensajesEnviados);
        var auditoria = Assert.Single(registro.Registros);
        Assert.Equal("FAC-20", auditoria.NumeroFactura);
        Assert.Equal("MOCK-0001", auditoria.IdentificadorExterno);
    }

    [Fact]
    public void Decorator_de_validacion_impide_enviar_un_destinatario_invalido()
    {
        var proveedor = new ProveedorExternoMock();
        INotificadorFacturacion notificador = new ProveedorExternoNotificacionesAdapter(proveedor);
        notificador = new NotificadorConValidacion(notificador);
        var servicio = new ServicioNotificacionesFacturacion(notificador);

        Assert.Throws<ArgumentException>(() =>
            servicio.NotificarFacturaEmitida("FAC-21", "destinatario-invalido", 80m));
        Assert.Empty(proveedor.MensajesEnviados);
    }

    [Fact]
    public void Version_sin_decorator_concentra_las_mismas_responsabilidades()
    {
        var proveedor = new ProveedorExternoMock();
        var registro = new RegistroAuditoriaNotificaciones();
        var servicio = new ServicioNotificacionesSinDecorator(proveedor, registro);

        var resultado = servicio.Enviar("FAC-22", "cliente@example.com", 80m);

        Assert.True(resultado.Enviada);
        Assert.Single(proveedor.MensajesEnviados);
        Assert.Single(registro.Registros);
    }
}
