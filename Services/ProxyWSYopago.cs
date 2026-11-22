using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using YoPagoFrontEnd.Models;

namespace YoPagoFrontEnd.Services;

/// <summary>Sesión vencida o token rechazado por el backend (401).</summary>
public class SesionInvalidaException : Exception { }

/// <summary>Único punto de contacto del frontend con YoPagoBackEnd (máquina distinta).</summary>
public class ProxyWSYopago
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _http;

    public ProxyWSYopago(HttpClient http) => _http = http;

    public async Task<LoginResponse?> LoginAsync(string cedula, string password)
    {
        var r = await _http.PostAsJsonAsync("api/pagos/login", new { cedula, password });
        if (r.StatusCode == HttpStatusCode.Unauthorized) return null;
        r.EnsureSuccessStatusCode();
        return await r.Content.ReadFromJsonAsync<LoginResponse>(Json);
    }

    public async Task<List<PagoPendiente>> PendientesAsync(string token)
    {
        using var req = Con(HttpMethod.Get, "api/pagos/pendientes", token);
        var r = await _http.SendAsync(req);
        Revisar(r);
        return await r.Content.ReadFromJsonAsync<List<PagoPendiente>>(Json) ?? new();
    }

    public async Task<EstadoPago?> PagarAsync(string token, string numeroCompra)
    {
        using var req = Con(HttpMethod.Post, "api/pagos/pagar", token);
        req.Content = JsonContent.Create(new { numeroCompra });
        var r = await _http.SendAsync(req);
        if (r.StatusCode == HttpStatusCode.NotFound) return null;
        Revisar(r);
        return await r.Content.ReadFromJsonAsync<EstadoPago>(Json);
    }

    private static HttpRequestMessage Con(HttpMethod m, string url, string token)
    {
        var req = new HttpRequestMessage(m, url);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return req;
    }

    private static void Revisar(HttpResponseMessage r)
    {
        if (r.StatusCode == HttpStatusCode.Unauthorized) throw new SesionInvalidaException();
        r.EnsureSuccessStatusCode();
    }
}
