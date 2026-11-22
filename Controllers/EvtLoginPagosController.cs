using Microsoft.AspNetCore.Mvc;
using YoPagoFrontEnd.Models;
using YoPagoFrontEnd.Services;

namespace YoPagoFrontEnd.Controllers;

public class EvtLoginPagosController : Controller
{
    private readonly ProxyWSYopago _proxy;

    public EvtLoginPagosController(ProxyWSYopago proxy) => _proxy = proxy;

    [HttpGet]
    public IActionResult Index(string? compra)
    {
        ViewBag.Compra = compra;
        return View("PantallaLoginPagos", new LoginForm());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(LoginForm form, string? compra)
    {
        ViewBag.Compra = compra;
        try
        {
            var r = await _proxy.LoginAsync(form.Cedula?.Trim() ?? "", form.Password ?? "");
            if (r is null)
            {
                ViewBag.Error = "Cédula o contraseña incorrecta.";
                return View("PantallaLoginPagos", new LoginForm { Cedula = form.Cedula ?? "" });
            }
            HttpContext.Session.SetString("token", r.Token);
            HttpContext.Session.SetString("nombre", r.Nombre);
            return RedirectToAction("Index", "EvtPagosPendientes", new { compra });
        }
        catch (HttpRequestException)
        {
            ViewBag.Error = "No se pudo contactar a YoPago. Intente de nuevo en unos segundos.";
            return View("PantallaLoginPagos", new LoginForm { Cedula = form.Cedula ?? "" });
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Salir()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index");
    }
}
