using BL_CodeGuardAI.Client.Services;
using BL_CodeGuardAI.Shared.Interfaces;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddScoped<IAuditService, ClientAuditService>();

await builder.Build().RunAsync();
