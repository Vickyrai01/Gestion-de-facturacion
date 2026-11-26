namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.Cqrs;

public interface IRepositorioEscrituraFacturas
{
    FacturaCqrs Registrar(FacturaCqrs factura);
}

public interface IRepositorioLecturaFacturas
{
    FacturaResumenCqrs? ObtenerResumen(string numero);
}

public sealed class RepositorioFacturasMemoria :
    IRepositorioEscrituraFacturas,
    IRepositorioLecturaFacturas
{
    private readonly Dictionary<string, FacturaCqrs> facturas = new(StringComparer.OrdinalIgnoreCase);

    public FacturaCqrs Registrar(FacturaCqrs factura)
    {
        ArgumentNullException.ThrowIfNull(factura);

        if (!facturas.TryAdd(factura.Numero, factura))
            throw new InvalidOperationException($"La factura '{factura.Numero}' ya existe.");

        return factura;
    }

    public FacturaResumenCqrs? ObtenerResumen(string numero) =>
        facturas.TryGetValue(numero, out var factura)
            ? new FacturaResumenCqrs(factura.Numero, factura.ClienteId, factura.Total)
            : null;
}
