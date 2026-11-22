using YoPagoFrontEnd.Services;

var builder = WebApplication.CreateBuilder(args);

// Frontend en 0.0.0.0:5200 (máquina 10.43.98.208). Solo presentación: toda la lógica vive en YoPagoBackEnd (otra máquina).
builder.WebHost.ConfigureKestrel(o => o.ListenAnyIP(builder.Configuration.GetValue("Puerto", 5200)));

builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(o =>
{
    o.IdleTimeout = TimeSpan.FromMinutes(30);
    o.Cookie.HttpOnly = true;
    o.Cookie.IsEssential = true;
});
builder.Services.AddHttpClient<ProxyWSYopago>(c =>
{
    c.BaseAddress = new Uri(builder.Configuration["BackEnd:BaseUrl"] ?? "http://10.43.98.199:5100");
    c.Timeout = TimeSpan.FromSeconds(10);
});

var app = builder.Build();

// NGINX publica este sitio bajo /yopago/ y NO quita el prefijo, por eso la app lo asume como base.
var pathBase = app.Configuration["PathBase"];
if (!string.IsNullOrEmpty(pathBase)) app.UsePathBase(pathBase);

app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.MapControllerRoute("default", "{controller=EvtLoginPagos}/{action=Index}/{id?}");
app.Run();
