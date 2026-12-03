using Facturacion.BuildingBlocks.Resultados;
using Microsoft.AspNetCore.Http;

namespace Facturacion.BuildingBlocks.Infrastructure.Web;

/// <summary>
/// Traduce resultados de casos de uso a respuestas HTTP de Minimal API.
/// </summary>
public static class ResultHttpExtensions
{
    public static IResult ToHttpResult(this Error error)
    {
        var statusCode = ObtenerStatusCode(error.Tipo);
        return Results.Problem(
            statusCode: statusCode,
            title: error.Mensaje,
            detail: error.Mensaje,
            extensions: new Dictionary<string, object?> { ["codigo"] = error.Codigo });
    }

    public static IResult ToHttpResult<T>(this Result<T> result) =>
        result.EsExito ? Results.Ok(result.Valor) : result.Error.ToHttpResult();

    public static IResult ToNoContentHttpResult(this Result result) =>
        result.EsExito ? Results.NoContent() : result.Error.ToHttpResult();

    public static int ObtenerStatusCode(TipoError tipo) => tipo switch
    {
        TipoError.Validacion => StatusCodes.Status400BadRequest,
        TipoError.NoEncontrado => StatusCodes.Status404NotFound,
        TipoError.Conflicto => StatusCodes.Status409Conflict,
        TipoError.NoAutorizado => StatusCodes.Status401Unauthorized,
        TipoError.LimiteExcedido => StatusCodes.Status429TooManyRequests,
        _ => StatusCodes.Status400BadRequest
    };
}

