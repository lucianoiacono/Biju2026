using Biju2026WA.Cliente;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<Biju2026.Servicios.servicioHTTP.IHttpServicio, Biju2026.Servicios.servicioHTTP.HttpService>();
builder.Services.AddScoped<SesionServicio>();
await builder.Build().RunAsync();
