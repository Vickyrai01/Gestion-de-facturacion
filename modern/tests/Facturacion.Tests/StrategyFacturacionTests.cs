using Facturacion.Modules.Facturacion.Domain.Ejemplos.SinStrategy;
using Facturacion.Modules.Facturacion.Domain.Ejemplos.Strategy;
using Xunit;

namespace Facturacion.Tests;

public sealed class StrategyFacturacionTests
{
    private static readonly LineaFacturaCalculo[] Lineas =
    [
        new(100m, 2),
        new(50m, 1)
    ];

    [Fact]
    public void Emisor_con_strategy_delega_en_calculo_estandar()
    {
        var emisor = new EmisorFacturas(new CalculoFacturaEstandar());

        var resultado = emisor.Emitir(Lineas);

        Assert.Equal(250m, resultado.Subtotal);
        Assert.Equal(0m, resultado.Descuento);
        Assert.Equal(52.50m, resultado.Impuestos);
        Assert.Equal(302.50m, resultado.Total);
    }

    [Fact]
    public void Emisor_con_strategy_delega_en_calculo_especial()
    {
        var emisor = new EmisorFacturas(new CalculoFacturaEspecial());

        var resultado = emisor.Emitir(Lineas);

        Assert.Equal(250m, resultado.Subtotal);
        Assert.Equal(25m, resultado.Descuento);
        Assert.Equal(22.50m, resultado.Impuestos);
        Assert.Equal(247.50m, resultado.Total);
    }

    [Fact]
    public void Emisor_sin_strategy_repite_los_mismos_resultados_con_condicionales()
    {
        var emisor = new EmisorFacturasSinStrategy();

        var estandar = emisor.Emitir(Lineas, TipoCalculoFactura.Estandar);
        var especial = emisor.Emitir(Lineas, TipoCalculoFactura.Especial);

        Assert.Equal(new ResultadoCalculoFactura(250m, 0m, 52.50m, 302.50m), estandar);
        Assert.Equal(new ResultadoCalculoFactura(250m, 25m, 22.50m, 247.50m), especial);
    }
}
