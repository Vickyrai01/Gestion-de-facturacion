using System.Security.Claims;
using Facturacion.BuildingBlocks.Infrastructure.Web;
using Facturacion.BuildingBlocks.Seguridad;
using Facturacion.Modules.Usuarios.Application;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Facturacion.Modules.Usuarios.Presentation;

public sealed record LoginRequest(string? NombreUsuario, string? Password);

public sealed record IdentidadActualResponse(
    string Id,
    string? NombreUsuario,
    IReadOnlyList<string> Roles);

public sealed record CrearUsuarioRequest(
    string? NombreUsuario,
    string? Password,
    string? Rol);

public sealed record ActualizarUsuarioRequest(
    string? Rol,
    string? NuevoPassword,
    bool? Activo);

public static class UsuariosEndpoints
{
    public static IEndpointRouteBuilder MapUsuariosEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var auth = endpoints.MapGroup("/api/auth").WithTags("Autenticación");

        auth.MapPost("/login", async (
            LoginRequest request,
            [FromServices] IServicioUsuarios servicio,
            CancellationToken cancellationToken) =>
            (await servicio.LoginAsync(
                new LoginComando(request.NombreUsuario, request.Password),
                cancellationToken)).ToHttpResult())
            .AllowAnonymous();

        auth.MapGet("/yo", (ClaimsPrincipal usuario) =>
        {
            var id = usuario.FindFirst("sub")?.Value
                     ?? usuario.FindFirst(ClaimTypes.NameIdentifier)?.Value
                     ?? string.Empty;
            var roles = usuario.FindAll(ClaimTypes.Role).Select(c => c.Value).Distinct().ToList();
            return Results.Ok(new IdentidadActualResponse(id, usuario.Identity?.Name, roles));
        }).RequireAuthorization();

        var usuarios = endpoints.MapGroup("/api/usuarios")
            .WithTags("Usuarios")
            .RequireAuthorization(Politicas.Administrar);

        usuarios.MapGet("", async ([FromServices] IServicioUsuarios servicio, CancellationToken cancellationToken) =>
            Results.Ok(await servicio.ListarAsync(cancellationToken)));

        usuarios.MapGet("/{id:int}", async (int id, [FromServices] IServicioUsuarios servicio, CancellationToken cancellationToken) =>
            (await servicio.ObtenerPorIdAsync(id, cancellationToken)).ToHttpResult());

        usuarios.MapPost("", async (
            CrearUsuarioRequest request,
            [FromServices] IServicioUsuarios servicio,
            CancellationToken cancellationToken) =>
        {
            var resultado = await servicio.CrearAsync(
                new CrearUsuarioComando(request.NombreUsuario, request.Password, request.Rol),
                cancellationToken);
            return resultado.EsExito
                ? Results.Created($"/api/usuarios/{resultado.Valor.Id}", resultado.Valor)
                : resultado.Error.ToHttpResult();
        });

        usuarios.MapPut("/{id:int}", async (
            int id,
            ActualizarUsuarioRequest request,
            [FromServices] IServicioUsuarios servicio,
            CancellationToken cancellationToken) =>
            (await servicio.ActualizarAsync(
                id,
                new ActualizarUsuarioComando(request.Rol, request.NuevoPassword, request.Activo),
                cancellationToken)).ToHttpResult());

        usuarios.MapPost("/{id:int}/desactivar", async (
            int id,
            [FromServices] IServicioUsuarios servicio,
            CancellationToken cancellationToken) =>
            (await servicio.DesactivarAsync(id, cancellationToken)).ToNoContentHttpResult());

        usuarios.MapDelete("/{id:int}", async (
            int id,
            [FromServices] IServicioUsuarios servicio,
            CancellationToken cancellationToken) =>
            (await servicio.DesactivarAsync(id, cancellationToken)).ToNoContentHttpResult());

        return endpoints;
    }
}
