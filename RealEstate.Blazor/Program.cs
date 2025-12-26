using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using RealEstate.Blazor;
using RealEstateBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// API HttpClient (TEK OLMALI)
builder.Services.AddScoped(sp =>
	new HttpClient
	{
		BaseAddress = new Uri("https://localhost:7043/")
	});

// Servisler
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<HouseService>();

await builder.Build().RunAsync();
