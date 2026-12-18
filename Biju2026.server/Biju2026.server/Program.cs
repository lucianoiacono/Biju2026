//using Biju2026.BD.Datos;
//using Biju2026.server.Client.Pages;
//using Biju2026.server.Components;
//using Microsoft.EntityFrameworkCore;
//using System.Text.Json.Serialization;
//using Biju2026.Repositorio;

//// Inyección del repositorio genérico

////profe
//var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddControllersWithViews();
//builder.Services.AddRazorPages();
//builder.Services.AddScoped(typeof(IRepositorio<>), typeof(Repositorio<>));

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
//{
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
////if (app.Environment.IsDevelopment())
////{
////    app.UseWebAssemblyDebugging();
////    app.UseSwagger();
////    app.UseSwaggerUI();
////}
////else
////{
////    app.UseExceptionHandler("/Error", createScopeForErrors: true);
////    app.UseHsts();
////}

////app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
////app.UseHttpsRedirection();
////app.UseAntiforgery();

////app.MapControllers();
////app.MapStaticAssets();

////app.MapRazorComponents<App>()
////    .AddInteractiveServerRenderMode()
////    .AddInteractiveWebAssemblyRenderMode()
////    .AddAdditionalAssemblies(typeof(Biju2026.server.Client._Imports).Assembly);

//app.Run();
//using Biju2026.BD.Datos;
//using Biju2026.server.Client.Pages;
//using Biju2026.server.Components;
//using Microsoft.EntityFrameworkCore;
//using System.Text.Json.Serialization;
//var builder = WebApplication.CreateBuilder(args);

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

//var app = builder.Build();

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