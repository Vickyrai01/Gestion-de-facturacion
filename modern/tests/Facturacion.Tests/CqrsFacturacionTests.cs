using Facturacion.Modules.Facturacion.Domain.Ejemplos.Cqrs;
using Facturacion.Modules.Facturacion.Domain.Ejemplos.SinCqrs;
using Xunit;

namespace Facturacion.Tests;

public sealed class CqrsFacturacionTests
{
    [Fact]
    public void CQRS_separa_el_comando_de_escritura_y_la_consulta_de_lectura()
    {
        var repositorio = new RepositorioFacturasMemoria();
        var comando = new RegistrarFacturaCommandHandler(repositorio);
        var consulta = new ObtenerFacturaQueryHandler(repositorio);

        var registrada = comando.Handle(new RegistrarFacturaCommand("FAC-30", 7, 250m));
        var resumen = consulta.Handle(new ObtenerFacturaQuery("FAC-30"));

        Assert.Equal("FAC-30", registrada.Numero);
        Assert.NotEqual(default, registrada.FechaRegistroUtc);
        Assert.Equal(new FacturaResumenCqrs("FAC-30", 7, 250m), resumen);
    }

    [Fact]
    public void CQRS_puede_rechazar_un_comando_invalido_antes_de_escribir()
    {
        var repositorio = new RepositorioFacturasMemoria();
        var comando = new RegistrarFacturaCommandHandler(repositorio);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            comando.Handle(new RegistrarFacturaCommand("FAC-31", 0, 100m)));

        Assert.Null(new ObtenerFacturaQueryHandler(repositorio)
            .Handle(new ObtenerFacturaQuery("FAC-31")));
    }

    [Fact]
    public void Version_sin_CQRS_mezcla_registro_y_consulta_en_un_servicio()
    {
        var servicio = new ServicioFacturacionSinCqrs();

        servicio.RegistrarFactura("FAC-32", 8, 75m);
        var factura = servicio.ObtenerFactura("FAC-32");

        Assert.NotNull(factura);
        Assert.Equal(75m, factura.Total);
    }
}
