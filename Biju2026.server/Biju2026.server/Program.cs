using System.Threading.RateLimiting;
using Biju2026.BD.Datos;
using Biju2026.Repositorio;
using Biju2026.server.Seguridad;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

#region Servicios

// Conexión a SQL Server
var connectionString = builder.Configuration.GetConnectionString("connSql")
    ?? throw new InvalidOperationException("La conexión a la base de datos no funciona.");

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddSwaggerGen();

// Controladores de la API y páginas que necesita Blazor WebAssembly
builder.Services.AddControllers().AddJsonOptions(opciones =>
{
    opciones.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});
builder.Services.AddRazorPages();

// Inicio de sesión con cookie. La cookie no puede leerse desde JavaScript (HttpOnly) y no se
// envía desde otros sitios (SameSite). Si falta la sesión, la API contesta 401 en vez de redirigir.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opciones =>
    {
        opciones.Cookie.Name = "safetypin.sesion";
        opciones.Cookie.HttpOnly = true;
        opciones.Cookie.SameSite = SameSiteMode.Lax;
        opciones.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        opciones.ExpireTimeSpan = TimeSpan.FromDays(14);
        opciones.SlidingExpiration = true;
        opciones.Events.OnRedirectToLogin = contexto =>
        {
            contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        opciones.Events.OnRedirectToAccessDenied = contexto =>
        {
            contexto.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });
builder.Services.AddAuthorization();

// Máximo de 8 intentos de login por minuto desde cada dirección
builder.Services.AddRateLimiter(opciones =>
{
    opciones.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    opciones.AddPolicy("login", contexto => RateLimitPartition.GetFixedWindowLimiter(
        contexto.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 8,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        }));

    // Máximo de 6 pedidos de la tienda cada 10 minutos desde cada dirección
    opciones.AddPolicy("pedido", contexto => RateLimitPartition.GetFixedWindowLimiter(
        contexto.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 6,
            Window = TimeSpan.FromMinutes(10),
            QueueLimit = 0
        }));
});

// Repositorios
builder.Services.AddScoped<IProductoRepositorio, ProductoRepositorio>();
builder.Services.AddScoped<IClienteRepositorio, ClienteRepositorio>();
builder.Services.AddScoped<IVentaRepositorio, VentaRepositorio>();
builder.Services.AddScoped(typeof(IRepositorio<>), typeof(Repositorio<>));

#endregion

var app = builder.Build();

// Solo para diagnosticar el hosting: si Diagnostico:MostrarErrores = true se muestra el error real.
// Dejarlo en false (o sin escribir) en el uso normal.
string? errorDeArranque = null;

using (var alcance = app.Services.CreateScope())
{
    var db = alcance.ServiceProvider.GetRequiredService<AppDbContext>();

    // En el hosting no se puede correr "Update-Database" desde Visual Studio: con
    // Base:AplicarMigraciones = true el sitio crea y actualiza las tablas al arrancar.
    if (app.Configuration.GetValue<bool>("Base:AplicarMigraciones"))
    {
        try
        {
            await db.Database.MigrateAsync();
        }
        catch (Exception ex)
        {
            app.Logger.LogError(ex, "No se pudieron crear o actualizar las tablas de la base de datos.");
            errorDeArranque = "Al crear las tablas: " + ex.Message;
        }
    }

    // Deja los usuarios listos y seguros (ver Seguridad/UsuarioInicial.cs)
    await UsuarioInicial.Asegurar(db, app.Configuration, app.Logger);
}

#region Middleware

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    // Si algo falla en producción, nunca se muestran datos técnicos: solo un aviso simple
    app.UseExceptionHandler(rama => rama.Run(async contexto =>
    {
        contexto.Response.StatusCode = StatusCodes.Status500InternalServerError;
        contexto.Response.ContentType = "text/plain; charset=utf-8";
        if (app.Configuration.GetValue<bool>("Diagnostico:MostrarErrores"))
        {
            var detalle = contexto.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;
            await contexto.Response.WriteAsync("DIAGNOSTICO (apagar al terminar)\n\n" + errorDeArranque + "\n\n" + detalle);
            return;
        }
        await contexto.Response.WriteAsync("Ocurrió un error. Probá de nuevo en unos minutos.");
    }));
    app.UseHsts();
}

app.UseHttpsRedirection();

// Encabezados de seguridad básicos
app.Use(async (contexto, siguiente) =>
{
    contexto.Response.Headers["X-Content-Type-Options"] = "nosniff";
    contexto.Response.Headers["X-Frame-Options"] = "DENY";
    contexto.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    await siguiente();
});

// El servidor también entrega las pantallas del cliente Blazor WebAssembly
app.UseBlazorFrameworkFiles();
app.UseStaticFiles();

app.UseRouting();

// Este orden importa: primero el límite de intentos, después saber quién es, después qué puede hacer
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.MapControllers();

// Cualquier ruta que no sea de la API vuelve al index del frontend
app.MapFallbackToFile("index.html");

#endregion

app.Run();
