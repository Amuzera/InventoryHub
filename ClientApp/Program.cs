using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ClientApp;
using ClientApp.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Testers should change ClientApp/wwwroot/appsettings.json to match their port/host. 
// Otherwise, the client won't reach it.
var apiBase = builder.Configuration["ApiBase"] ?? "http://localhost:5005/";

builder.RootComponents.Add<App>("#app");

builder.RootComponents.Add<HeadOutlet>("head::after");


builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiBase) });

builder.Services.AddScoped<ProductService>();

await builder.Build().RunAsync();
