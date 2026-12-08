using System.Configuration;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using AutoTaller.Entidades.Dtos.Comunes;

namespace AutoTaller.Desktop.Infraestructura;

public sealed class ConsumidorApi
{
    private static readonly HttpClient clienteHttp = CrearClienteHttp();
    private readonly JsonSerializerOptions jsonOptions;

    public ConsumidorApi()
    {
        jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    private static HttpClient CrearClienteHttp()
    {
        string baseUrl = ConfigurationManager.AppSettings["ApiBaseUrl"] ?? "https://localhost:7001/api";
        if (!baseUrl.EndsWith('/'))
            baseUrl += "/";

        int timeoutSegundos = int.TryParse(ConfigurationManager.AppSettings["TimeoutSegundos"], out int t) && t > 0
            ? t
            : 15;

        return new HttpClient
        {
            BaseAddress = new Uri(baseUrl),
            Timeout = TimeSpan.FromSeconds(timeoutSegundos)
        };
    }

    private static void AdjuntarToken(HttpRequestMessage solicitud)
    {
        if (!string.IsNullOrWhiteSpace(SesionUsuario.Token))
        {
            solicitud.Headers.Authorization = new AuthenticationHeaderValue("Bearer", SesionUsuario.Token);
        }
    }

    public async Task<T?> Obtener<T>(string rutaRelativa)
    {
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, rutaRelativa.TrimStart('/'));
        AdjuntarToken(solicitud);

        using var respuesta = await clienteHttp.SendAsync(solicitud);
        await ValidarRespuesta(respuesta, jsonOptions);
        return await respuesta.Content.ReadFromJsonAsync<T>(jsonOptions);
    }

    public async Task<TResponse?> Enviar<TRequest, TResponse>(
        HttpMethod metodo,
        string rutaRelativa,
        TRequest cuerpo)
    {
        using var solicitud = new HttpRequestMessage(metodo, rutaRelativa.TrimStart('/'))
        {
            Content = JsonContent.Create(cuerpo, options: jsonOptions)
        };
        AdjuntarToken(solicitud);

        using var respuesta = await clienteHttp.SendAsync(solicitud);
        await ValidarRespuesta(respuesta, jsonOptions);

        if (respuesta.StatusCode == System.Net.HttpStatusCode.NoContent)
            return default;

        return await respuesta.Content.ReadFromJsonAsync<TResponse>(jsonOptions);
    }

    public async Task EjecutarSinContenido(
        HttpMethod metodo,
        string rutaRelativa,
        object? cuerpo = null)
    {
        using var solicitud = new HttpRequestMessage(metodo, rutaRelativa.TrimStart('/'));
        if (cuerpo is not null)
            solicitud.Content = JsonContent.Create(cuerpo, options: jsonOptions);
        AdjuntarToken(solicitud);

        using var respuesta = await clienteHttp.SendAsync(solicitud);
        await ValidarRespuesta(respuesta, jsonOptions);
    }

    public async Task<byte[]> DescargarBytes(string rutaRelativa)
    {
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, rutaRelativa.TrimStart('/'));
        AdjuntarToken(solicitud);

        using var respuesta = await clienteHttp.SendAsync(solicitud);
        await ValidarRespuesta(respuesta, jsonOptions);
        return await respuesta.Content.ReadAsByteArrayAsync();
    }

    private static async Task ValidarRespuesta(HttpResponseMessage respuesta, JsonSerializerOptions opciones)
    {
        if (respuesta.IsSuccessStatusCode)
            return;

        string cuerpoError = await respuesta.Content.ReadAsStringAsync();
        int codigo = (int)respuesta.StatusCode;

        string mensaje = codigo switch
        {
            400 => "La solicitud enviada no es válida (400).",
            401 => "Sesión no válida o expirada. Inicia sesión nuevamente (401).",
            403 => "No tienes permiso para realizar esta acción (403).",
            404 => "El recurso solicitado no existe (404).",
            409 => "Conflicto de negocio o registro duplicado (409).",
            422 => "Los datos ingresados no cumplen las reglas de validación (422).",
            >= 500 => $"Error interno del servidor ({codigo}).",
            _ => $"Error HTTP {codigo}."
        };

        ProblemaApi? problema = null;
        if (!string.IsNullOrWhiteSpace(cuerpoError))
        {
            try
            {
                problema = JsonSerializer.Deserialize<ProblemaApi>(cuerpoError, opciones);
            }
            catch
            {
                problema = null;
            }
        }

        if (problema is not null)
        {
            if (!string.IsNullOrWhiteSpace(problema.Detail))
                mensaje = problema.Detail;

            if (problema.Errores is { Count: > 0 })
            {
                var lineasErrores = problema.Errores
                    .SelectMany(kv => kv.Value.Select(err => $"• {kv.Key}: {err}"));
                mensaje = $"{mensaje}\n{string.Join(Environment.NewLine, lineasErrores)}";
            }
        }

        throw new HttpRequestException(mensaje, null, respuesta.StatusCode);
    }
}
