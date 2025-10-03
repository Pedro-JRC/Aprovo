using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Aprovo.Client;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<Aprovo.Client.Services.AuthApi>();
builder.Services.AddScoped<Aprovo.Client.Services.RequestsApi>();
builder.Services.AddScoped<Aprovo.Client.Services.ApprovalsApi>();
builder.Services.AddScoped<Aprovo.Client.Services.WarehouseApi>();
builder.Services.AddScoped<Aprovo.Client.Services.ToastService>();
builder.Services.AddScoped<AuthenticationStateProvider, Aprovo.Client.Services.AuthStateProvider>();
builder.Services.AddScoped<Aprovo.Client.Services.JsCookieService>();
builder.Services.AddScoped<Aprovo.Client.Services.EquipmentApi>();
builder.Services.AddScoped<Aprovo.Client.Services.RealTimeService>();
builder.Services.AddScoped<Aprovo.Client.Services.ThemeService>();
builder.Services.AddScoped<Aprovo.Client.Services.PushApi>();
builder.Services.AddScoped<Aprovo.Client.Services.AdminApi>();
builder.Services.AddScoped<Aprovo.Client.Services.DashboardApi>();
builder.Services.AddScoped<Aprovo.Client.Services.InfoApi>();

await builder.Build().RunAsync();
