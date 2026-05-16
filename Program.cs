using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Routing;
using SistemaFacturacionRestaurante.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

// Diagnóstico en arranque: listar rutas y fallar si hay duplicados
var endpointDataSource = app.Services.GetRequiredService<EndpointDataSource>();
var routeTemplates = endpointDataSource.Endpoints
    .OfType<RouteEndpoint>()
    .Select(e => e.RoutePattern.RawText)
    .Where(t => !string.IsNullOrEmpty(t))
    .ToList();

var duplicates = routeTemplates
    .GroupBy(t => t)
    .Where(g => g.Count() > 1)
    .Select(g => g.Key)
    .ToList();

if (duplicates.Count > 0)
{
    var list = string.Join(", ", duplicates);
    throw new InvalidOperationException($"Rutas duplicadas detectadas al iniciar la app: {list}. Elimine o renombre componentes con @page iguales.");
}

app.Run();