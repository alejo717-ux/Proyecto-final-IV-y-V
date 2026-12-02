using System.Configuration;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace AutoTaller.Desktop.Infraestructura;

public sealed class ConsumidorApi
{
    private readonly HttpClient httpClient;
    private readonly JsonSerializerOptions jsonOptions;

    public ConsumidorApi()
    {
        string baseUrl = ConfigurationManager.AppSettings["ApiBaseUrl"] ?? "https://localhost:7001/api";
        if (!baseUrl.EndsWith('/'))
            baseUrl += "/";

        int timeoutSegundos = int.TryParse(ConfigurationManager.AppSettings["TimeoutSegundos"], out int t) && t > 0
            ? t
            : 15;

        httpClient = new HttpClient
        {
            BaseAddress = new Uri(baseUrl),
            Timeout = TimeSpan.FromSeconds(timeoutSegundos)
        };

        jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    private void AplicarToken()
    {
        if (!string.IsNullOrWhiteSpace(SesionUsuario.Token))
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SesionUsuario.Token);
        else
            httpClient.DefaultRequestHeaders.Authorization = null;
    }

    public async Task<T?> Obtener<T>(string rutaRelativa)
    {
        AplicarToken();
        using var respuesta = await httpClient.GetAsync(rutaRelativa.TrimStart('/'));
        await ValidarRespuesta(respuesta);
        return await respuesta.Content.ReadFromJsonAsync<T>(jsonOptions);
    }

    public async Task<TResponse?> Enviar<TRequest, TResponse>(
        HttpMethod metodo,
        string rutaRelativa,
        TRequest cuerpo)
    {
        AplicarToken();
        using var solicitud = new HttpRequestMessage(metodo, rutaRelativa.TrimStart('/'))
        {
            Content = JsonContent.Create(cuerpo, options: jsonOptions)
        };

        using var respuesta = await httpClient.SendAsync(solicitud);
        await ValidarRespuesta(respuesta);

        if (respuesta.StatusCode == System.Net.HttpStatusCode.NoContent)
            return default;

        return await respuesta.Content.ReadFromJsonAsync<TResponse>(jsonOptions);
    }

    public async Task EjecutarSinContenido(
        HttpMethod metodo,
        string rutaRelativa,
        object? cuerpo = null)
    {
        AplicarToken();
        using var solicitud = new HttpRequestMessage(metodo, rutaRelativa.TrimStart('/'));
        if (cuerpo is not null)
            solicitud.Content = JsonContent.Create(cuerpo, options: jsonOptions);

        using var respuesta = await httpClient.SendAsync(solicitud);
        await ValidarRespuesta(respuesta);
    }

    private static async Task ValidarRespuesta(HttpResponseMessage respuesta)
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

        if (!string.IsNullOrWhiteSpace(cuerpoError))
            mensaje = $"{mensaje}\n{cuerpoError}";

        throw new HttpRequestException(mensaje, null, respuesta.StatusCode);
    }
}
