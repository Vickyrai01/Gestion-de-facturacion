namespace Facturacion.Modules.Facturacion.Domain.Ejemplos.Adapter;

public sealed record MensajeProveedorExterno(
    string To,
    string Subject,
    string Body);

public sealed record RespuestaProveedorExterno(
    bool Success,
    string MessageId);

public sealed class ProveedorExternoMock
{
    private readonly List<MensajeProveedorExterno> mensajes = [];

    public IReadOnlyCollection<MensajeProveedorExterno> MensajesEnviados => mensajes.AsReadOnly();

    public RespuestaProveedorExterno SendMessage(
        string to,
        string subject,
        string body)
    {
        var mensaje = new MensajeProveedorExterno(to, subject, body);
        mensajes.Add(mensaje);

        return new RespuestaProveedorExterno(
            Success: true,
            MessageId: $"MOCK-{mensajes.Count:D4}");
    }
}
