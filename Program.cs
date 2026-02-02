using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ClaykhoeEnt;
using ClaykhoeEnt.Services;
using Microsoft.JSInterop;
using System.Net.Http.Headers;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => {
        var client = new HttpClient { BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"])};
        client.DefaultRequestHeaders.Add("Access-Control-Allow-Origin", builder.Configuration["ClientBaseUrl"]);
        return client;
    });

builder.Services.AddScoped<IAdminService, IISAdminService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<SecureTokenStorage>();

await builder.Build().RunAsync();
