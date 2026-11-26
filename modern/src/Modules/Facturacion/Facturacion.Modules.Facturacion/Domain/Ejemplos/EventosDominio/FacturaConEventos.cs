namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.EventosDominio;

public sealed class FacturaConEventos(
    string numero,
    int clienteId,
    decimal total)
{
    private readonly List<IEventoDominio> eventosPendientes = [];

    public string Numero { get; } = numero;
    public int ClienteId { get; } = clienteId;
    public decimal Total { get; } = total;
    public string Estado { get; private set; } = "PENDIENTE";

    public IReadOnlyCollection<IEventoDominio> EventosPendientes => eventosPendientes.AsReadOnly();

    public void Emitir()
    {
        if (Estado != "PENDIENTE")
            throw new InvalidOperationException("Sólo se puede emitir una factura pendiente.");

        Estado = "EMITIDA";
        eventosPendientes.Add(new FacturaEmitida(
            Numero,
            ClienteId,
            Total,
            DateTime.UtcNow));
    }

    public IReadOnlyCollection<IEventoDominio> DesencolarEventos()
    {
        var eventos = eventosPendientes.ToArray();
        eventosPendientes.Clear();
        return eventos;
    }
}
