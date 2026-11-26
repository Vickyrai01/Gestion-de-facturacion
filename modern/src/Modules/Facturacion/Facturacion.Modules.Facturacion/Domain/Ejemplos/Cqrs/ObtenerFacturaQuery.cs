namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.Cqrs;

public sealed record ObtenerFacturaQuery(string Numero);

public sealed class ObtenerFacturaQueryHandler(IRepositorioLecturaFacturas repositorio)
{
    public FacturaResumenCqrs? Handle(ObtenerFacturaQuery query)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (string.IsNullOrWhiteSpace(query.Numero))
            throw new ArgumentException("El número de factura es obligatorio.", nameof(query));

        return repositorio.ObtenerResumen(query.Numero);
    }
}
