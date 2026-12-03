using Facturacion.BuildingBlocks.Infrastructure.Web;
using Facturacion.BuildingBlocks.Seguridad;
using Facturacion.Modules.Productos.Application;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Facturacion.Modules.Productos.Presentation;

public sealed record ProductoRequest(
    string? Codigo,
    string? Nombre,
    string? Descripcion,
    decimal PrecioUnitario,
    int Stock);

public static class ProductosEndpoints
{
    public static IEndpointRouteBuilder MapProductosEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/productos")
            .WithTags("Productos")
            .RequireAuthorization(Politicas.Operar);

        group.MapGet("", async ([FromServices] IServicioProductos servicio, CancellationToken cancellationToken) =>
            Results.Ok(await servicio.ListarAsync(cancellationToken)));

        group.MapGet("/activos", async ([FromServices] IServicioProductos servicio, CancellationToken cancellationToken) =>
            Results.Ok(await servicio.ListarActivosAsync(cancellationToken)));

        group.MapGet("/{id:int}", async (int id, [FromServices] IServicioProductos servicio, CancellationToken cancellationToken) =>
            (await servicio.ObtenerPorIdAsync(id, cancellationToken)).ToHttpResult());

        group.MapGet("/codigo/{codigo}", async (string codigo, [FromServices] IServicioProductos servicio, CancellationToken cancellationToken) =>
            (await servicio.ObtenerPorCodigoAsync(codigo, cancellationToken)).ToHttpResult());

        group.MapPost("", async (ProductoRequest request, [FromServices] IServicioProductos servicio, CancellationToken cancellationToken) =>
        {
            var resultado = await servicio.CrearAsync(AComando(request), cancellationToken);
            return resultado.EsExito
                ? Results.Created($"/api/productos/{resultado.Valor.Id}", resultado.Valor)
                : resultado.Error.ToHttpResult();
        }).RequireAuthorization(Politicas.Administrar);

        group.MapPut("/{id:int}", async (int id, ProductoRequest request, [FromServices] IServicioProductos servicio, CancellationToken cancellationToken) =>
            (await servicio.ActualizarAsync(id, AComando(request), cancellationToken)).ToHttpResult())
            .RequireAuthorization(Politicas.Administrar);

        group.MapPost("/{id:int}/desactivar", async (int id, [FromServices] IServicioProductos servicio, CancellationToken cancellationToken) =>
            (await servicio.DesactivarAsync(id, cancellationToken)).ToNoContentHttpResult())
            .RequireAuthorization(Politicas.Administrar);

        group.MapPatch("/{id:int}/desactivar", async (int id, [FromServices] IServicioProductos servicio, CancellationToken cancellationToken) =>
            (await servicio.DesactivarAsync(id, cancellationToken)).ToNoContentHttpResult())
            .RequireAuthorization(Politicas.Administrar);

        group.MapDelete("/{id:int}", async (int id, [FromServices] IServicioProductos servicio, CancellationToken cancellationToken) =>
            (await servicio.DesactivarAsync(id, cancellationToken)).ToNoContentHttpResult())
            .RequireAuthorization(Politicas.Administrar);

        return endpoints;
    }

    private static GuardarProductoComando AComando(ProductoRequest request) =>
        new(request.Codigo, request.Nombre, request.Descripcion, request.PrecioUnitario, request.Stock);
}
