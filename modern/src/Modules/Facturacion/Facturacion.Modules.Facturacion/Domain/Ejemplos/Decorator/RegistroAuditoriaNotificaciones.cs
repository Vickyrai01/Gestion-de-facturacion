namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.Decorator;

public sealed class RegistroAuditoriaNotificaciones
{
    private readonly List<AuditoriaNotificacion> registros = [];

    public IReadOnlyCollection<AuditoriaNotificacion> Registros => registros.AsReadOnly();

    internal void Registrar(AuditoriaNotificacion auditoria) => registros.Add(auditoria);
}
