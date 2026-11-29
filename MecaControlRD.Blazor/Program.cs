using MecaControlRD.Blazor;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MecaControlRD.Blazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// CONEXIÓN CON LA API
builder.Services.AddScoped(sp =>
    new HttpClient
    {
        BaseAddress = new Uri("https://localhost:7010/")
    });

// SERVICIOS
builder.Services.AddScoped<ClientesApiService>();
builder.Services.AddScoped<VehiculosApiService>();
builder.Services.AddScoped<PagoApiService>();
builder.Services.AddScoped<RecordatorioApiService>();
builder.Services.AddScoped<ServicioApiService>();
builder.Services.AddScoped<TrabajoApiService>();
builder.Services.AddScoped<UsuarioApiService>();

await builder.Build().RunAsync();