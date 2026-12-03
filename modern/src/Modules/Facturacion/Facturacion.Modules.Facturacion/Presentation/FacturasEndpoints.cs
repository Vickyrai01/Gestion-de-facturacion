using System.Text.Json;
using Facturacion.BuildingBlocks.Infrastructure.Web;
using Facturacion.BuildingBlocks.Seguridad;
using Facturacion.Modules.Facturacion.Application;
using Facturacion.Modules.Facturacion.Domain;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Facturacion.Modules.Facturacion.Presentation;

public sealed record LineaFacturaRequest(int ProductoId, int Cantidad);

public sealed record CrearFacturaRequest(
    int ClienteId,
    IReadOnlyList<LineaFacturaRequest>? Detalles,
    decimal? TasaImpuestos = null);

public static class FacturasEndpoints
{
    public static IEndpointRouteBuilder MapFacturasEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/facturas")
            .WithTags("Facturación")
            .RequireAuthorization(Politicas.Operar);

        group.MapGet("", async (
            [FromQuery] int? clienteId,
            [FromQuery] string? estado,
            [FromServices] IServicioFacturacion servicio,
            CancellationToken cancellationToken) =>
            (await servicio.ConsultarAsync(clienteId, estado, cancellationToken)).ToHttpResult());

        group.MapGet("/{id:int}", async (
            int id,
            [FromServices] IServicioFacturacion servicio,
            CancellationToken cancellationToken) =>
            (await servicio.ObtenerPorIdAsync(id, cancellationToken)).ToHttpResult());

        group.MapGet("/formulario", async (
            [FromServices] IServicioFacturacion servicio,
            CancellationToken cancellationToken) =>
            Results.Ok(await servicio.ObtenerCatalogoFormularioAsync(cancellationToken)));

        group.MapPost("", async (
            CrearFacturaRequest request,
            [FromServices] IServicioFacturacion servicio,
            CancellationToken cancellationToken) =>
        {
            var lineas = request.Detalles?
                .Select(d => new LineaFacturaSolicitud(d.ProductoId, d.Cantidad))
                .ToList();

            var resultado = await servicio.CrearAsync(
                new CrearFacturaComando(request.ClienteId, lineas, request.TasaImpuestos),
                cancellationToken);

            return resultado.EsExito
                ? Results.Created($"/api/facturas/{resultado.Valor.Id}", resultado.Valor)
                : resultado.Error.ToHttpResult();
        });

        group.MapPost("/{id:int}/emitir", async (
            int id,
            [FromServices] IServicioFacturacion servicio,
            CancellationToken cancellationToken) =>
            (await servicio.EmitirAsync(id, cancellationToken)).ToHttpResult())
            .RequireAuthorization(Politicas.Administrar);

        group.MapPost("/{id:int}/anular", async (
            int id,
            [FromServices] IServicioFacturacion servicio,
            CancellationToken cancellationToken) =>
            (await servicio.AnularAsync(id, cancellationToken)).ToHttpResult())
            .RequireAuthorization(Politicas.Administrar);

        group.MapGet("/reportes", async (
            [FromServices] IServicioFacturacion servicio,
            CancellationToken cancellationToken) =>
            Results.Ok(await servicio.ReportePorEstadoAsync(cancellationToken)))
            .RequireAuthorization(Politicas.Administrar);

        group.MapGet("/pendientes", async (
            [FromServices] IServicioFacturacion servicio,
            CancellationToken cancellationToken) =>
            Results.Ok(new { cantidad = await servicio.ContarPendientesAsync(cancellationToken) }));

        group.MapGet("/exportar.ndjson", ExportarNdjsonAsync);

        return endpoints;
    }

    private static async Task ExportarNdjsonAsync(
        [FromQuery] int? clienteId,
        [FromQuery] string? estado,
        [FromServices] IServicioFacturacion servicio,
        HttpContext context,
        CancellationToken cancellationToken)
    {
        var estadoNormalizado = string.IsNullOrWhiteSpace(estado)
            ? null
            : EstadosFactura.Normalizar(estado);

        if (!string.IsNullOrWhiteSpace(estado) && estadoNormalizado is null)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(
                new ProblemDetails { Status = StatusCodes.Status400BadRequest, Title = "Estado inválido." },
                cancellationToken);
            return;
        }

        context.Response.ContentType = "application/x-ndjson; charset=utf-8";
        await foreach (var resumen in servicio
            .ExportarAsync(clienteId, estadoNormalizado, cancellationToken)
            .WithCancellation(cancellationToken))
        {
            await JsonSerializer.SerializeAsync(context.Response.Body, resumen, cancellationToken: cancellationToken);
            await context.Response.Body.WriteAsync("\n"u8.ToArray(), cancellationToken);
            await context.Response.Body.FlushAsync(cancellationToken);
        }
    }
}
