using YoPagoFrontEnd.Services;

var builder = WebApplication.CreateBuilder(args);

// Frontend accesible localmente mediante NGINX.
builder.WebHost.ConfigureKestrel(o =>
    o.ListenLocalhost(builder.Configuration.GetValue("Puerto", 5200)));

builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(o =>
{
    o.IdleTimeout = TimeSpan.FromMinutes(30);
    o.Cookie.HttpOnly = true;
    o.Cookie.IsEssential = true;
    o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

builder.Services.AddHttpClient<ProxyWSYopago>(c =>
{
    c.BaseAddress = new Uri(
        builder.Configuration["BackEnd:BaseUrl"]
        ?? "http://localhost:5100");

    c.Timeout = TimeSpan.FromSeconds(10);
});

var app = builder.Build();

var pathBase = app.Configuration["PathBase"];

if (!string.IsNullOrEmpty(pathBase))
    app.UsePathBase(pathBase);

app.UseStaticFiles();
app.UseRouting();
app.UseSession();

app.MapControllerRoute(
    "default",
    "{controller=EvtLoginPagos}/{action=Index}/{id?}");

app.Run();
