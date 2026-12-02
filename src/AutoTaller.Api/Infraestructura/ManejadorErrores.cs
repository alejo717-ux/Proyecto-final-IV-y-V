using System.Text.Json;
using AutoTaller.Entidades.Dtos.Comunes;
using AutoTaller.Negocio.Excepciones;
using AutoTaller.Negocio.Seguridad;
using Microsoft.AspNetCore.Diagnostics;
using MySqlConnector;

namespace AutoTaller.Api.Infraestructura;

public static class ManejadorErrores
{
    public static void UsarManejadorErroresGlobal(this WebApplication app)
    {
        app.UseExceptionHandler(manejador =>
        {
            manejador.Run(async contexto =>
            {
                var caracteristicaError = contexto.Features.Get<IExceptionHandlerFeature>();
                Exception? excepcion = caracteristicaError?.Error;

                if (excepcion is MySqlException exSql)
                {
                    excepcion = MapeadorErroresMySql.Mapear(exSql);
                }

                ProblemaApi problema = excepcion switch
                {
                    ValidacionException exVal => new ProblemaApi(
                        "https://tools.ietf.org/html/rfc9457",
                        "Error de validación de negocio",
                        exVal.CodigoHttp,
                        exVal.Message,
                        contexto.Request.Path,
                        contexto.TraceIdentifier,
                        exVal.Errores),
                    ExcepcionNegocio exNeg => new ProblemaApi(
                        "https://tools.ietf.org/html/rfc9457",
                        exNeg.CodigoError ?? "Error de negocio",
                        exNeg.CodigoHttp,
                        exNeg.Message,
                        contexto.Request.Path,
                        contexto.TraceIdentifier),
                    BadHttpRequestException exBad => new ProblemaApi(
                        "https://tools.ietf.org/html/rfc9457",
                        "Solicitud mal formada",
                        StatusCodes.Status400BadRequest,
                        string.IsNullOrWhiteSpace(exBad.Message)
                            ? "El cuerpo o los parámetros de la solicitud son inválidos."
                            : exBad.Message,
                        contexto.Request.Path,
                        contexto.TraceIdentifier),
                    _ => new ProblemaApi(
                        "https://tools.ietf.org/html/rfc9457",
                        "Error interno del servidor",
                        StatusCodes.Status500InternalServerError,
                        "Ocurrió un error inesperado en el servidor.",
                        contexto.Request.Path,
                        contexto.TraceIdentifier)
                };

                contexto.Response.StatusCode = problema.Status;
                contexto.Response.ContentType = "application/problem+json; charset=utf-8";

                var opcionesJson = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                await contexto.Response.WriteAsync(JsonSerializer.Serialize(problema, opcionesJson));
            });
        });
    }
}
