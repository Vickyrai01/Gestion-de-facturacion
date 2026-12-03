using Facturacion.BuildingBlocks.Infrastructure.Web;
using Facturacion.BuildingBlocks.Seguridad;
using Facturacion.Modules.Clientes.Application;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Facturacion.Modules.Clientes.Presentation;

public sealed record ClienteRequest(
    string? Nombre,
    string? Apellido,
    string? Documento,
    string? Email);

public static class ClientesEndpoints
{
    public static IEndpointRouteBuilder MapClientesEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/clientes")
            .WithTags("Clientes")
            .RequireAuthorization(Politicas.Operar);

        group.MapGet("", async ([FromServices] IServicioClientes servicio, CancellationToken cancellationToken) =>
            Results.Ok(await servicio.ListarAsync(cancellationToken)));

        group.MapGet("/{id:int}", async (int id, [FromServices] IServicioClientes servicio, CancellationToken cancellationToken) =>
            (await servicio.ObtenerPorIdAsync(id, cancellationToken)).ToHttpResult());

        group.MapGet("/documento/{documento}", async (string documento, [FromServices] IServicioClientes servicio, CancellationToken cancellationToken) =>
            (await servicio.ObtenerPorDocumentoAsync(documento, cancellationToken)).ToHttpResult());

        group.MapPost("", async (ClienteRequest request, [FromServices] IServicioClientes servicio, CancellationToken cancellationToken) =>
        {
            var resultado = await servicio.CrearAsync(
                new GuardarClienteComando(request.Nombre, request.Apellido, request.Documento, request.Email),
                cancellationToken);

            return resultado.EsExito
                ? Results.Created($"/api/clientes/{resultado.Valor.Id}", resultado.Valor)
                : resultado.Error.ToHttpResult();
        }).RequireAuthorization(Politicas.Administrar);

        group.MapPut("/{id:int}", async (int id, ClienteRequest request, [FromServices] IServicioClientes servicio, CancellationToken cancellationToken) =>
            (await servicio.ActualizarAsync(
                id,
                new GuardarClienteComando(request.Nombre, request.Apellido, request.Documento, request.Email),
                cancellationToken)).ToHttpResult())
            .RequireAuthorization(Politicas.Administrar);

        var desactivar = group.MapPost("/{id:int}/desactivar", async (int id, [FromServices] IServicioClientes servicio, CancellationToken cancellationToken) =>
            (await servicio.DesactivarAsync(id, cancellationToken)).ToNoContentHttpResult())
            .RequireAuthorization(Politicas.Administrar);

        group.MapPatch("/{id:int}/desactivar", async (int id, [FromServices] IServicioClientes servicio, CancellationToken cancellationToken) =>
            (await servicio.DesactivarAsync(id, cancellationToken)).ToNoContentHttpResult())
            .RequireAuthorization(Politicas.Administrar);

        group.MapDelete("/{id:int}", async (int id, [FromServices] IServicioClientes servicio, CancellationToken cancellationToken) =>
            (await servicio.DesactivarAsync(id, cancellationToken)).ToNoContentHttpResult())
            .RequireAuthorization(Politicas.Administrar);

        return endpoints;
    }
}
