using Biju2026.BD.Datos; // Ajustá si tu namespace del DbContext es distinto
using Biju2026.Repositorio;
using Microsoft.EntityFrameworkCore;
// using Biju2026.Repositorio.Repositorios; // Descomentá y ajustá según dónde guardaste tus repositorios

var builder = WebApplication.CreateBuilder(args);

#region Servicios
// 1. Conexión a SQL Server
var connectionString = builder.Configuration
                    .GetConnectionString("connSql") ??
                    throw new InvalidOperationException("La conexión a la base de datos no funciona.");

builder.Services.AddDbContext<AppDbContext>(options => // Cambiá AppDbContext por el nombre exacto de tu DbContext
    options.UseSqlServer(connectionString));

builder.Services.AddSwaggerGen();
// 2. Agregamos las vistas y páginas que requiere Blazor WebAssembly
builder.Services.AddControllers().AddJsonOptions(opciones =>
{
    opciones.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});
builder.Services.AddRazorPages();

#region Inyeccion de dependencias
// 3. Inyectamos TUS repositorios igual que hizo el profe con los suyos
builder.Services.AddScoped<IProductoRepositorio, ProductoRepositorio>();
builder.Services.AddScoped<IClienteRepositorio, ClienteRepositorio>();
builder.Services.AddScoped<IVentaRepositorio, VentaRepositorio>();

// (Opcional) Si en algún lado usás el genérico directo, lo dejás así:
builder.Services.AddScoped(typeof(IRepositorio<>), typeof(Repositorio<>));
#endregion

#endregion

var app = builder.Build();

#region Middleware
//if (!app.Environment.IsDevelopment())
//{
//    app.UseWebAssemblyDebugging();
//    app.UseExceptionHandler("/Error");
//    app.UseHsts();
//}
//else
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
// 4. Estas dos líneas son la magia para que el Server levante las pantallas del Cliente
app.UseBlazorFrameworkFiles();
app.UseStaticFiles();

app.UseRouting();

app.MapRazorPages();
app.MapControllers();
// 5. Redirige cualquier ruta no encontrada al index del frontend (Blazor)
app.MapFallbackToFile("index.html");
#endregion

app.Run();
//using Biju2026.BD.Datos;
//using Biju2026.server.Client.Pages;
//using Biju2026.server.Components;
//using Microsoft.EntityFrameworkCore;
//using System.Text.Json.Serialization;

////profe
//var builder = WebApplication.CreateBuilder(args);

//    builder.Services.AddControllersWithViews();
//    builder.Services.AddRazorPages();


//// Conexión a la Base de Datos
//string connectionString = builder.Configuration.GetConnectionString("ConnSqlServer")
//    ?? throw new InvalidOperationException("No existe la conexión con la base de datos.");
//builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

//// Servicios de Controladores y Vistas
//builder.Services.AddControllersWithViews()
//    .AddJsonOptions(options =>
//    {
//        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
//    });
//builder.Services.AddRazorPages();

//// Servicios de Swagger para pruebas de API
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//// Componentes interactivos de Blazor
//builder.Services.AddRazorComponents()
//    .AddInteractiveServerComponents()
//    .AddInteractiveWebAssemblyComponents();

////profe
//var app = builder.Build();

//app.MapControllers();

//if (!app.Environment.IsDevelopment())
//    {
//    app.UseExceptionHandler("/Error");
//    app.UseHsts();
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

//app.UseHttpsRedirection();
//app.UseBlazorFrameworkFiles();
//app.UseStaticFiles();

//app.UseRouting();

//app.MapRazorPages();
//app.MapControllers();
//app.MapFallbackToFile("index.html");

//// Configuración del pipeline HTTP
//if (app.Environment.IsDevelopment())
//{
//    app.UseWebAssemblyDebugging();
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}
//else
//{
//    app.UseExceptionHandler("/Error", createScopeForErrors: true);
//    app.UseHsts();
//}

//app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
//app.UseHttpsRedirection();
//app.UseAntiforgery();

//app.MapControllers();
//app.MapStaticAssets();

//app.MapRazorComponents<App>()
//    .AddInteractiveServerRenderMode()
//    .AddInteractiveWebAssemblyRenderMode()
//    .AddAdditionalAssemblies(typeof(Biju2026.server.Client._Imports).Assembly);

//app.Run();