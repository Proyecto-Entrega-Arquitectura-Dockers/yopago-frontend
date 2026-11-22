namespace YoPagoFrontEnd.Models;

public record LoginResponse(string Token, string Nombre, string Cedula);
public record PagoPendiente(string NumeroCompra, string Cedula, decimal Valor, string Estado);
public record EstadoPago(string NumeroCompra, string Cedula, string Estado, decimal? ValorPagado);

public class LoginForm
{
    public string Cedula { get; set; } = "";
    public string Password { get; set; } = "";
}

public class PagosPendientesVista
{
    public string Nombre { get; set; } = "";
    public string? CompraResaltada { get; set; }
    public List<PagoPendiente> Pendientes { get; set; } = new();
    public string? Mensaje { get; set; }
}
