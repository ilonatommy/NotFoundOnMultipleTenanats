using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using WasmApp.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Register HTTP client for API calls
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// Register tenant services
builder.Services.AddScoped<ITenantProvider, TenantProvider>();

await builder.Build().RunAsync();
