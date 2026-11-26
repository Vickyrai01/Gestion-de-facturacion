namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.Cqrs;

public sealed record RegistrarFacturaCommand(
    string Numero,
    int ClienteId,
    decimal Total);

public sealed class RegistrarFacturaCommandHandler(IRepositorioEscrituraFacturas repositorio)
{
    public FacturaCqrs Handle(RegistrarFacturaCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (string.IsNullOrWhiteSpace(command.Numero))
            throw new ArgumentException("El número de factura es obligatorio.", nameof(command));

        if (command.ClienteId <= 0)
            throw new ArgumentOutOfRangeException(nameof(command), "El cliente debe ser válido.");

        if (command.Total < 0m)
            throw new ArgumentOutOfRangeException(nameof(command), "El total no puede ser negativo.");

        return repositorio.Registrar(new FacturaCqrs(
            command.Numero,
            command.ClienteId,
            command.Total,
            DateTime.UtcNow));
    }
}
