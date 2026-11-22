using Microsoft.AspNetCore.Mvc;
using YoPagoFrontEnd.Models;
using YoPagoFrontEnd.Services;

namespace YoPagoFrontEnd.Controllers;

public class EvtPagosPendientesController : Controller
{
    private readonly ProxyWSYopago _proxy;

    public EvtPagosPendientesController(ProxyWSYopago proxy) => _proxy = proxy;

    [HttpGet]
    public Task<IActionResult> Index(string? compra) => Mostrar(compra, null);

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Pagar(string numeroCompra)
    {
        var token = HttpContext.Session.GetString("token");
        if (token is null) return RedirectToAction("Index", "EvtLoginPagos");
        try
        {
            var r = await _proxy.PagarAsync(token, numeroCompra);
            var msg = r is null ? "No se encontró esa compra." : $"Pago de {numeroCompra} registrado. Recibirá la confirmación por SMS y correo.";
            return await Mostrar(null, msg);
        }
        catch (SesionInvalidaException) { return CerrarSesion(); }
        catch (HttpRequestException) { return await Mostrar(numeroCompra, "No se pudo procesar el pago. Intente de nuevo."); }
    }

    private async Task<IActionResult> Mostrar(string? compra, string? mensaje)
    {
        var token = HttpContext.Session.GetString("token");
        if (token is null) return RedirectToAction("Index", "EvtLoginPagos", new { compra });
        try
        {
            var vista = new PagosPendientesVista
            {
                Nombre = HttpContext.Session.GetString("nombre") ?? "",
                CompraResaltada = compra,
                Pendientes = await _proxy.PendientesAsync(token),
                Mensaje = mensaje
            };
            return View("PantallaPagosPendiente", vista);
        }
        catch (SesionInvalidaException) { return CerrarSesion(); }
        catch (HttpRequestException)
        {
            return View("PantallaPagosPendiente", new PagosPendientesVista
            {
                Nombre = HttpContext.Session.GetString("nombre") ?? "",
                Mensaje = "No se pudo contactar a YoPago. Recargue la página en unos segundos."
            });
        }
    }

    private IActionResult CerrarSesion()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "EvtLoginPagos");
    }
}
