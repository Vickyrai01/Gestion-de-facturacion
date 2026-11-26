namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.EventosDominio;

public sealed class DispatcherEventosDominio(FacturaEmitidaHandler facturaEmitidaHandler)
{
    public void Publicar(IEnumerable<IEventoDominio> eventos)
    {
        ArgumentNullException.ThrowIfNull(eventos);

        foreach (var evento in eventos)
        {
            switch (evento)
            {
                case FacturaEmitida facturaEmitida:
                    facturaEmitidaHandler.Handle(facturaEmitida);
                    break;
                default:
                    throw new InvalidOperationException($"No existe handler para {evento.GetType().Name}.");
            }
        }
    }
}
