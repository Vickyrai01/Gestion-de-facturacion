using Facturacion.Modules.Facturacion.Domain.Ejemplos.Cqrs;

namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.SinCqrs;

/// <summary>
/// Ejemplo deliberadamente incorrecto: una única clase mezcla escritura,
/// lectura, validación y el modelo completo de persistencia.
/// </summary>
public sealed class ServicioFacturacionSinCqrs
{
    private readonly Dictionary<string, FacturaCqrs> facturas = new(StringComparer.OrdinalIgnoreCase);

    public FacturaCqrs RegistrarFactura(
        string numero,
        int clienteId,
        decimal total)
    {
        if (string.IsNullOrWhiteSpace(numero))
            throw new ArgumentException("El número de factura es obligatorio.", nameof(numero));

        if (clienteId <= 0)
            throw new ArgumentOutOfRangeException(nameof(clienteId));

        if (total < 0m)
            throw new ArgumentOutOfRangeException(nameof(total));

        var factura = new FacturaCqrs(numero, clienteId, total, DateTime.UtcNow);

        if (!facturas.TryAdd(numero, factura))
            throw new InvalidOperationException($"La factura '{numero}' ya existe.");

        return factura;
    }

    public FacturaCqrs? ObtenerFactura(string numero) =>
        facturas.TryGetValue(numero, out var factura) ? factura : null;
}
